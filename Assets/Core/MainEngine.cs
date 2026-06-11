using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using TMPro;
using System.Collections.Generic;
using System.Globalization;

public class MainEngine : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private UIManager uiManager;

    [Header("Custom Mode UI Inputs")]
    [Tooltip("UI'daki Input Field'ları buraya sürükle")]
    public TMP_InputField customStartSpeedInput;
    public TMP_InputField customMaxSpeedInput;
    public TMP_InputField customSpeedIncreaseInput;
    public TMP_InputField customFrequencyInput;

    [Header("Audio Players (Child Objects)")]
    public AudioSource globalWinSound;
    public AudioSource globalLossSound;
    public AudioSource globalSpeedUpSound;
    public AudioSource mainMenuBGM;
    public AudioSource microgameBGM;
    public AudioSource intermissionBGM;

    [Header("Event Channels")]
    [SerializeField] private MicrogameOutcomeChannel outcomeChannel;

    [Header("Game Pool")]
    [SerializeField] private MicrogameData[] microgamePool;
    private List<MicrogameData> unplayedGames = new List<MicrogameData>();
    private MicrogameData currentGameData;

    [Header("Game State")]
    [SerializeField] private PlayerHealthState playerHealth;
    private float timeLeft;
    private bool isGameActive = false;
    private bool isResolving = false;
    private int gamesPlayed = 0;

    [Header("Difficulty Modifiers (Active)")]
    private float currentSpeedMultiplier = 1f;
    private float startingSpeed = 1f;
    private float maxSpeedLimit = 2f;
    private float speedIncreaseAmount = 0.2f;
    private int gamesToSpeedUp = 5;
    private string currentModeName = "NORMAL";

    private void OnEnable()
    {
        outcomeChannel.OnGameFinished += HandleMicrogameEnd;
    }

    private void OnDisable()
    {
        outcomeChannel.OnGameFinished -= HandleMicrogameEnd;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        playerHealth.ResetHealth();
        uiManager.UpdateLives(playerHealth.currentLives);
        gamesPlayed = 0;
    }

    // =========================================================
    // --- MOD SEÇİM VE SİSTEM BUTONLARI ---
    // =========================================================

    public void StartNormalGame()
    {
        SetDifficulty(1.0f, 2.0f, 0.2f, 5, "NORMAL");
    }

    public void StartHardGame()
    {
        SetDifficulty(1.5f, 3.0f, 0.3f, 4, "HARD");
    }

    public void StartNightmareGame()
    {
        SetDifficulty(2.0f, 5.0f, 0.5f, 3, "NIGHTMARE");
    }

    public void StartCustomGame()
    {
        float start = 1.0f;
        if (customStartSpeedInput != null)
        {
            // Oyuncu virgül (1,5) de girse nokta (1.5) da girse sistemin anlamasını sağlar
            string txt = customStartSpeedInput.text.Replace(",", ".").Trim();
            if (float.TryParse(txt, NumberStyles.Any, CultureInfo.InvariantCulture, out float val)) start = val;
        }

        float max = 3.0f;
        if (customMaxSpeedInput != null)
        {
            string txt = customMaxSpeedInput.text.Replace(",", ".").Trim();
            if (float.TryParse(txt, NumberStyles.Any, CultureInfo.InvariantCulture, out float val)) max = val;
        }

        float increase = 0.5f;
        if (customSpeedIncreaseInput != null)
        {
            string txt = customSpeedIncreaseInput.text.Replace(",", ".").Trim();
            if (float.TryParse(txt, NumberStyles.Any, CultureInfo.InvariantCulture, out float val)) increase = val;
        }

        int freq = 2;
        if (customFrequencyInput != null && int.TryParse(customFrequencyInput.text, out int valFreq)) freq = valFreq;

        SetDifficulty(start, max, increase, freq, "CUSTOM");
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan Çıkılıyor...");
        Application.Quit(); // Oyunu bilgisayarda/telefonda kapatır

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Unity Editöründeyken de Play modunu durdurur
#endif
    }

    // =========================================================

    private void SetDifficulty(float start, float max, float increase, int freq, string modeName)
    {
        startingSpeed = start;
        maxSpeedLimit = max;
        speedIncreaseAmount = increase;
        gamesToSpeedUp = freq;
        currentModeName = modeName;

        BootUpGauntlet();
    }

    private async void BootUpGauntlet()
    {
        uiManager.HideMainMenu();

        if (mainMenuBGM != null) mainMenuBGM.Stop();

        currentSpeedMultiplier = startingSpeed;
        Time.timeScale = currentSpeedMultiplier;
        gamesPlayed = 0;

        if (intermissionBGM != null)
        {
            intermissionBGM.pitch = currentSpeedMultiplier;
            intermissionBGM.Play();
        }

        uiManager.FlashCommand(currentModeName + " MODE!").Forget();

        await UniTask.Delay(3000, ignoreTimeScale: true);
        LoadNextGame();
    }

    public async void RestartGame()
    {
        uiManager.HideGameOver();

        if (globalLossSound != null) globalLossSound.Stop();
        if (mainMenuBGM != null) mainMenuBGM.Stop();
        if (microgameBGM != null) microgameBGM.Stop();

        playerHealth.ResetHealth();
        uiManager.UpdateLives(playerHealth.currentLives);

        currentSpeedMultiplier = startingSpeed;
        Time.timeScale = currentSpeedMultiplier;
        gamesPlayed = 0;

        isResolving = false;
        isGameActive = false;

        unplayedGames.Clear();

        if (intermissionBGM != null)
        {
            intermissionBGM.pitch = currentSpeedMultiplier;
            intermissionBGM.Play();
        }

        uiManager.FlashCommand(currentModeName + " MODE!").Forget();

        await UniTask.Delay(3000, ignoreTimeScale: true);

        LoadNextGame();
    }

    private void LoadNextGame()
    {
        if (unplayedGames.Count == 0)
        {
            unplayedGames.AddRange(microgamePool);
        }

        gamesPlayed++;

        int randomIndex = UnityEngine.Random.Range(0, unplayedGames.Count);
        currentGameData = unplayedGames[randomIndex];
        unplayedGames.RemoveAt(randomIndex);

        LoadMicrogameAsync().Forget();
    }

    private async UniTaskVoid LoadMicrogameAsync()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(currentGameData.sceneName, LoadSceneMode.Additive);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f) await UniTask.Yield();

        asyncLoad.allowSceneActivation = true;
        await UniTask.NextFrame();

        timeLeft = currentGameData.timeLimit;

        isResolving = false;
        isGameActive = true;

        if (intermissionBGM != null) intermissionBGM.Stop();

        if (microgameBGM != null && currentGameData.backgroundMusic != null)
        {
            microgameBGM.clip = currentGameData.backgroundMusic;
            microgameBGM.pitch = currentSpeedMultiplier;
            microgameBGM.Play();
        }

        uiManager.FlashCommand(currentGameData.commandPrompt).Forget();
    }

    private void Update()
    {
        if (!isGameActive || isResolving) return;

        timeLeft -= Time.deltaTime;
        timerText.text = Mathf.CeilToInt(Mathf.Max(0, timeLeft)).ToString();

        if (timeLeft <= 0)
        {
            isGameActive = false;
            HandleTimeUp();
        }
    }

    private void HandleTimeUp()
    {
        Debug.Log("CLOCK HIT ZERO! Resolving default state...");
        HandleMicrogameEnd(currentGameData.isWinByDefault);
    }

    private async void HandleMicrogameEnd(bool isWin)
    {
        if (isResolving) return;
        isResolving = true;

        if (microgameBGM != null) microgameBGM.Stop();

        if (isWin)
        {
            uiManager.ShowWinMessage(currentGameData.winMessage);

            // ÇÖZÜM 2: Kazanma sesi de oyunun hızıyla birlikte hızlansın ve incelsin!
            if (globalWinSound != null)
            {
                globalWinSound.pitch = currentSpeedMultiplier;
                globalWinSound.Play();
            }

            await UniTask.Delay(1500, ignoreTimeScale: true);
            isGameActive = false;
            uiManager.HideCommand();
        }
        else
        {
            isGameActive = false;

            // ÇÖZÜM 2: Kaybetme sesi artık oyun hızıyla birlikte hızlanacak!
            if (globalLossSound != null)
            {
                globalLossSound.pitch = currentSpeedMultiplier;
                globalLossSound.Play();
            }

            playerHealth.TakeDamage();
            uiManager.UpdateLives(playerHealth.currentLives);

            int failDelayMs = Mathf.RoundToInt(3000f / currentSpeedMultiplier);
            await UniTask.Delay(failDelayMs, ignoreTimeScale: true);

            if (playerHealth.currentLives <= 0)
            {
                Debug.Log("GAME OVER! The gauntlet is finished.");
                SceneManager.UnloadSceneAsync(currentGameData.sceneName);
                uiManager.ShowGameOver();
                return;
            }
        }

        SceneManager.UnloadSceneAsync(currentGameData.sceneName);

        // ÇÖZÜM 1: ÇAKIŞMAYI ÖNLE! Yeni faza (Hızlanma veya Intermission) geçmeden önce arkada sarkan tüm sesleri sustur!
        if (globalWinSound != null) globalWinSound.Stop();
        if (globalLossSound != null) globalLossSound.Stop();

        if (gamesPlayed > 0 && gamesPlayed % gamesToSpeedUp == 0)
        {
            if (currentSpeedMultiplier < maxSpeedLimit)
            {
                currentSpeedMultiplier += speedIncreaseAmount;
                if (currentSpeedMultiplier > maxSpeedLimit) currentSpeedMultiplier = maxSpeedLimit;

                Time.timeScale = currentSpeedMultiplier;
                Debug.Log($"SPEED UP TRIGGERED! Speed is now {currentSpeedMultiplier}x");

                // Şok sesini de hızlandır!
                if (globalSpeedUpSound != null)
                {
                    globalSpeedUpSound.pitch = currentSpeedMultiplier;
                    globalSpeedUpSound.Play();
                }

                uiManager.FlashCommand("SPEED UP!", 2000).Forget();

                await UniTask.Delay(2000, ignoreTimeScale: true);
            }
        }

        // =================================================================
        // --- GÜVENLİ VE SENKRONİZE INTERMISSION FAZI ---
        // =================================================================
        if (intermissionBGM != null)
        {
            intermissionBGM.pitch = currentSpeedMultiplier;
            intermissionBGM.Play();
        }

        float intermissionTimeLeft = 4f;
        while (intermissionTimeLeft > 0f)
        {
            timerText.text = Mathf.CeilToInt(intermissionTimeLeft).ToString();
            await UniTask.Yield();

            // --- BUG FIX SATIRI ---
            // Unity'nin lag-kilidine takılmamak için gerçek dünya saniyesini (unscaled) alıp,
            // kendi hız çarpanımızla çarpıyoruz. Böylece müzik ve sayaç %100 milisaniyelik senkronize olur!
            intermissionTimeLeft -= Time.unscaledDeltaTime * currentSpeedMultiplier;
        }

        timerText.text = "0";
        LoadNextGame();
    }
}
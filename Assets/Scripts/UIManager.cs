using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI commandText;
    public GameObject gameOverPanel;
    public GameObject mainMenuPanel;
    private void Start()
    {
        // Hide command and game over screens on boot
        commandText.gameObject.SetActive(false);
        gameOverPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

    }

    public void HideMainMenu()
    {
        mainMenuPanel.SetActive(false);
    }

    public void UpdateLives(int currentLives)
    {
        livesText.text = "LIVES: " + currentLives;
    }

    private int currentFlashID = 0;

    // (durationMs = 750) demek, eğer bir süre belirtilmezse otomatik 0.75 saniye kalır demek.
    public async UniTaskVoid FlashCommand(string command, int durationMs = 750)
    {
        currentFlashID++;
        int myFlashID = currentFlashID;

        commandText.text = command;
        commandText.color = Color.white; // Rengi normale çevir
        commandText.gameObject.SetActive(true);

        // ignoreTimeScale: true ekledik ki oyun hızlansa da yazının ekranda kalma süresi sabit kalsın
        await UniTask.Delay(durationMs, ignoreTimeScale: true);

        if (currentFlashID == myFlashID)
        {
            commandText.gameObject.SetActive(false);
        }
    }

    // Displays the victory message in green color
    public void ShowWinMessage(string message)
    {
        if (commandText != null)
        {
            commandText.text = message;
            commandText.color = Color.green;
            commandText.gameObject.SetActive(true);
        }
    }


    // NEW METHOD: The Engine will call this to instantly kill the text early
    public void HideCommand()
    {
        currentFlashID++; // This invalidates any delays that are currently waiting
        commandText.gameObject.SetActive(false);
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void HideGameOver()
    {
        gameOverPanel.SetActive(false);
    }

}
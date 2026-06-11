using UnityEngine;

public class UfoSnap : MonoBehaviour
{
    [Header("References")]
    public MicrogameOutcomeChannel outcomeChannel;
    public SpriteRenderer spriteRenderer; // Objenin kendi resmi

    [Header("Sprites (Görseller)")]
    public Sprite ufoSprite; // Gerçek UFO resmi
    public Sprite[] fakeSprites; // Sahte resimler (Kuş, Uçak, Bulut, Ayakkabı vb.)

    [Header("Settings")]
    public float flySpeed = 25f; // Hız (4 objenin yetişmesi için yüksek olmalı)
    public float startX = -10f; // Ekranın sol dışı (Başlangıç)
    public float resetX = 10f;  // Ekranın sağ dışı (Bitiş)

    private bool isInsideTarget = false;
    private bool isUfo = false; // Şu an ekrandaki obje UFO mu?
    private bool gameEnded = false;

    private int spawnCount = 0; // Kaç obje geçti?
    private int ufoSpawnIndex; // UFO kaçıncı sırada çıkacak? (Rastgele)

    private void Start()
    {
        // Motor UFO'nun 4 turdan hangisinde (0, 1, 2, veya 3. sıra) çıkacağına karar verir
        ufoSpawnIndex = Random.Range(0, 4);
        LoadNextObject();
    }

    private void Update()
    {
        if (gameEnded) return;

        // 1. Objeyi sağa doğru uçur
        transform.Translate(Vector3.right * flySpeed * Time.deltaTime);

        // 2. Obje ekranın sağına ulaşıp çıktıysa, yenisini soldan başlat
        if (transform.position.x > resetX)
        {
            LoadNextObject();
        }

        // 3. Tıklama (Fotoğraf Çekme) Kontrolü
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            gameEnded = true;

            if (isInsideTarget && isUfo)
            {
                // Hedefin içinde ve obje GERÇEK UFO!
                Debug.Log("DOĞRU HEDEF! KAZANDIN!");
                if (outcomeChannel != null) outcomeChannel.OnGameFinished?.Invoke(true);
            }
            else if (isInsideTarget && !isUfo)
            {
                // Hedefin içinde ama SAHTE objeyi çektin!
                Debug.Log("YANLIŞ OBJEYİ ÇEKTİN! KAYBETTİN!");
                if (outcomeChannel != null) outcomeChannel.OnGameFinished?.Invoke(false);
            }
            else
            {
                // Hedefin içinde HİÇBİR ŞEY yokken boşa tıkladın!
                Debug.Log("BOŞA ÇEKTİN! KAYBETTİN!");
                if (outcomeChannel != null) outcomeChannel.OnGameFinished?.Invoke(false);
            }
        }
    }

    private void LoadNextObject()
    {
        // Eğer 4 obje de geçtiyse objeyi gizle (Adam hiç tıklamadıysa süre bitince zaten kaybedecek)
        if (spawnCount >= 4)
        {
            spriteRenderer.enabled = false;
            return;
        }

        // Objeyi en sola, kameranın dışına ışınla
        transform.position = new Vector3(startX, transform.position.y, transform.position.z);

        // Bu turdaki obje UFO mu olacak? (Karar anı)
        isUfo = (spawnCount == ufoSpawnIndex);

        if (isUfo)
        {
            spriteRenderer.sprite = ufoSprite; // UFO kostümünü giy
        }
        else
        {
            // Sahte objelerden (diziden) rastgele bir kostüm giy
            spriteRenderer.sprite = fakeSprites[Random.Range(0, fakeSprites.Length)];
        }

        spawnCount++;
    }

    // --- TRIGGER KONTROLLERİ ---
    // Obje kameranın vizörüne/hedefine girdiğinde
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Target")) isInsideTarget = true;
    }

    // Obje hedeften çıktığında
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Target")) isInsideTarget = false;
    }
}
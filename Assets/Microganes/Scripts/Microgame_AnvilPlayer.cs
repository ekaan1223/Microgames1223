using UnityEngine;

public class Microgame_AnvilPlayer : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Main Engine'e haber verecek kanalımızı buraya sürükle")]
    public MicrogameOutcomeChannel outcomeChannel;

    [Header("Settings")]
    public float moveSpeed = 15f; // Karakterin hızı
    public float screenLimitX = 8f; // Sağa-Sola gitme sınırı

    private bool gameEnded = false;

    private void Update()
    {
        if (gameEnded) return;

        // 1. A/D veya Sol/Sağ ok tuşlarından girdiyi al (-1 ile 1 arası)
        float moveInput = Input.GetAxisRaw("Horizontal");

        // 2. Karakteri sağa veya sola hareket ettir
        transform.Translate(Vector3.right * moveInput * moveSpeed * Time.deltaTime);

        // 3. Ekran sınırlarını koru (Karakter dışarı çıkmasın)
        Vector3 currentPos = transform.position;
        currentPos.x = Mathf.Clamp(currentPos.x, -screenLimitX, screenLimitX);
        transform.position = currentPos;
    }

    // --- UNITY FİZİK MOTORU (TRIGGERLAR) ---
    // Karakterin Collider'ına bir şey temas ettiği an burası tetiklenir
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (gameEnded) return;

        // Temas eden objenin etiketi (Tag) "Danger" ise...
        if (other.CompareTag("Danger"))
        {
            gameEnded = true;
            Debug.Log("ÖRS KAFANA DÜŞTÜ! (BAŞARISIZ)");

            // MOTORA ANINDA KAYBETTİĞİMİZİ BİLDİR! (Zamanın dolmasını bekleme)
            if (outcomeChannel != null) outcomeChannel.OnGameFinished?.Invoke(false);

            // Buraya oyuncunun ezilme animasyonunu veya görsel efektini koyabilirsin!
        }
    }
}
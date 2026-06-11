using UnityEngine;

public class Microgame_BalloonPop : MonoBehaviour
{
    [Header("Game Rules")]
    public int clicksNeeded = 12; // Patlaması için gereken tıklama sayısı
    private int currentClicks = 0;

    [Header("References")]
    public MicrogameOutcomeChannel outcomeChannel; // Motora haber verecek kanal
    public Transform balloonSprite; // Balonun görseli (Büyütmek için)

    private bool gameEnded = false;

    private void Update()
    {
        if (gameEnded) return;

        // Sol tık veya Boşluk tuşuna basıldığında
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            currentClicks++;

            // Balonu görsel olarak her tıklamada %10 büyüt
            balloonSprite.localScale += Vector3.one * 0.1f;

            if (currentClicks >= clicksNeeded)
            {
                gameEnded = true;

                // Balon patladı! Görseli gizle
                balloonSprite.gameObject.SetActive(false);

                // MOTORA KAZANDIĞIMIZI BİLDİR!
                if (outcomeChannel != null) outcomeChannel.OnGameFinished?.Invoke(true);
            }
        }
    }
}
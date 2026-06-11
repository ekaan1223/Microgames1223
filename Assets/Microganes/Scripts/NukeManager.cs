//using UnityEngine;
//using UnityEngine.Video;
//using Cysharp.Threading.Tasks;

//public class NukeManager : MonoBehaviour
//{
//    [Header("Engine Communication")]
//    public MicrogameOutcomeChannel outcomeChannel;

//    [Header("Media Players")]
//    public VideoPlayer explosionVideo;
//    public AudioSource explosionAudio;

//    private bool isPressed = false;

//    private void Start()
//    {

//        if (explosionVideo != null)
//        {
//            explosionVideo.targetCamera = Camera.main;
//        }
//    }

//    private async void OnMouseDown()
//    {
//        if (isPressed) return;
//        isPressed = true;

//        // 1. Sesi Başlat!
//        if (explosionAudio != null) explosionAudio.Play();

//        // 2. Videoyu Başlat!
//        if (explosionVideo != null) explosionVideo.Play();

//        // 3. Videonun süresi kadar bekle
//        int waitTimeInMilliseconds = (int)(explosionVideo.length * 1000);
//        await UniTask.Delay(waitTimeInMilliseconds);

//        // 4. Video bitti, Kaybettin!
//        outcomeChannel.RaiseEvent(false);
//    }
//}




using UnityEngine;
using UnityEngine.Video;
using Cysharp.Threading.Tasks;

public class NukeManager : MonoBehaviour
{
    [Header("Engine Communication")]
    public MicrogameOutcomeChannel outcomeChannel;

    [Header("Media Players")]
    public VideoPlayer explosionVideo;
    public AudioSource explosionAudio;
    public SpriteRenderer nukeSprite; // Buton görseli

    private bool isPressed = false;

    private void Start()
    {
        if (explosionVideo != null)
        {
            explosionVideo.targetCamera = Camera.main;

            // ÇOK ÖNEMLİ: Oyunun zamanı dursa bile videonun normal hızda oynamasını sağlar!
            explosionVideo.timeReference = VideoTimeReference.Freerun;
        }
    }

    private async void OnMouseDown()
    {
        if (isPressed) return;
        isPressed = true;

        // 1. ZAMANI DONDUR! (Böylece MainEngine'deki süre durur ve sıfıra ulaşmaz)
        Time.timeScale = 0f;

        // 2. Buton resmini görünmez yap ki videoyu kapatmasın
        if (nukeSprite != null) nukeSprite.enabled = false;

        // 3. Medyayı oynat
        if (explosionAudio != null) explosionAudio.Play();
        if (explosionVideo != null) explosionVideo.Play();

        // 4. Video süresi kadar bekle (ignoreTimeScale: true sayesinde zaman dursa bile bu sayaç çalışır)
        int waitTimeInMilliseconds = explosionVideo != null ? (int)(explosionVideo.length * 1000) : 1000;
        await UniTask.Delay(waitTimeInMilliseconds, ignoreTimeScale: true);

        // 5. Video bitti! Zamanı tekrar normale döndür ve motora KAYBETTİ sinyali yolla
        Time.timeScale = 1f;
        outcomeChannel.RaiseEvent(false);
    }
}
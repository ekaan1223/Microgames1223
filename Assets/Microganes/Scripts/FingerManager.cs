using UnityEngine;
using Cysharp.Threading.Tasks;

public class FingerManager : MonoBehaviour
{
    [Header("Engine Communication")]
    public MicrogameOutcomeChannel outcomeChannel;

    [Header("Oscillation Settings (Sallanma)")]
    public float moveSpeed = 5f;
    public float moveDistance = 4f;

    [Header("Jab Settings (Fırlama)")]
    public float jabUpSpeed = 20f;
    public int jabDurationMs = 300;

    private Vector3 startPos;
    private bool isOscillating = true;
    private bool isJabbing = false;
    private bool gameResolved = false;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        if (isOscillating)
        {
            // Sarkaç Hareketi
            float newX = startPos.x + Mathf.Sin(Time.time * moveSpeed) * moveDistance;
            transform.position = new Vector3(newX, startPos.y, startPos.z);

            if (Input.GetMouseButtonDown(0))
            {
                isOscillating = false;
                StartFingerJab().Forget();
            }
        }

        if (isJabbing)
        {
            // Parmağı yukarı fırlat
            transform.Translate(Vector3.up * jabUpSpeed * Time.deltaTime);
        }
    }

    private async UniTaskVoid StartFingerJab()
    {
        if (gameResolved) return;

        isJabbing = true;

        // Fırlama süresi kadar bekle (Bu süre parmağın havaya uçma süresidir)
        await UniTask.Delay(jabDurationMs);

        // Eğer süre bittiğinde hala bir deliğe ÇARPMADIYSA, kaybetmiş demektir.
        if (!gameResolved)
        {
            isJabbing = false;
            gameResolved = true;
            Debug.Log("ISKA! Deliğe giremedin.");
            outcomeChannel.RaiseEvent(false);
        }
    }

    // --- YENİ YÖNTEM: FİZİKSEL ÇARPIŞMA ---
    // Görünmez kutular birbirine değdiği an bu çalışır!
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Eğer parmak yukarı fırlıyorsa VE çarptığımız objenin adında "TargetHole" yazıyorsa
        if (isJabbing && !gameResolved && other.gameObject.name.Contains("TargetHole"))
        {
            gameResolved = true;
            isJabbing = false; // Parmağı deliğin tam içinde dondur!

            Debug.Log("TAM İSABET! Parmak deliğe girdi!");
            outcomeChannel.RaiseEvent(true);
        }
    }
}
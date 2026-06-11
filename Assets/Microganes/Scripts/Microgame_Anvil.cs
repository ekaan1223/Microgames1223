using UnityEngine;

public class Microgame_Anvil : MonoBehaviour
{
    [Header("Settings")]
    public float fallSpeed = 12f; // Düşme hızı
    public float destroyY = -7f; // Ekranın altından çıkıp silinme noktası

    [Header("Spawn Settings")]
    public float dropDelay = 0.5f; // Düşmeden önceki bekleme süresi
    public float spawnLimitX = 7f; // Rastgele belireceği maksimum sağ/sol sınırı

    private float waitTimer = 0f;
    private bool isFalling = false;

    private void Start()
    {
        // 1. Oyun (Sahne) yüklendiği an örsü rastgele bir yatay konuma ışınla!
        float randomX = Random.Range(-spawnLimitX, spawnLimitX);
        transform.position = new Vector3(randomX, transform.position.y, transform.position.z);
    }

    private void Update()
    {
        // 2. Düşme izni yoksa süreyi say (Oyun hızlandıkça bu sayaç da hızlanır!)
        if (!isFalling)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= dropDelay)
            {
                isFalling = true; // Süre doldu, düşüş başlasın!
            }

            return; // Düşme izni gelene kadar alt satırlara geçmeyi engelle
        }

        // 3. Örsü sürekli aşağı doğru hareket ettir
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        // 4. Örs ekranın altından çıkıp gittiyse, bellekten sil
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}
//using UnityEngine;

//public class BugManager : MonoBehaviour
//{
//    [Header("Engine Communication")]
//    public MicrogameOutcomeChannel outcomeChannel;

//    [Header("Spawning Settings")]
//    public GameObject bugPrefab; // The blueprint
//    public int bugsToSpawn = 5;

//    private int squashedBugs = 0;

//    private void Start()
//    {
//        for (int i = 0; i < bugsToSpawn; i++)
//        {
//            // Pick a random X and Y inside standard Unity camera bounds
//            float randomX = Random.Range(-7f, 7f);
//            float randomY = Random.Range(-4f, 4f);
//            Vector2 spawnPosition = new Vector2(randomX, randomY);

//            // Spawn the bug at the random position
//            GameObject spawnedBug = Instantiate(bugPrefab, spawnPosition, Quaternion.identity, this.transform);

//            // Link the spawned bug back to this specific manager
//            spawnedBug.GetComponent<BugClicker>().Setup(this);
//        }
//    }

//    public void BugSquashed()
//    {
//        squashedBugs++;

//        // Have we killed them all?
//        if (squashedBugs >= bugsToSpawn)
//        {
//            Debug.Log("All 5 bugs squashed! WIN!");
//            // Tell the Main Engine we beat the microgame
//            outcomeChannel.RaiseEvent(true);
//        }
//    }
//}


using UnityEngine;

public class BugManager : MonoBehaviour
{
    [Header("Engine Communication")]
    public MicrogameOutcomeChannel outcomeChannel;

    [Header("Spawning Settings")]
    public GameObject bugPrefab;
    public int bugsToSpawn = 5;

    [Header("Spawning Limits (Ekran Sınırları)")]
    [Tooltip("Böceklerin sağa ve sola en fazla ne kadar gidebileceği")]
    public float spawnLimitX = 6f;
    [Tooltip("Böceklerin yukarı ve aşağı en fazla ne kadar gidebileceği")]
    public float spawnLimitY = 3.5f;

    private int squashedBugs = 0;

    private void Start()
    {
        for (int i = 0; i < bugsToSpawn; i++)
        {
            // Artık senin Inspector'dan gireceğin sınırları kullanıyor!
            float randomX = Random.Range(-spawnLimitX, spawnLimitX);
            float randomY = Random.Range(-spawnLimitY, spawnLimitY);
            Vector2 spawnPosition = new Vector2(randomX, randomY);

            // Çöp oluşmaması için this.transform ekli kalmaya devam ediyor
            GameObject spawnedBug = Instantiate(bugPrefab, spawnPosition, Quaternion.identity, this.transform);

            spawnedBug.GetComponent<BugClicker>().Setup(this);
        }
    }

    public void BugSquashed()
    {
        squashedBugs++;

        if (squashedBugs >= bugsToSpawn)
        {
            Debug.Log("All 5 bugs squashed! WIN!");
            outcomeChannel.RaiseEvent(true);
        }
    }
}
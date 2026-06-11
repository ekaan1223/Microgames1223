//using UnityEngine;

//public class BugClicker : MonoBehaviour
//{
//    [Header("Engine Communication")]
//    [SerializeField] private MicrogameOutcomeChannel outcomeChannel;

//    [Header("Visuals")]
//    [SerializeField] private SpriteRenderer bugSprite;

//    private bool isSquashed = false;

//    private void OnMouseDown()
//    {
//        // 1. Prevent the player from double-clicking the bug
//        if (isSquashed) return;

//        // 2. Lock it in
//        isSquashed = true;

//        // 3. Visual feedback (e.g., turn it flat/red, or swap the sprite)
//        bugSprite.color = Color.red;
//        transform.localScale = new Vector3(1f, 0.2f, 1f); // Squish it visually

//        Debug.Log("Player clicked the bug!");

//        // 4. Broadcast the WIN signal to the Main Engine
//        outcomeChannel.RaiseEvent(true);
//    }
//}

using UnityEngine;
using UnityEngine.Rendering;

public class BugClicker : MonoBehaviour
{
    [Header("Visuals")]
    public SpriteRenderer bugSprite;

    private bool isSquashed = false;
    private BugManager myManager;

    // The manager will call this the moment it spawns the bug
    public void Setup(BugManager manager)
    {
        myManager = manager;
    }

    private void OnMouseDown()
    {
        if (isSquashed) return;
        isSquashed = true;

        bugSprite.color = Color.red;
        // We squish the Y scale, but leave the X scale exactly as you set it
        transform.localScale = new Vector3(transform.localScale.x, 0.1f, 1f);

        // Tell the Master Swarm Manager that this specific bug is dead
        myManager.BugSquashed();
    }
}
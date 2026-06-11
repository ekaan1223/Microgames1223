using UnityEngine;

[CreateAssetMenu(fileName = "New Microgame Data", menuName = "WarioWare/Microgame Data")]
public class MicrogameData : ScriptableObject
{
    [Header("Scene Info")]
    [Tooltip("The exact name of the Unity Scene file")]
    public string sceneName;

    [Header("Gameplay Info")]
    [Tooltip("The text that flashes on screen (e.g., 'STOMP!', 'DODGE!')")]
    public string commandPrompt;

    [Tooltip("If time runs out, does the player win? (True for 'Don't Move', False for 'Stomp Bug')")]
    public bool isWinByDefault;


    // We can even add a custom time limit just in case a boss stage needs 10 seconds!
    public float timeLimit = 5f;

    
    [Header("Polish")]
    [Tooltip("The text that appears when the player wins this specific microgame")]
    public string winMessage = "SUCCESS!";

    [Header("Audio")]
    [Tooltip("The background music that plays during this microgame")]
    public AudioClip backgroundMusic;
}
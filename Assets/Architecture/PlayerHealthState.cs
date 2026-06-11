using UnityEngine;

[CreateAssetMenu(menuName = "WarioWare/Player Health State")]
public class PlayerHealthState : ScriptableObject
{
    [Header("Health Settings")]
    public int maxLives = 4;
    public int currentLives;

    // We call this right when the game boots up
    public void ResetHealth()
    {
        currentLives = maxLives;
    }

    // We call this when a microgame is lost
    public void TakeDamage()
    {
        currentLives--;
    }
}
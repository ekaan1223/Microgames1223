using UnityEngine;
using System;

[CreateAssetMenu(menuName = "WarioWare/Microgame Outcome Channel")]
public class  MicrogameOutcomeChannel : ScriptableObject
{
    public Action<bool> OnGameFinished;

    public void RaiseEvent(bool isWin)
    {
        OnGameFinished?.Invoke(isWin);
    }
}


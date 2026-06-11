using UnityEngine;

public class DummyMicrogame : MonoBehaviour
{
   [SerializeField] private MicrogameOutcomeChannel outcomeChannel;

    public void PlayerStompedBug()
    {
        //broadcast win (true)
        outcomeChannel.RaiseEvent(true);
    }
}

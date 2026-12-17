using UnityEngine;

public class CallCustomUpdate : MonoBehaviour
{
    [SerializeField]
    CustomUpdateEventSO updateEventSO;

    private void Update()
    {
        updateEventSO.UpdateEvent();
    }
}

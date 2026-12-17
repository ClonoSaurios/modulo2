using UnityEngine;

public class CallCustomLateUpdate : MonoBehaviour
{
    [SerializeField]
    CustomLateUpdateSO lateUpdateEventSO;

    private void LateUpdate()
    {
        lateUpdateEventSO.LateUpdateEvent();
    }
}

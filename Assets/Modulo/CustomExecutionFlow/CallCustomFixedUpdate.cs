using UnityEngine;

public class CallCustomFixedUpdate : MonoBehaviour
{
    [SerializeField]
    CustomFixedUpdateEventSO fixedUpdateEventSO;

    private void FixedUpdate()
    {
        fixedUpdateEventSO.UpdateEvent();
    }
}

using UnityEngine;

public class OnClickedByMouse : MonoBehaviour
{
    [SerializeField]
    Modulo[] modulosToExecute;

    private void OnMouseDown()
    {
        foreach (Modulo modulo in modulosToExecute)
        {
            modulo.Execute();
        }
    }

}

using UnityEngine;

public class CustomModuloExecuteOnStart : MonoBehaviour
{
    [SerializeField]
    Modulo[] modulosToExecute;
    private void Start()
    {
        foreach (Modulo modulo in modulosToExecute) 
        { 
            modulo.Execute();
        }
    }

}

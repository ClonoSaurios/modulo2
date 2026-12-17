using UnityEngine;

[System.Serializable]
struct DebugSettings
{
    [SerializeField]
    public bool breakPoint;

    [SerializeField]
    public bool debugPrint;
}

public abstract class Modulo : MonoBehaviour

{
    [SerializeField]
    DebugSettings debugSetting;

    [HideInInspector]
    public string moduloName;

    public virtual void Execute()
    {
        if (debugSetting.debugPrint)
        {
            DebugModulo();
        }

        if (debugSetting.breakPoint)
        {
            BreakPoint();
        }
        
    }

    public override string ToString()
    {
        return "Nombre de modulo sin asignar";
    }

    void DebugModulo()
    {
        Debug.Log("Ejecutando "+this.ToString()+" en: " + gameObject.name);
    }

    void BreakPoint()
    {
        Debug.Log("Breakpoint en: " + this.ToString() + " de: " + gameObject.name);
        Time.timeScale = 0;
    }
}

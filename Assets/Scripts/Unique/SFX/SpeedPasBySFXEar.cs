using UnityEngine;

public enum SideEar
{
    Left,
    Right,
    Top,
    Bottom,
}

public class SpeedPasBySFXEar : MonoBehaviour
{

    [SerializeField] SpeedPasBySFXManager speedPasBySFXManager;
    [SerializeField] SideEar earPos;
    [SerializeField] LayerMask excludedLayers;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != excludedLayers)
        {
            speedPasBySFXManager.PassedByObject(other.transform, earPos);
        }
        else
        {
            Debug.Log("Deteted excluded layers");
        }
    }

}

using System.Collections;
using UnityEngine;

public class CameraLayerApplySecondaryStack : CameraLayerApplyStack
{
    [SerializeField] FloatReference duration;
    public override void Initialize()
    {
        camManager.AddCameraLayerSecondaryEffects(this);
        StartCoroutine(DurationSecondaryEffects());
    }

    IEnumerator DurationSecondaryEffects()
    {
        //se le suma 0.2f para asegurarnos de que todos los efectos dependientes de la duración se terminen de cerrar correctamente
        float newDuration = duration.GetFloatValue() + 0.2f;
        yield return new WaitForSeconds(newDuration);
        camManager.RemoveCameraLayerSecondaryEffects(this);

    }
}

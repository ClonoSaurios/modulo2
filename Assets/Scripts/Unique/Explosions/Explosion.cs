using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

[System.Serializable]
public class ExplosionData
{
    public float radius;
    public float damage;
    public float force;

    [HideInInspector] public Vector3 pos;
}

public class Explosion : MonoBehaviour
{

    [SerializeField] VisualEffect vfx;
    [SerializeField] ExplosionData explosion;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] audioClips;

    [Header("Collision")]
    [SerializeField] LayerMask affectedLayers;

    public void Explote()
    {
        vfx.Play();

        int randomAudioID = Random.Range(0, audioClips.Length);
        audioSource.clip = audioClips[randomAudioID];
        audioSource.Play();

        SendExplosion();
    }

    void SendExplosion()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosion.radius, affectedLayers);
        HashSet<ExplosionReviever> receivers = new();

        foreach (Collider col in colliders)
        {
            if (col.GetComponent<ExplosionReviever>() != null)
            {
                col.GetComponent<ExplosionReviever>().OnExplosion(explosion);
            }
        }
    }
}

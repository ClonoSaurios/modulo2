using System.Collections.Generic;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;


public class MotorbikePerceptionAI : Modulo, UpdateableCustomRate
{
    [Header("Context AI Settings")]
    [SerializeField] MotorbikeAIContext motorbikeAIContext;

    [Header("Perception Settings")]
    [SerializeField] float detectionRadius = 30f;
    [SerializeField] LayerMask detectionLayers;
    [SerializeField] MotorBikeController motorBike;

    [Header("Masked Components")]
    [SerializeField] Racer selfRacer;


    private HashSet<Collider> previousColliders = new HashSet<Collider>();
    private HashSet<Collider> currentColliders = new HashSet<Collider>();
    private Collider[] detectedObjects = new Collider[32];



    void UpdatePerception()
    {
        currentColliders.Clear();

        int count = Physics.OverlapSphereNonAlloc(motorBike.transform.position,detectionRadius,detectedObjects,detectionLayers);

        for (int i = 0; i < count; i++)
        {
            Collider col = detectedObjects[i];

            if (col.GetComponent<Racer>() != null)
            {
                Racer racer = col.GetComponent<Racer>();

                if (racer != selfRacer) 
                {
                    motorbikeAIContext.AddRival(racer);
                    currentColliders.Add(detectedObjects[i]);

                }
            }
        }


        // Check which colliders were present last step, but are missing now
        foreach (Collider col in previousColliders)
        {
            if (col != null && !currentColliders.Contains(col))
            {
                OnSphereExit(col);
            }
        }

        // Swap sets for the next physics step
        var temp = previousColliders;
        previousColliders = currentColliders;
        currentColliders = temp;
    }

    private void OnSphereExit(Collider exitedCollider)
    {
        if (exitedCollider.GetComponent<Racer>() != null)
        {
            Racer racer = exitedCollider.GetComponent<Racer>();
            motorbikeAIContext.RemoveRival(racer);

        }
    }

    public void UpdateCustomRate(float rate)
    {
        UpdatePerception();

    }
}

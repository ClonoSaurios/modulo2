using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class OnUpDownShake : Modulo
{
    public Transform controllerTransform;
    public Transform rigTransform;

    [Header("Gesture Settings")]
    public float minMoveDistance = 0.06f; // 6 cm
    public float maxGestureTime = 0.6f;

    [SerializeField]
    Modulo[] modulosExecuteOnShake;

    private Vector3 startLocalPos;
    private float gestureStartTime;
    private int gestureStage;
    private bool gestureActive;

    public override void Execute()
    {
        Vector3 localPos = rigTransform.InverseTransformPoint(controllerTransform.position);

        if (!gestureActive)
        {
            // Start gesture when moving DOWN
            if (localPos.y < startLocalPos.y - minMoveDistance)
            {
                gestureActive = true;
                gestureStage = 1; // DOWN detected
                gestureStartTime = Time.time;
            }
        }
        else
        {
            // Timeout
            if (Time.time - gestureStartTime > maxGestureTime)
            {
                ResetGesture(localPos);
                return;
            }

            switch (gestureStage)
            {
                case 1: // DOWN → UP
                    if (localPos.y > startLocalPos.y + minMoveDistance)
                        gestureStage = 2;
                    break;

                case 2: // UP → DOWN
                    if (localPos.y < startLocalPos.y - minMoveDistance)
                    {
                        ExecuteModules();
                        ResetGesture(localPos);
                    }
                    break;
            }
        }

        startLocalPos = localPos;
    }

    void ResetGesture(Vector3 currentLocalPos)
    {
        gestureActive = false;
        gestureStage = 0;
        startLocalPos = currentLocalPos;
    }

    void ExecuteModules()
    {
        foreach (Modulo actualModulo in modulosExecuteOnShake)
        {
            actualModulo.Execute();
        }
    }
}

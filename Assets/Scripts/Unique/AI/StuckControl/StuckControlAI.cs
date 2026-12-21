using System.Threading.Tasks;
using UnityEngine;

public class StuckControlAI : Modulo
{
    [SerializeField] NavDataComponent navData;
    [SerializeField] MotorBikeController motorBike;

    float distanceThreshold = 5;
    Vector3 currentPos = Vector3.zero;

    bool onStuckControl;

    public override void Execute()
    {
        base.Execute();
        onStuckControl = true;
        CheckMoved();
    }


    void Respawn()
    {
        motorBike.transform.position = navData.value.previousWaypoint.transform.position;
        Vector3 targetDir = navData.value.targetPosition - motorBike.transform.position;

        motorBike.transform.rotation = Quaternion.LookRotation(targetDir, Vector3.up);
    }

    public void DeactivateStuckControl()
    {
        onStuckControl = false;
    }

    async void CheckMoved()
    {
        while (onStuckControl)
        {
            currentPos = motorBike.transform.position;

            // Wait 3 game-time seconds; stops automatically if this object is destroyed
            await Awaitable.WaitForSecondsAsync(3f, destroyCancellationToken);

            // Re-check onStuckControl in case it was turned off during the 3-second wait
            if (onStuckControl && Vector3.Distance(motorBike.transform.position, currentPos) < distanceThreshold)
            {
                Respawn();
            }
        }
    }
}


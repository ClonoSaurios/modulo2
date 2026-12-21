using Modular.States;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public enum BikeInput
{
    Drift,
    Boost,
    Normal
}

[System.Serializable]
public struct MotorbikeStat
{
    [Header("Speed Stats")]
    public float acceleration;
    public float maxSpeed;
    public float braking;
    public float drag;

    [Header("Steering Stats")]
    public float steeringSpeed;
    public float reducedLateralFriction;
}

[System.Serializable]
public struct MotorBikeInput
{
    [Range(-1f, 1f)]
    public float steering;

    [Range(0f, 1f)]
    public float accelerate;

    [Range(0f, 1f)]
    public float brake;

    public bool drift;

    public bool boost;


    //public BikeInput pressedInput;
    //public BikeInput releasedInput;

}

#region AirStates

[System.Serializable]
class airStateClass
{
    public Modular.States.State state;
    public AirState id;
}

public enum AirState
{
    Air,
    Grounded
}

#endregion

#region BikeStates

[System.Serializable]
class bikeStateClass
{
    public Modular.States.State state;
    public MotorbikeState id;
}

public enum MotorbikeState
{
    Normal,
    Drift,
    Boost
}

#endregion


public class MotorBikeController : Modulo
{
    [Header("Air States")]
    [SerializeField] AirState currentAirState;
    [SerializeField] List<airStateClass> airStatesList;

    Dictionary<AirState, State> airStatesDict;


    [Header("Bike States")]
    [SerializeField] MotorbikeState currentMotorbikeState;
    [SerializeField] List<bikeStateClass> motorBikeStatesList;

    Dictionary<MotorbikeState, State> motorBikeStatesDict;


    [SerializeField]
    MotorBikeInput motorBikeInput;

    [Header("GroundDetection")]
    [SerializeField] float rayStartHeight = 0.5f;
    [SerializeField] float rayLength = 2;
    [SerializeField] float rotationSpeed = 180;
    bool grounded = false;

    [SerializeField] Transform rearRay;
    [SerializeField] Transform frontRay;

    [SerializeField] LayerMask groundLayers;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform bikeVisual;

    [Header("Motorbike Stats")]
    public MotorbikeStat motorbikeStats;

    [Header("Steering")]
    [SerializeField] private float leanAngle = 40f;
    [SerializeField] private float leanSmoothness = 6f;

    [Header("Drift")]
    [SerializeField] float driftGrip = 2f;
    [SerializeField] float driftSteeringMultiplier = 1.8f;
    [SerializeField] float driftImpulse = 3;

    [Header("Drift Visuals")]
    [SerializeField] float driftVisualMultiplier = 0.5f;
    [SerializeField] float driftVisualSmoothness = 5f;

    float currentDriftVisualAngle = 0;

    [Header("Boost")]
    [SerializeField] float boostInitialForce = 100;
    [SerializeField] BoostManager boostManager;

    [Header("PhysicsCorrection")]
    [SerializeField] float downForcePerSpeed = 12;
    [SerializeField] float maxDownForce = 1500;

    [Header("AirState")]
    [SerializeField] float gravity = 1000;

    [Header("Ground Hit Settings")]
    [SerializeField] float groundHitHeightThreshold = 10;
    [SerializeField] ModuloEvent onGroundHitEvent;

    float currentMaxHeight = 0;

    [Header("Crash Settings")]
    [SerializeField] float crashSlowdown = 0.7f;
    [SerializeField] float crashBounceForce = 4f;
    [SerializeField] float crashUpwardForce = 1.5f;
    [SerializeField] float crashRotationForce = 2f;
    [SerializeField] float crashCooldown = 2;
    [SerializeField] float crashImpactThreshold = 5;

    [SerializeField] ObjectPoolSO crashPool;

    [SerializeField] ModuloEvent onCrashEvent;

    int crashCooldownIntMiliseconds;
    bool canCrash = true;

    [SerializeField] LayerMask crasheableLayer;


    private float currentLean;

    float speed;

    #region InitializationFunctions


    //lo ideal es que lo iniciemos en el editor para no sobrecargar el juego PERO BUENO NO FUNCIONA ESO
    void Awake()
    {
        InitializeAll();
    }

    [ContextMenu("InitializeAll")]

    void InitializeAll()
    {
        InitializeBikeStatesDict();
        InitializeAirStatesDict();
        InitializeVariables();
        InitializeEvents();
    }

    //inicializa el diccionario de AirStates
    void InitializeAirStatesDict()
    {
        airStatesDict = new Dictionary<AirState, State>();

        foreach (airStateClass currentairStateClass in airStatesList)
        {
            //iniciamos el state antes de sumarlo
            currentairStateClass.state.InitState();
            airStatesDict.Add(currentairStateClass.id, currentairStateClass.state);
        }

    }

    //inicializa el diccionario de motorBikeStates
    void InitializeBikeStatesDict()
    {
        motorBikeStatesDict = new Dictionary<MotorbikeState, State>();

        foreach (bikeStateClass currentBikeStateClass in motorBikeStatesList)
        {
            //iniciamos el state antes de sumarlo
            currentBikeStateClass.state.InitState();
            motorBikeStatesDict.Add(currentBikeStateClass.id, currentBikeStateClass.state);
        }

    }

    void InitializeVariables()
    {
        crashCooldownIntMiliseconds = Mathf.RoundToInt(crashCooldown * 1000);
    }

    void InitializeEvents()
    {
        onCrashEvent.InitializeEvent();
        onGroundHitEvent.InitializeEvent();
    }

    #endregion



    public override void Execute()
    {
        base.Execute();

        MotorBikePhysics();
    }

    #region StateMotorbikeStateFunctions

    //se puede cambiar el motorbikestate? retorna true o false (para tener código nativo que se ejecute una sola vez)
    bool CanChangeMotorbikeState(MotorbikeState newState)
    {
        //comprobamos si efectivamente hubo un cambio de estado
        if (newState != currentMotorbikeState)
        {
            ExitMotorbikeState(currentMotorbikeState);
            EnterMotorbikeState(newState);

            currentMotorbikeState = newState;
            return true;
        }
        return false;
    }

    bool CanReleaseMotorbikeState(MotorbikeState releasedState)
    {
        if (releasedState == currentMotorbikeState)
        {
            ExitMotorbikeState(currentMotorbikeState);
            EnterMotorbikeState(MotorbikeState.Normal);
            currentMotorbikeState = MotorbikeState.Normal;

            return true;
        }
        return false;
    }

    void EnterMotorbikeState(MotorbikeState motorBikeStateToEnter)
    {
        motorBikeStatesDict[motorBikeStateToEnter].EnterState();
    }

    void ExitMotorbikeState(MotorbikeState motorBikeStateToExit)
    {
        motorBikeStatesDict[motorBikeStateToExit].ExitState();
    }

    #endregion

    #region StateAirFunctions

    bool CanChangeAirState(AirState newState)
    {
        //comprobamos si efectivamente hubo un cambio de estado
        if (newState != currentAirState)
        {
            ExitAirState(currentAirState);
            EnterAirState(newState);

            currentAirState = newState;
            return true;
        }
        return false;
    }


    void EnterAirState(AirState airStateToEnter)
    {
        airStatesDict[airStateToEnter].EnterState();
    }

    void ExitAirState(AirState airStateToExit)
    {
        airStatesDict[airStateToExit].ExitState();
    }


    #endregion

    #region InputFunctions
    public void SetMotorbikeControllerInput(MotorBikeInput newMotorbikeInput)
    {
        motorBikeInput = newMotorbikeInput;
    }

    public void GetInputDown(BikeInput currentInputDown)
    {

        if (currentAirState == AirState.Grounded)
        {
            switch (currentInputDown)
            {
                case BikeInput.Drift:
                    if (CanChangeMotorbikeState(MotorbikeState.Drift))
                    {
                        StartDrift();
                    }
                    break;

                case BikeInput.Boost:
                    if (CanChangeMotorbikeState(MotorbikeState.Boost))
                    {
                        StartBoost();
                    }
                    break;

            }
        }


    }

    public void GetInputRelease(BikeInput currentInputRelease)
    {
        if (currentAirState == AirState.Grounded)
        {
            switch (currentInputRelease)
            {
                case BikeInput.Drift:
                    CanReleaseMotorbikeState(MotorbikeState.Drift);
                    break;

                case BikeInput.Boost:
                    CanReleaseMotorbikeState(MotorbikeState.Boost);
                    break;


            }

        }
    }

    void MotorBikePhysics()
    {
        GroundDetection();

        if (currentAirState == AirState.Grounded)
        {
            MotorbikeStateDetection();

        }
        else
        {
            Falling();
        }

    }
    #endregion
    void MotorbikeStateDetection()
    {
        InputGrounded();

        switch (currentMotorbikeState)
        {
            case MotorbikeState.Normal:

                Accelerate(motorBikeInput.accelerate);
                Brake(motorBikeInput.brake);
                Steering(motorBikeInput.steering);
                SpeedLimit(motorBikeInput.accelerate, motorBikeInput.brake);
                UpdateNormalBikeVisual();
                LimitLateralFriction();
                DownForce();
                break;

            case MotorbikeState.Drift:
                ApplyLateralGrip();
                Accelerate(motorBikeInput.accelerate);
                SteeringDrift(motorBikeInput.steering);
                UpdateDriftVisual();
                Brake(motorBikeInput.brake);
                SpeedLimit(motorBikeInput.accelerate, motorBikeInput.brake);
                DownForce();
                break;

            case MotorbikeState.Boost:
                Accelerate(motorBikeInput.accelerate);
                Brake(motorBikeInput.brake);
                Steering(motorBikeInput.steering);
                //SpeedLimit(motorBikeInput.accelerate, motorBikeInput.brake);
                CheckBoost();
                SubstractBoost();
                UpdateNormalBikeVisual();
                LimitLateralFriction();
                DownForce();
                break;
        }
    }

    void InputGrounded()
    {

        //FORMA MUY SUCIA DE MANEJAR EL INPUT, REHACERLO DESPUÉS
        //esto es comprobación porque se ejecuta en FixedUpdate, para que no entre mil veces en el mismo estado

        /*
        if (motorBikeInput.drift)
        {
            if (CanChangeMotorbikeState(MotorbikeState.Drift))
            {
                StartDrift();
            }
        }
        else
        {
            if (motorBikeInput.boost)
            {
                if (CanChangeMotorbikeState(MotorbikeState.Boost))
                {
                    StartBoost();
                }

            }
            else
            {
                StopBoost();
                CanChangeMotorbikeState(MotorbikeState.Normal);
            }

        }

        


        /*
        if (motorBikeInput.drift)
        {
            StartDrift();
        }
        else
        {
            if (motorBikeInput.boost)
            {
                StartBoost();
            }
            else
            {
                StopBoost();
            }
        }
        */
    }


    void GroundDetection()
    {
        Vector3 frontOrigin = frontRay.position + Vector3.up * rayStartHeight;
        Vector3 rearOrigin = rearRay.position + Vector3.up * rayStartHeight;

        bool frontGrounded = Physics.Raycast(frontOrigin, Vector3.down, out RaycastHit frontHit, rayLength, groundLayers);
        bool rearGrounded = Physics.Raycast(rearOrigin, Vector3.down, out RaycastHit rearHit, rayLength, groundLayers);

        // Require both points to detect the ground.
        if (!frontGrounded || !rearGrounded)
        {
            grounded = false;

            CheckCurrentMaxHeight();


            if (CanChangeAirState(AirState.Air))
            {
                StopBoost();
                CanChangeMotorbikeState(MotorbikeState.Normal);
            }


        }
        else
        {
            // Calculate terrain direction.
            Vector3 groundForward = (frontHit.point - rearHit.point).normalized;

            // Calculate desired bike orientation.
            Quaternion targetRotation = Quaternion.LookRotation(groundForward, Vector3.up);

            // Smoothly rotate the Rigidbody.
            Quaternion newRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(newRotation);
            grounded = true;

            //vamos a hacer el evento de groundHit, (camera shake + sonido)
            if (CanChangeAirState(AirState.Grounded))
            {
                //si estuvo más tiempo que el groundHitThreshold, triggea groundHit
                if (currentMaxHeight > groundHitHeightThreshold)
                {
                    GroundHit();
                }
                //resetCurrentMaxHeight
                currentMaxHeight = 0;

            }
        }

    }

    void GroundHit()
    {
        onGroundHitEvent.CallModuloEvent();
    }

    #region NormalFunctions
    void Accelerate(float accelerate)
    {
        // Acceleration
        if (accelerate > 0)
        {
            rb.AddForce(
                transform.forward * accelerate * motorbikeStats.acceleration,
                ForceMode.Acceleration
            );
        }
    }
    void Brake(float brake)
    {
        // Braking
        if (brake > 0)
        {
            Vector3 velocity = rb.linearVelocity;
            rb.linearVelocity = Vector3.MoveTowards(
                velocity,
                Vector3.zero,
                motorbikeStats.braking * Time.fixedDeltaTime
            );
        }
    }

    void Steering(float steer)
    {
        // Steering
        speed = rb.linearVelocity.magnitude;
        float speedFactor = Mathf.Clamp01(speed / 8f);

        float turnAmount = steer * motorbikeStats.steeringSpeed * speedFactor * Time.fixedDeltaTime;

        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, turnAmount, 0));

        // Visual leaning
        float targetLean = -steer * leanAngle * speedFactor;

        currentLean = Mathf.Lerp(currentLean, targetLean, leanSmoothness * Time.fixedDeltaTime);

        bikeVisual.localRotation = Quaternion.Euler(0, 0, currentLean);
    }
    void UpdateNormalBikeVisual()
    {
        currentDriftVisualAngle = Mathf.Lerp(currentDriftVisualAngle, 0, driftVisualSmoothness * Time.fixedDeltaTime);
        bikeVisual.localRotation = Quaternion.Euler(bikeVisual.localEulerAngles.x, currentDriftVisualAngle, bikeVisual.localEulerAngles.z);
    }
    void SpeedLimit(float acceleration, float brake)
    {
        // Speed limit
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        if (horizontalVelocity.magnitude > motorbikeStats.maxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized * motorbikeStats.maxSpeed;

            rb.linearVelocity = new Vector3(
                horizontalVelocity.x,
                rb.linearVelocity.y,
                horizontalVelocity.z
            );
        }

        // Natural deceleration
        if (acceleration <= 0 && brake <= 0)
        {
            rb.AddForce(
                -horizontalVelocity.normalized * motorbikeStats.drag,
                ForceMode.Acceleration
            );
        }
    }

    //para la conduccion normal NO QUEREMOS QUE SE DESLICE
    void LimitLateralFriction()
    {
        Vector3 velocity = rb.linearVelocity;

        Vector3 lateralVelocity = transform.right * Vector3.Dot(velocity, transform.right);

        lateralVelocity = Vector3.MoveTowards(lateralVelocity, Vector3.zero, motorbikeStats.reducedLateralFriction * Time.fixedDeltaTime);

        rb.linearVelocity = velocity - (transform.right * Vector3.Dot(velocity, transform.right)) + lateralVelocity;
    }

    void DownForce()
    {
        Vector3 velocity = rb.linearVelocity;
        float forceAmount = Mathf.Min(speed * downForcePerSpeed, maxDownForce);

        rb.AddForce(-transform.up * forceAmount, ForceMode.Force);
    }

    #endregion

    #region DriftFunctions
    void StartDrift()
    {
        DriftInitialImpulse();
    }

    void DriftInitialImpulse()
    {
        float impulse = driftImpulse * speed;
        rb.AddForce(transform.right * motorBikeInput.steering * speed, ForceMode.VelocityChange);
    }

    void SteeringDrift(float steer)
    {
        speed = rb.linearVelocity.magnitude;
        float speedFactor = Mathf.Clamp01(speed / 8f);

        float turnAmount =
            steer *
            motorbikeStats.steeringSpeed *
            speedFactor *
            driftSteeringMultiplier *
            Time.fixedDeltaTime;

        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, turnAmount, 0));

        float targetLean = -steer * leanAngle * speedFactor;

        currentLean = Mathf.Lerp(currentLean, targetLean, leanSmoothness * Time.fixedDeltaTime);

        bikeVisual.localRotation = Quaternion.Euler(0, 0, currentLean);
    }

    void ApplyLateralGrip()
    {
        Vector3 lateralVelocity = Vector3.Project(rb.linearVelocity, transform.right);

        float grip = driftGrip;

        rb.AddForce(-lateralVelocity * grip, ForceMode.Acceleration);
    }

    void UpdateDriftVisual()
    {
        float targetAngle = driftVisualMultiplier * GetDriftAngle();

        currentDriftVisualAngle = Mathf.Lerp(currentDriftVisualAngle, targetAngle, driftVisualSmoothness * Time.fixedDeltaTime);
        bikeVisual.localRotation = Quaternion.Euler(bikeVisual.localEulerAngles.x, currentDriftVisualAngle, bikeVisual.localEulerAngles.z);
    }

    #endregion

    #region BoostFunctions

    void StartBoost()
    {
        float currentBoost = boostManager.GetCurrentBoost();

        if (currentBoost > 0)
        {
            AddForceFoward();
            boostManager.StopRecharge();
        }
    }

    void AddForceFoward()
    {
        rb.AddForce(rb.transform.forward * boostInitialForce, ForceMode.VelocityChange);
    }

    void SubstractBoost()
    {
        boostManager.SubstractBoost(Time.fixedDeltaTime);
    }

    void CheckBoost()
    {
        if (boostManager.GetCurrentBoost() <= 0)
        {
            StopBoost();
        }
    }

    void StopBoost()
    {
        boostManager.TriggerRecharge();
        CanReleaseMotorbikeState(MotorbikeState.Boost);
    }

    #endregion

    #region AirFunctions

    void Falling()
    {
        rb.AddForce(-rb.transform.up * gravity);
    }
    void CheckCurrentMaxHeight()
    {
        //disparamos el ray para ver a qué distancia estamos del suelo
        Vector3 frontOrigin = frontRay.position + Vector3.up * rayStartHeight;
        Vector3 rearOrigin = rearRay.position + Vector3.up * rayStartHeight;

        Physics.Raycast(frontOrigin, Vector3.down, out RaycastHit frontHit, groundLayers);
        Physics.Raycast(rearOrigin, Vector3.down, out RaycastHit rearHit, groundLayers);

        float frontHeight = frontHit.distance;
        float rearHeight = rearHit.distance;

        float greaterHeight;

        if (frontHeight > rearHeight)
        {
            greaterHeight = frontHeight;
        }
        else
        {
            greaterHeight = rearHeight;
        }


        if (greaterHeight > currentMaxHeight)
        {
            currentMaxHeight = greaterHeight;
        }


    }

    #endregion

    #region SharedVariables
    public float GetRelativeSpeed()
    {
        float relativSpeed = Mathf.Clamp01(speed / motorbikeStats.maxSpeed);

        return relativSpeed;
    }

    public float GetSpeed()
    {
        return rb.linearVelocity.magnitude;
    }
    public float GetAccelerationInput()
    {
        return motorBikeInput.accelerate;
    }

    public float GetDriftAngle()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0;

        if (velocity.sqrMagnitude < 0.01f) return 0;

        return Vector3.SignedAngle(transform.forward, velocity.normalized, Vector3.up);
    }

    #endregion

    #region SharedMotorbikeStats

    #endregion

    #region CrashBehaviour

    public void Crash(Vector3 collisionNormal)
    {
        CrashSlowDown();
        CrashBounce(collisionNormal);
        CrashRotation();
        onCrashEvent.CallModuloEvent();

    }

    void CrashSlowDown()
    {
        // 1. Reduce velocity
        rb.linearVelocity *= crashSlowdown;

    }

    void CrashBounce(Vector3 collisionNormal)
    {
        // Calculate bounce direction
        Vector3 bounceDirection = collisionNormal.normalized;

        // Apply bounce impulse
        Vector3 bounceForce = bounceDirection * crashBounceForce + Vector3.up * crashUpwardForce;

        rb.AddForce(bounceForce, ForceMode.Impulse);
    }

    void CrashRotation()
    {
        // Add a little rotational kick
        // (useful if you allow some Rigidbody rotation)
        rb.AddTorque(transform.forward * crashRotationForce, ForceMode.Impulse);
    }

    void SpawnCrashPooleable(Vector3 pos)
    {
        crashPool.PoolObject(pos, Quaternion.identity);
    }

    async Task CrashCooldown()
    {
        canCrash = false;
        await Task.Delay(crashCooldownIntMiliseconds);
        canCrash = true;
    }

    void OnCollisionEnter(Collision collision)
    {

        if (!canCrash)
        {
            return;
        }

        if (((1 << collision.gameObject.layer) & crasheableLayer) != 0)
        {
            ContactPoint contact = collision.GetContact(0);
            float impact = -Vector3.Dot(collision.relativeVelocity, -contact.normal);

            if (impact > crashImpactThreshold)
            {
                {
                    Crash(contact.normal);
                    StartCoroutine(CrashLean(contact.normal.z));

                    CrashCooldown();
                    SpawnCrashPooleable(contact.point);
                }
            }
        }

    }

    IEnumerator CrashLean(float direction)
    {
        float duration = 0.2f;
        float elapsed = 0f;

        float initialLean = currentLean;
        float targetLean = direction * 25f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / duration;

            currentLean = Mathf.Lerp(initialLean, targetLean, t);

            bikeVisual.localRotation = Quaternion.Euler(bikeVisual.localEulerAngles.x, bikeVisual.localEulerAngles.y, currentLean);

            yield return null;
        }
    }

    #endregion
}

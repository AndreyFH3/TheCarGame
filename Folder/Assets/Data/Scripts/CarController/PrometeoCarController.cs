/*
MESSAGE FROM CREATOR: This script was coded by Mena. You can use it in your games either these are commercial or
personal projects. You can even add or remove functions as you wish. However, you cannot sell copies of this
script by itself, since it is originally distributed as a free product.
I wish you the best for your project. Good luck!

P.S: If you need more cars, you can check my other vehicle assets on the Unity Asset Store, perhaps you could find
something useful for your game. Best regards, Mena.
*/

using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PrometeoCarController : MonoBehaviour
{
    [Header("Driving")]
    public int maxSpeed = 90;
    public int maxReverseSpeed = 45;
    public int accelerationMultiplier = 2;
    public int maxSteeringAngle = 27;
    public float steeringSpeed = 0.5f;
    public int brakeForce = 350;
    public int decelerationMultiplier = 2;
    [Range(0, 1)] public float handbrakeDriftMultiplier;
    public Vector3 bodyMassCenter;

    [Header("Wheels")]
    public GameObject frontLeftMesh;
    public WheelCollider frontLeftCollider;
    public GameObject frontRightMesh;
    public WheelCollider frontRightCollider;
    public GameObject rearLeftMesh;
    public WheelCollider rearLeftCollider;
    public GameObject rearRightMesh;
    public WheelCollider rearRightCollider;

    [Header("Effects")]
    public bool useEffects;
    public ParticleSystem RLWParticleSystem;
    public ParticleSystem RRWParticleSystem;
    public TrailRenderer RLWTireSkid;
    public TrailRenderer RRWTireSkid;

    public bool useUI;
    [SerializeField] private TMP_Text carSpeedText;
    public bool useSounds;
    public AudioSource carEngineSound;
    public AudioSource tireScreechSound;

    [Header("Touch controls")]
    public bool useTouchControls;
    public GameObject throttleButton;
    public GameObject reverseButton;
    public GameObject turnRightButton;
    public GameObject turnLeftButton;
    public GameObject handbrakeButton;

    public float carSpeed { get; private set; }
    public event Action<float> OnSpeedChanged;
    public event Action OnDrift;

    private Rigidbody body;
    private WheelCollider[] wheels;
    private WheelFrictionCurve rearLeftGrip;
    private WheelFrictionCurve rearRightGrip;
    private PrometeoTouchInput throttleInput;
    private PrometeoTouchInput reverseInput;
    private PrometeoTouchInput rightInput;
    private PrometeoTouchInput leftInput;
    private PrometeoTouchInput handbrakeInput;
    private TouchInputView touchView;
    private bool drivingEnabled = true;
    private bool canUseTouch;
    private float throttle;
    private float steering;
    private float handbrake;
    private float enginePitch;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        wheels = new[] { frontLeftCollider, frontRightCollider, rearLeftCollider, rearRightCollider };
        if (!frontLeftCollider || !frontRightCollider || !rearLeftCollider || !rearRightCollider)
        {
            Debug.LogError("All four WheelColliders must be assigned.", this);
            enabled = false;
            return;
        }

        body.centerOfMass = bodyMassCenter;
        if (body.interpolation == RigidbodyInterpolation.None)
            body.interpolation = RigidbodyInterpolation.Interpolate;
        rearLeftGrip = rearLeftCollider.sidewaysFriction;
        rearRightGrip = rearRightCollider.sidewaysFriction;
        if (carEngineSound)
            enginePitch = carEngineSound.pitch;

        BindTouchControls();
    }

    public void Init(CarSettings settings, bool isMobile)
    {
        if (settings != null)
        {
            maxSpeed = settings.MaxSpeed;
            maxReverseSpeed = settings.MaxReverseSpeed;
            accelerationMultiplier = settings.AccelerationMultiplayer;
            maxSteeringAngle = settings.MaxSteeringAngle;
            steeringSpeed = settings.SteeringSpeed;
            brakeForce = settings.BrakeForce;
            decelerationMultiplier = settings.DecelerationMultiplayer;
            handbrakeDriftMultiplier = settings.DriftMultiplayer;
        }

#if !UNITY_EDITOR
        if (isMobile && Game.Config.views.GetTouchInputView)
        {
            touchView = Instantiate(Game.Config.views.GetTouchInputView);
            throttleButton = touchView.Forward;
            reverseButton = touchView.Back;
            turnRightButton = touchView.Right;
            turnLeftButton = touchView.Left;
            handbrakeButton = touchView.Brakes;
            useTouchControls = true;
            BindTouchControls();
        }
#endif
    }

    private void BindTouchControls()
    {
        throttleInput = GetTouchButton(throttleButton);
        reverseInput = GetTouchButton(reverseButton);
        rightInput = GetTouchButton(turnRightButton);
        leftInput = GetTouchButton(turnLeftButton);
        handbrakeInput = GetTouchButton(handbrakeButton);
        canUseTouch = useTouchControls && throttleInput && reverseInput && rightInput && leftInput && handbrakeInput;
    }

    private static PrometeoTouchInput GetTouchButton(GameObject button)
    {
        return button ? button.GetComponent<PrometeoTouchInput>() : null;
    }

    public void SetDrivingEnabled(bool value)
    {
        drivingEnabled = value;
        if (touchView)
            touchView.gameObject.SetActive(value);
        if (!enabled || value)
            return;

        throttle = 0f;
        handbrake = 0f;
        rearLeftCollider.sidewaysFriction = rearLeftGrip;
        rearRightCollider.sidewaysFriction = rearRightGrip;
        SetWheelTorque(0f, brakeForce, brakeForce);
        UpdateEffects(false, false);
    }

    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        Vector3 localVelocity = transform.InverseTransformDirection(velocity);
        Vector3 planarVelocity = Vector3.ProjectOnPlane(velocity, Vector3.up);
        carSpeed = planarVelocity.magnitude * 3.6f;
        if (drivingEnabled)
        {
            float driveInput = ReadAxis(KeyCode.W, KeyCode.S, throttleInput, reverseInput);
            float steerInput = ReadAxis(KeyCode.D, KeyCode.A, rightInput, leftInput);
            bool handbrakePressed = canUseTouch ? handbrakeInput.buttonPressed : Input.GetKey(KeyCode.Space);

            UpdateSteering(steerInput);
            UpdateDrive(driveInput, handbrakePressed, localVelocity.z, planarVelocity);

            bool grounded = frontLeftCollider.isGrounded || frontRightCollider.isGrounded ||
                            rearLeftCollider.isGrounded || rearRightCollider.isGrounded;
            bool drifting = grounded && localVelocity.z > 0f && carSpeed > 30f &&
                            Mathf.Abs(localVelocity.x) > 2.5f &&
                            Mathf.Abs(localVelocity.x) > localVelocity.z * 0.18f;
            UpdateEffects(drifting, grounded && handbrakePressed && carSpeed > 12f);
            if (drifting)
                OnDrift?.Invoke();
        }

        float displaySpeed = Mathf.Round(carSpeed);
        OnSpeedChanged?.Invoke(displaySpeed);
        if (useUI && carSpeedText)
            carSpeedText.text = displaySpeed.ToString();
    }

    private float ReadAxis(KeyCode positiveKey, KeyCode negativeKey, PrometeoTouchInput positive, PrometeoTouchInput negative)
    {
        bool positiveHeld = canUseTouch ? positive.buttonPressed : Input.GetKey(positiveKey);
        bool negativeHeld = canUseTouch ? negative.buttonPressed : Input.GetKey(negativeKey);
        return (positiveHeld ? 1f : 0f) - (negativeHeld ? 1f : 0f);
    }

    private void UpdateSteering(float input)
    {
        float speedFraction = carSpeed / Mathf.Max(maxSpeed, 1);
        float angle = maxSteeringAngle * Mathf.Lerp(1f, 0.45f, speedFraction);
        steering = Mathf.MoveTowards(steering, input * angle, maxSteeringAngle * steeringSpeed * 10f * Time.fixedDeltaTime);
        frontLeftCollider.steerAngle = steering;
        frontRightCollider.steerAngle = steering;
    }

    private void UpdateDrive(float input, bool handbrakePressed, float forwardSpeed, Vector3 planarVelocity)
    {
        bool reversingDirection = input * forwardSpeed < -0.75f;
        float speedLimit = input < 0f ? maxReverseSpeed : maxSpeed;
        float torqueFactor = 1f - Mathf.InverseLerp(speedLimit * 0.85f, speedLimit, Mathf.Abs(forwardSpeed) * 3.6f);
        float targetThrottle = reversingDirection || handbrakePressed ? 0f : input;
        if (targetThrottle * throttle < 0f)
            throttle = 0f;
        throttle = Mathf.MoveTowards(throttle, targetThrottle, 3f * Time.fixedDeltaTime);

        handbrake = Mathf.MoveTowards(handbrake, handbrakePressed ? 1f : 0f,
            (handbrakePressed ? 5f : 2.5f) * Time.fixedDeltaTime);
        float grip = 1f - 0.55f * Mathf.Clamp01(handbrakeDriftMultiplier) * handbrake;
        rearLeftCollider.sidewaysFriction = ScaleGrip(rearLeftGrip, grip);
        rearRightCollider.sidewaysFriction = ScaleGrip(rearRightGrip, grip);

        float serviceBrake = reversingDirection ? brakeForce : 0f;
        float rearBrake = Mathf.Max(serviceBrake, brakeForce * handbrake * 0.5f);
        float torque = targetThrottle == 0f ? 0f : accelerationMultiplier * 170f * throttle * torqueFactor;
        SetWheelTorque(torque, serviceBrake, rearBrake);

        if (input == 0f && !handbrakePressed && (rearLeftCollider.isGrounded || rearRightCollider.isGrounded))
            body.AddForce(-planarVelocity * (0.25f * decelerationMultiplier), ForceMode.Acceleration);
    }

    private static WheelFrictionCurve ScaleGrip(WheelFrictionCurve curve, float factor)
    {
        curve.stiffness *= factor;
        return curve;
    }

    private void SetWheelTorque(float torque, float frontBrake, float rearBrake)
    {
        for (int i = 0; i < wheels.Length; i++)
        {
            wheels[i].motorTorque = torque;
            wheels[i].brakeTorque = i < 2 ? frontBrake : rearBrake;
        }
    }

    private void LateUpdate()
    {
        UpdateWheelMesh(frontLeftCollider, frontLeftMesh);
        UpdateWheelMesh(frontRightCollider, frontRightMesh);
        UpdateWheelMesh(rearLeftCollider, rearLeftMesh);
        UpdateWheelMesh(rearRightCollider, rearRightMesh);
    }

    private static void UpdateWheelMesh(WheelCollider wheel, GameObject mesh)
    {
        if (!mesh)
            return;

        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        mesh.transform.SetPositionAndRotation(position, rotation);
    }

    private void UpdateEffects(bool drifting, bool skidding)
    {
        if (RLWTireSkid)
            RLWTireSkid.emitting = useEffects && (drifting || skidding);
        if (RRWTireSkid)
            RRWTireSkid.emitting = useEffects && (drifting || skidding);

        SetSmoke(RLWParticleSystem, useEffects && drifting);
        SetSmoke(RRWParticleSystem, useEffects && drifting);

        if (carEngineSound)
        {
            if (useSounds)
                carEngineSound.pitch = enginePitch + carSpeed / 90f;
            else if (carEngineSound.isPlaying)
                carEngineSound.Stop();
        }

        if (tireScreechSound)
        {
            bool play = useSounds && (drifting || skidding);
            if (play && !tireScreechSound.isPlaying)
                tireScreechSound.Play();
            else if (!play && tireScreechSound.isPlaying)
                tireScreechSound.Stop();
        }
    }

    private static void SetSmoke(ParticleSystem smoke, bool playing)
    {
        if (!smoke || smoke.isEmitting == playing)
            return;

        if (playing)
            smoke.Play();
        else
            smoke.Stop();
    }
}

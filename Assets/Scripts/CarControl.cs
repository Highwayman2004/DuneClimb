using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class CarControl : MonoBehaviour
{
    [Header("Collision Audio")]
    [SerializeField] float minCollisionSpeed = 2f;
    [SerializeField] float maxCollisionSpeed = 15f;

    [SerializeField] SteeringWheel steeringWheel;
    [SerializeField] GearLever gearLever;
    [SerializeField] FuelController fuelController;
    [SerializeField] Phone phone;
    [SerializeField] Magnet magnet;
    [Space]
    [SerializeField] UpgradeSO speedUpgrade;
    [Space]
    [SerializeField] float motorTorque = 2000f;
    [SerializeField] float brakeTorque = 2000f;
    [SerializeField] float maxSpeed = 20f;
    [SerializeField] float steeringRange = 30f;
    [SerializeField] float steeringRangeAtMaxSpeed = 10f;
    [SerializeField] float centreOfGravityOffset = -1f;
    [SerializeField] bool useKeyboard;

    [Header("Engine Audio")]
    [SerializeField] float minEnginePitch = 0.8f;
    [SerializeField] float maxEnginePitch = 1.8f;
    [SerializeField] float enginePitchSpeed = 3f;

    [Header("Sand Driving Audio")]
    [SerializeField] float maxSandVolume = 0.1f;

    [Header("Driving Wind Audio")]
    private AudioSource drivingWindSound;
    private float maxWindVolume;

    private float baseEngineVolume;

    private AudioSource sandSound;
    private AudioSource engineSound;
    private WheelControl[] wheels;
    private Rigidbody rigidBody;

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();

        Vector3 centerOfMass = rigidBody.centerOfMass;
        centerOfMass.y += centreOfGravityOffset;
        rigidBody.centerOfMass = centerOfMass;

        wheels = GetComponentsInChildren<WheelControl>();

        if (useKeyboard)
        {
            steeringWheel.SetForKeyboard();
            gearLever.SetForKeyboard();
            phone.SetForKeyboard();
            magnet.SetForKeyboard();
        }

        engineSound = AudioManager.PlaySoundOnObject(
            "engine_idle", transform, true);

        if (engineSound != null)
        {
            baseEngineVolume = engineSound.volume;
            engineSound.spatialBlend = 1f;
            engineSound.dopplerLevel = 0f;
            engineSound.minDistance = 2f;
            engineSound.maxDistance = 30f;
        }

        sandSound = AudioManager.PlaySoundOnObject(
            "sand_driving", transform, true
        );

        if (sandSound != null)
        {
            sandSound.volume = 0f;
            sandSound.spatialBlend = 1f;
            sandSound.dopplerLevel = 0f;
        }

        drivingWindSound = AudioManager.PlaySoundOnObject(
            "driving_wind", transform, true
        );

        if (drivingWindSound != null)
        {
            maxWindVolume = drivingWindSound.volume;

            drivingWindSound.volume = 0f;
            drivingWindSound.spatialBlend = 0f;
            drivingWindSound.dopplerLevel = 0f;
        }
    }

    void Update()
    {
        float forwardSpeed = Vector3.Dot(transform.forward, rigidBody.linearVelocity);
        fuelController.UseFuel(Mathf.Abs(forwardSpeed));

        UpdateEngineSound(Mathf.Abs(forwardSpeed));
        UpdateSandSound();
        UpdateWindSound();
    }

    void UpdateEngineSound(float speed)
    {
        if (engineSound == null)
            return;

        if (!fuelController.HasFuel)
        {
            engineSound.Stop();
            return;
        }

        float gear = gearLever.GetNormalizedSpeedValue();

        float topSpeed = maxSpeed * (1 + speedUpgrade.Value);

        float targetRPM;

        if (gear == 0f)
        {
            targetRPM = 0f;
        }
        else if (gear < 0f)
        {
            targetRPM = Mathf.Lerp(
                0.15f,
                0.8f,
                Mathf.InverseLerp(0f, topSpeed * 0.5f, speed)
            );
        }
        else if (gear == 0.5f)
        {
            targetRPM = Mathf.Lerp(
                0.15f,
                1f,
                Mathf.InverseLerp(0f, topSpeed * 0.6f, speed)
            );
        }
        else
        {
            targetRPM = Mathf.Lerp(
                0.1f,
                1f,
                Mathf.InverseLerp(0f, topSpeed, speed)
            );
        }

        float variation = Mathf.Lerp(
            0.98f,
            1.02f,
            Mathf.PerlinNoise(Time.time * 3f, 20f)
        );

        float targetPitch = Mathf.Lerp(
            minEnginePitch,
            maxEnginePitch,
            targetRPM
        ) * variation;

        float targetVolume = Mathf.Lerp(
            baseEngineVolume * 0.6f,
            baseEngineVolume,
            targetRPM
        );

        engineSound.pitch = Mathf.Lerp(
            engineSound.pitch,
            targetPitch,
            Time.deltaTime * enginePitchSpeed
        );

        engineSound.volume = Mathf.Lerp(
            engineSound.volume,
            targetVolume,
            Time.deltaTime * 4f
        );
    }

    void UpdateSandSound()
    {
        if (sandSound == null)
            return;

        float speed = rigidBody.linearVelocity.magnitude;

        bool grounded = false;

        foreach (var wheel in wheels)
        {
            if (wheel.WheelCollider.isGrounded)
            {
                grounded = true;
                break;
            }
        }

        float speedFactor = Mathf.InverseLerp(0.5f, maxSpeed, speed);

        // Natural volume fluctuations.
        float volumeNoise = Mathf.PerlinNoise(Time.time * 4f, 0f);
        float volumeVariation = Mathf.Lerp(0.3f, 1f, volumeNoise);

        // Natural pitch fluctuations.
        float pitchNoise = Mathf.PerlinNoise(Time.time * 2f, 10f);
        float pitchVariation = Mathf.Lerp(0.85f, 1.15f, pitchNoise);

        float targetVolume = grounded
            ? speedFactor * maxSandVolume * volumeVariation
            : 0f;

        sandSound.volume = Mathf.Lerp(
            sandSound.volume,
            targetVolume,
            Time.deltaTime * 10f
        );

        sandSound.pitch =
            Mathf.Lerp(0.8f, 1.3f, speedFactor) * pitchVariation;
    }

    void UpdateWindSound()
    {
        if (drivingWindSound == null)
            return;

        float speed = rigidBody.linearVelocity.magnitude;

        float speedFactor = Mathf.InverseLerp(
            2f,
            maxSpeed * (1 + speedUpgrade.Value),
            speed
        );

        float targetVolume =
            Mathf.Pow(speedFactor, 2f) * maxWindVolume;

        drivingWindSound.volume = Mathf.Lerp(
            drivingWindSound.volume,
            targetVolume,
            Time.deltaTime * 3f
        );

        drivingWindSound.pitch = Mathf.Lerp(
            0.8f, 1.2f, speedFactor
        );
    }


    void FixedUpdate()
    {
        float forwardSpeed = Vector3.Dot(transform.forward, rigidBody.linearVelocity);
        float speedFactor = Mathf.InverseLerp(0, maxSpeed * (1 + speedUpgrade.Value), Mathf.Abs(forwardSpeed));

        float steeringFactor = steeringWheel.GetNormalizedSteeringValue();
        float power = fuelController.HasFuel ? gearLever.GetNormalizedSpeedValue() : -Mathf.Sign(forwardSpeed);

        float currentMotorTorque = Mathf.Lerp(motorTorque, 0, speedFactor) * (1 + speedUpgrade.Value);
        float currentSteerRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        bool isAccelerating = Mathf.Sign(power) == Mathf.Sign(forwardSpeed);

        foreach (var wheel in wheels)
        {
            if (wheel.Steerable)
                wheel.WheelCollider.steerAngle = steeringFactor * currentSteerRange;

            if (isAccelerating)
            {
                if (wheel.Motorized)
                    wheel.WheelCollider.motorTorque = power * currentMotorTorque;
                wheel.WheelCollider.brakeTorque = 0f;
            }
            else
            {
                wheel.WheelCollider.motorTorque = 0f;
                wheel.WheelCollider.brakeTorque = Mathf.Abs(power) * brakeTorque;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed < minCollisionSpeed)
            return;

        AudioSource sound = AudioManager.PlaySoundOnObject(
            "car_collision", transform
        );

        if (sound != null)
        {
            float intensity = Mathf.InverseLerp(
                minCollisionSpeed,
                maxCollisionSpeed,
                impactSpeed
            );

            sound.volume *= Mathf.Lerp(0.2f, 1f, intensity);
        }
    }
}

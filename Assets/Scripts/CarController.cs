using System;
using UnityEngine;

/// Arcade car using WheelColliders. Add a Rigidbody (mass ~1400) and four WheelColliders.
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Wheels")]
    public WheelCollider frontL, frontR, rearL, rearR;
    public Transform frontLMesh, frontRMesh, rearLMesh, rearRMesh;

    [Header("Tuning")]
    public float motorTorque = 1800f;
    public float nitroTorque = 1400f;
    public float brakeTorque = 4500f;
    public float maxSteer = 32f;
    public float maxSpeedKmh = 140f;
    public float nitroMaxSpeedKmh = 190f;
    public Transform centerOfMass;   // empty child placed low and central
    public Transform exitPoint;      // empty child on the driver's side

    [Header("State")]
    public bool hasDriver;
    public float health = 100f;
    public int mistakes;

    public bool NitroActive { get; private set; }
    public event Action OnWrecked;

    Rigidbody rb;
    float lastHit;

    Vector3 Vel
    {
        get
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }
    }

    public float SpeedKmh { get { return Vel.magnitude * 3.6f; } }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (centerOfMass) rb.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
    }

    void FixedUpdate()
    {
        float throttle = 0f, steer = 0f;
        bool brake = false, nitro = false;
        if (hasDriver)
        {
            Vector2 a = InputHub.Axis();
            steer = a.x;
            throttle = Mathf.Clamp(a.y + (InputHub.Gas ? 1f : 0f), -1f, 1f);
            brake = InputHub.Brake || InputHub.Key(KeyCode.Space);
            nitro = InputHub.Nitro || InputHub.Key(KeyCode.LeftShift);
        }

        NitroActive = nitro && throttle > 0.1f;
        float speed = SpeedKmh;
        float fwdSpeed = Vector3.Dot(Vel, transform.forward);
        float limit = NitroActive ? nitroMaxSpeedKmh : maxSpeedKmh;

        float torque = throttle * motorTorque + (NitroActive ? nitroTorque : 0f);
        if (speed > limit && throttle > 0f) torque = 0f;

        float brakeT = 0f;
        if (!hasDriver) brakeT = brakeTorque * 0.6f;
        else if (brake) brakeT = brakeTorque;
        else if (throttle > 0.05f && fwdSpeed < -1f) { brakeT = brakeTorque * 0.6f; torque = 0f; }
        else if (throttle < -0.05f && fwdSpeed > 1f) { brakeT = brakeTorque * 0.6f; torque = 0f; }
        else if (Mathf.Abs(throttle) < 0.05f) brakeT = 400f;

        rearL.motorTorque = torque;
        rearR.motorTorque = torque;
        foreach (var w in new[] { frontL, frontR, rearL, rearR }) w.brakeTorque = brakeT;

        float angle = steer * Mathf.Lerp(maxSteer, maxSteer * 0.3f, Mathf.Clamp01(speed / maxSpeedKmh));
        frontL.steerAngle = angle;
        frontR.steerAngle = angle;

        Sync(frontL, frontLMesh); Sync(frontR, frontRMesh);
        Sync(rearL, rearLMesh); Sync(rearR, rearRMesh);
    }

    static void Sync(WheelCollider c, Transform m)
    {
        if (!m) return;
        c.GetWorldPose(out var p, out var q);
        m.SetPositionAndRotation(p, q);
    }

    void OnCollisionEnter(Collision c)
    {
        if (!hasDriver) return;
        if (c.relativeVelocity.magnitude < 5f || Time.time - lastHit < 0.7f) return;
        lastHit = Time.time;
        Damage(c.relativeVelocity.magnitude * 1.2f);
    }

    public void Damage(float amount)
    {
        health -= amount;
        mistakes++;
        if (health <= 0f) Wreck();
    }

    void Wreck()
    {
        health = 100f;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif
        rb.angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        transform.position += Vector3.up * 1.5f;
        if (GameManager.I) GameManager.I.AddCash(-50);
        OnWrecked?.Invoke();
    }
}

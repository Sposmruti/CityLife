using UnityEngine;

/// Third-person camera. On foot: drag the LookPad to orbit. In a car: follows the car's heading.
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public CarController car;
    public bool carMode;
    public float footDistance = 5.5f, carDistance = 9f;
    public float lookSensitivity = 0.15f, smooth = 8f;
    public LayerMask obstacleMask;            // set to your buildings/ground layers to stop clipping
    public float yaw, pitch = 15f;

    Camera cam;
    void Awake() { cam = GetComponent<Camera>(); }

    void LateUpdate()
    {
        if (target == null) return;
        Vector2 look = InputHub.ConsumeLook();
        if (carMode)
        {
            if (car != null && car.SpeedKmh > 5f)
                yaw = Mathf.LerpAngle(yaw, car.transform.eulerAngles.y, Time.deltaTime * 2.5f);
            pitch = 12f;
        }
        else
        {
            yaw += look.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -5f, 50f);
        }

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        float dist = carMode ? carDistance : footDistance;
        Vector3 pivot = target.position + Vector3.up * 1.6f;
        Vector3 dir = rot * Vector3.back;
        float d = dist;
        if (Physics.SphereCast(pivot, 0.3f, dir, out var hit, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            d = Mathf.Max(0.8f, hit.distance);

        Vector3 pos = pivot + dir * d;
        transform.position = Vector3.Lerp(transform.position, pos, 1f - Mathf.Exp(-smooth * Time.deltaTime));
        transform.LookAt(pivot);

        float fov = (carMode && car != null && car.NitroActive) ? 74f : 60f;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, Time.deltaTime * 4f);
    }
}

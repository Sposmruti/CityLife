using UnityEngine;

/// Third-person character. Needs a CharacterController. Animator (optional) needs a float parameter "Speed".
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cameraTransform;
    public CameraFollow camFollow;
    public CarController car;
    public Animator animator;
    public GameObject visual;           // the character model child; hidden while driving
    public float walkSpeed = 6f, rotateSpeed = 14f, gravity = -25f, interactRange = 5f;

    CharacterController cc;
    Vector3 vel;

    public bool InCar { get; private set; }
    public bool NearCar { get { return car != null && Vector3.Distance(transform.position, car.transform.position) < interactRange; } }

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Start()
    {
        camFollow.target = transform;
        camFollow.carMode = false;
    }

    void Update()
    {
        if (InputHub.KeyDown(KeyCode.E)) ToggleCar();

        if (InCar) { transform.position = car.transform.position; return; }

        Vector2 a = InputHub.Axis();
        Vector3 fwd = cameraTransform.forward; fwd.y = 0f; fwd.Normalize();
        Vector3 right = cameraTransform.right; right.y = 0f; right.Normalize();
        Vector3 dir = fwd * a.y + right * a.x;
        float m = Mathf.Clamp01(dir.magnitude);

        if (m > 0.05f)
        {
            dir.Normalize();
            Quaternion want = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, want, Time.deltaTime * rotateSpeed);
        }

        if (cc.isGrounded && vel.y < 0f) vel.y = -2f;
        vel.y += gravity * Time.deltaTime;
        cc.Move((dir * walkSpeed * m + Vector3.up * vel.y) * Time.deltaTime);

        if (animator) animator.SetFloat("Speed", m, 0.1f, Time.deltaTime);
    }

    /// Hook this to the "Drive / Exit car" UI button.
    public void ToggleCar()
    {
        if (!InCar)
        {
            if (!NearCar) return;
            InCar = true;
            cc.enabled = false;
            if (visual) visual.SetActive(false);
            car.hasDriver = true;
            camFollow.car = car;
            camFollow.target = car.transform;
            camFollow.carMode = true;
        }
        else
        {
            InCar = false;
            car.hasDriver = false;
            Vector3 pos = car.exitPoint ? car.exitPoint.position : car.transform.position - car.transform.right * 3f;
            transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, car.transform.eulerAngles.y, 0f));
            if (visual) visual.SetActive(true);
            cc.enabled = true;
            camFollow.target = transform;
            camFollow.carMode = false;
            camFollow.yaw = car.transform.eulerAngles.y;
        }
    }
}

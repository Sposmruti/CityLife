using UnityEngine;

/// On the Player root. 'water' is a ParticleSystem on the nozzle (hand/hose). Hold Spray (or F key) to extinguish fires in front.
public class WaterSpray : MonoBehaviour
{
    public PlayerController player;
    public ParticleSystem water;
    public Transform nozzle;
    public float range = 11f, coneAngle = 35f, damagePerSecond = 45f;
    public LayerMask fireMask = ~0;

    void Update()
    {
        bool on = (InputHub.Spray || InputHub.Key(KeyCode.F)) && !player.InCar;
        if (on && !water.isPlaying) water.Play();
        if (!on && water.isPlaying) water.Stop();
        if (!on) return;

        Vector3 flatFwd = Vector3.ProjectOnPlane(nozzle.forward, Vector3.up).normalized;
        var hits = Physics.OverlapSphere(nozzle.position, range, fireMask, QueryTriggerInteraction.Collide);
        foreach (var c in hits)
        {
            var fire = c.GetComponentInParent<FireSpot>();
            if (fire == null || fire.IsOut) continue;
            Vector3 d = Vector3.ProjectOnPlane(fire.transform.position - nozzle.position, Vector3.up);
            if (Vector3.Angle(flatFwd, d) < coneAngle)
                fire.Extinguish(damagePerSecond * Time.deltaTime);
        }
    }
}

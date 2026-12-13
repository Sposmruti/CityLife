using UnityEngine;

/// Fire prefab root. Add: flame ParticleSystems, optional Light, and a trigger SphereCollider (radius ~2) so the hose can hit it.
public class FireSpot : MonoBehaviour
{
    public float health = 100f;
    public ParticleSystem[] flames;
    public Light glow;

    public bool IsOut { get { return health <= 0f; } }

    public void Extinguish(float amount)
    {
        if (IsOut) return;
        health -= amount;
        float k = Mathf.Clamp01(health / 100f);
        transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1f, k);
        if (health <= 0f)
        {
            foreach (var f in flames) if (f) f.Stop();
            if (glow) glow.enabled = false;
            Destroy(gameObject, 3f);
        }
    }
}

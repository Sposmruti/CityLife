using UnityEngine;

/// Coin prefab: any mesh + trigger collider. Spins and reports pickup to the MissionManager.
public class Coin : MonoBehaviour
{
    void Update() { transform.Rotate(0f, 150f * Time.deltaTime, 0f, Space.World); }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null && other.GetComponentInParent<CarController>() == null) return;
        MissionManager.I.CoinCollected();
        Destroy(gameObject);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

public enum MissionType { Walk, Fire, Drive, Coins }

/// Endless missions. Place empty GameObjects around your city as 'spawnPoints' (road junctions, streets, parks).
public class MissionManager : MonoBehaviour
{
    public static MissionManager I { get; private set; }

    public PlayerController player;
    public CarController car;
    public Transform[] spawnPoints;
    public GameObject beaconPrefab, firePrefab, coinPrefab;
    public float minDistance = 60f, maxDistance = 170f;

    [Header("State (read only)")]
    public MissionType type;
    public string title, detail;
    public float timeLeft = -1f;
    public int coinsGot, coinsNeed, xpReward, cashReward;
    public Vector3 ArrowTarget { get; private set; }

    public event Action<string> OnToast;

    readonly List<FireSpot> fires = new List<FireSpot>();
    readonly List<GameObject> coins = new List<GameObject>();
    GameObject beacon;
    Vector3 target;
    int counter;

    public Transform Active { get { return player.InCar ? car.transform : player.transform; } }

    void Awake() { I = this; }
    void Start() { NewMission(); }

    public void NewMission()
    {
        Cleanup();
        type = (MissionType)(counter++ % 4);
        Vector3 a = Active.position;
        target = PickSpawn(a);
        float d = Vector3.Distance(a, target);
        int lv = GameManager.I.Data.level;
        car.mistakes = 0;
        timeLeft = -1f;

        switch (type)
        {
            case MissionType.Walk:
                title = "On foot: reach the beacon";
                xpReward = 40 + (int)(d / 4f) + lv * 8; cashReward = 30 + (int)(d / 3f);
                SpawnBeacon();
                break;
            case MissionType.Drive:
                title = "Deliver the parcel by car";
                timeLeft = d / 13f + 25f;
                xpReward = 55 + (int)(d / 3f) + lv * 8; cashReward = 60 + (int)(d / 2f);
                SpawnBeacon();
                break;
            case MissionType.Fire:
                title = "Put out the fires";
                xpReward = 70 + lv * 10; cashReward = 80 + lv * 10;
                SpawnBeacon();
                for (int i = 0; i < 3; i++)
                {
                    Vector3 p = Snap(target + new Vector3(UnityEngine.Random.Range(-5f, 5f), 0f, UnityEngine.Random.Range(-5f, 5f)));
                    var go = Instantiate(firePrefab, p, Quaternion.identity);
                    var f = go.GetComponent<FireSpot>();
                    if (f) fires.Add(f);
                }
                break;
            case MissionType.Coins:
                coinsNeed = 6 + lv / 2; coinsGot = 0;
                title = "Collect " + coinsNeed + " coins";
                xpReward = 50 + lv * 8; cashReward = 50 + coinsNeed * 5;
                for (int i = 0; i < coinsNeed + 4; i++)
                {
                    Vector3 p = PickSpawn(a, 15f, 120f) + new Vector3(UnityEngine.Random.Range(-4f, 4f), 0f, UnityEngine.Random.Range(-4f, 4f));
                    coins.Add(Instantiate(coinPrefab, Snap(p) + Vector3.up * 1.2f, Quaternion.identity));
                }
                break;
        }
    }

    void Update()
    {
        if (player == null) return;
        Vector3 a = Active.position;
        ArrowTarget = target;
        detail = "";

        switch (type)
        {
            case MissionType.Walk:
                detail = Mathf.RoundToInt(Flat(a, target)) + " m away";
                if (player.InCar) detail = "Leave the car to finish";
                else if (Flat(a, target) < 5f) Complete();
                break;

            case MissionType.Drive:
                timeLeft -= Time.deltaTime;
                detail = Mathf.RoundToInt(Flat(a, target)) + " m away";
                if (!player.InCar) detail = "Take the car to start";
                else if (Flat(a, target) < 6f) { Complete(); break; }
                if (timeLeft <= 0f) Fail("Time is up");
                else if (car.mistakes >= 12) Fail("Too many mistakes");
                break;

            case MissionType.Fire:
            {
                int left = 0; float best = float.MaxValue;
                foreach (var f in fires)
                {
                    if (f == null || f.IsOut) continue;
                    left++;
                    float d = Flat(a, f.transform.position);
                    if (d < best) { best = d; ArrowTarget = f.transform.position; }
                }
                detail = left + " fires left" + (player.InCar ? ", get out of the car" : "");
                if (left == 0) Complete();
                break;
            }

            case MissionType.Coins:
            {
                coins.RemoveAll(c => c == null);
                float best = float.MaxValue;
                foreach (var c in coins)
                {
                    float d = Flat(a, c.transform.position);
                    if (d < best) { best = d; ArrowTarget = c.transform.position; }
                }
                detail = coinsGot + " of " + coinsNeed + " collected";
                if (coinsGot >= coinsNeed) Complete();
                break;
            }
        }
    }

    public void CoinCollected()
    {
        coinsGot++;
        GameManager.I.AddCash(5);
        GameManager.I.AddXp(3);
    }

    void Complete()
    {
        OnToast?.Invoke("Mission complete: +" + xpReward + " XP, +$" + cashReward);
        GameManager.I.AddCash(cashReward);
        GameManager.I.AddXp(xpReward);
        NewMission();
    }

    void Fail(string why)
    {
        OnToast?.Invoke(why + ". New mission");
        NewMission();
    }

    void SpawnBeacon()
    {
        if (beaconPrefab) beacon = Instantiate(beaconPrefab, Snap(target), Quaternion.identity);
    }

    void Cleanup()
    {
        if (beacon) Destroy(beacon);
        foreach (var f in fires) if (f) Destroy(f.gameObject);
        fires.Clear();
        foreach (var c in coins) if (c) Destroy(c);
        coins.Clear();
    }

    Vector3 PickSpawn(Vector3 from, float min = -1f, float max = -1f)
    {
        if (min < 0f) min = minDistance;
        if (max < 0f) max = maxDistance;
        if (spawnPoints == null || spawnPoints.Length == 0) return from + Vector3.forward * 80f;
        for (int i = 0; i < 25; i++)
        {
            Vector3 p = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)].position;
            float d = Flat(from, p);
            if (d >= min && d <= max) return p;
        }
        return spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)].position;
    }

    static float Flat(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

    static Vector3 Snap(Vector3 p)
    {
        if (Physics.Raycast(p + Vector3.up * 50f, Vector3.down, out var h, 120f)) return h.point;
        return p;
    }
}

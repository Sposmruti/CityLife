using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Wire every field in the Inspector. Uses TextMeshPro; Images use Fill Method = Horizontal.
public class HUD : MonoBehaviour
{
    public PlayerController player;
    public CarController car;
    public Camera cam;

    [Header("Top bar")]
    public TMP_Text levelText, cashText, titleText, detailText;
    public Image xpFill;
    public RectTransform arrow;

    [Header("Driving")]
    public GameObject drivingPanel, pedals;
    public TMP_Text speedText, mistakesText, timerText;
    public Image healthFill;

    [Header("Buttons")]
    public GameObject sprayButton, interactButton, styleButton;
    public TMP_Text interactLabel;

    [Header("Toast")]
    public TMP_Text toastText;
    float toastUntil;

    void Start()
    {
        MissionManager.I.OnToast += Toast;
        GameManager.I.OnLevelUp += lv => Toast("Level " + lv + "! New styles unlocked, +$100");
    }

    void OnDestroy() { if (MissionManager.I) MissionManager.I.OnToast -= Toast; }

    public void Toast(string msg) { toastText.text = msg; toastUntil = Time.time + 2.5f; }

    void Update()
    {
        var g = GameManager.I.Data;
        var m = MissionManager.I;
        levelText.text = g.level.ToString();
        cashText.text = "$" + g.cash;
        xpFill.fillAmount = (float)g.xp / GameManager.I.XpNeeded(g.level);
        titleText.text = m.title;
        detailText.text = m.detail;

        bool inCar = player.InCar;
        drivingPanel.SetActive(inCar);
        pedals.SetActive(inCar);
        if (inCar)
        {
            speedText.text = Mathf.RoundToInt(car.SpeedKmh).ToString();
            healthFill.fillAmount = car.health / 100f;
            mistakesText.text = "Mistakes " + car.mistakes + "/12";
            if (m.timeLeft >= 0f)
            {
                int t = Mathf.Max(0, Mathf.CeilToInt(m.timeLeft));
                timerText.text = (t / 60) + ":" + (t % 60).ToString("00");
            }
            else timerText.text = "";
        }

        sprayButton.SetActive(!inCar && m.type == MissionType.Fire);
        interactButton.SetActive(inCar || player.NearCar);
        interactLabel.text = inCar ? "Exit car" : "Drive";
        styleButton.SetActive(!inCar);

        Vector3 to = m.ArrowTarget - m.Active.position; to.y = 0f;
        Vector3 f = cam.transform.forward; f.y = 0f;
        if (to.sqrMagnitude > 0.01f && f.sqrMagnitude > 0.01f)
            arrow.localRotation = Quaternion.Euler(0f, 0f, -Vector3.SignedAngle(f, to, Vector3.up));

        toastText.gameObject.SetActive(Time.time < toastUntil);
    }
}

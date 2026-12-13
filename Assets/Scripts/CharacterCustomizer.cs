using UnityEngine;

/// Works with ANY modular character (Mixamo, Synty, Asset Store packs, your own model).
/// Assign renderers/materials and hair objects; wire UI buttons to SetSkin(int), SetTop(int), etc.
/// Level locks mirror the prototype: higher levels unlock more hair styles and car colors.
public class CharacterCustomizer : MonoBehaviour
{
    [Header("Character parts")]
    public Renderer skinRenderer; public int skinMaterialIndex;
    public Renderer topRenderer; public int topMaterialIndex;
    public Renderer pantsRenderer; public int pantsMaterialIndex;
    public GameObject[] hairStyles;                 // one child object per hair style / helmet / cap

    [Header("Palettes")]
    public Color[] skinColors = { new Color(.95f, .79f, .65f), new Color(.85f, .64f, .45f), new Color(.66f, .44f, .29f), new Color(.42f, .27f, .16f) };
    public Color[] topColors = { new Color(.91f, .34f, .25f), new Color(.18f, .44f, .93f), new Color(.16f, .16f, .18f), Color.white, new Color(.17f, .71f, .45f), new Color(1f, .7f, .28f), new Color(.95f, .77f, 0f) };
    public Color[] pantsColors = { new Color(.14f, .16f, .27f), new Color(.33f, .35f, .4f), new Color(.54f, .42f, .25f), Color.black, new Color(.6f, .49f, 0f) };
    public Color[] hairColors = { new Color(.1f, .08f, .06f), new Color(.35f, .23f, .12f), new Color(.88f, .7f, .29f), new Color(.85f, .21f, .24f), new Color(.43f, .3f, 1f), new Color(.93f, .93f, .93f) };
    public int[] hairUnlockLevel = { 1, 1, 2, 3, 4, 1 };

    [Header("Car")]
    public Renderer carBody; public int carMaterialIndex;
    public Color[] carColors = { new Color(.91f, .34f, .25f), new Color(.18f, .44f, .93f), new Color(1f, .7f, .28f), new Color(.1f, .1f, .12f), new Color(.96f, .94f, .9f), new Color(.37f, .95f, .76f) };
    public int[] carUnlockLevel = { 1, 1, 1, 2, 3, 5 };

    void Start() { ApplyAll(); }

    bool Unlocked(int[] locks, int i)
    {
        return locks == null || i >= locks.Length || GameManager.I.Data.level >= locks[i];
    }

    public bool IsHairUnlocked(int i) { return Unlocked(hairUnlockLevel, i); }
    public bool IsCarUnlocked(int i) { return Unlocked(carUnlockLevel, i); }

    public void SetSkin(int i) { GameManager.I.Data.skin = i; Commit(); }
    public void SetTop(int i) { GameManager.I.Data.top = i; Commit(); }
    public void SetPants(int i) { GameManager.I.Data.pants = i; Commit(); }
    public void SetHairColor(int i) { GameManager.I.Data.hairColor = i; Commit(); }
    public void SetHair(int i) { if (IsHairUnlocked(i)) { GameManager.I.Data.hair = i; Commit(); } }
    public void SetCar(int i) { if (IsCarUnlocked(i)) { GameManager.I.Data.car = i; Commit(); } }

    void Commit() { GameManager.I.Changed(); ApplyAll(); }

    public void ApplyAll()
    {
        var d = GameManager.I.Data;
        Tint(skinRenderer, skinMaterialIndex, Pick(skinColors, d.skin));
        Tint(topRenderer, topMaterialIndex, Pick(topColors, d.top));
        Tint(pantsRenderer, pantsMaterialIndex, Pick(pantsColors, d.pants));
        Tint(carBody, carMaterialIndex, Pick(carColors, d.car));
        for (int i = 0; i < hairStyles.Length; i++)
        {
            bool on = i == d.hair;
            hairStyles[i].SetActive(on);
            if (on) foreach (var r in hairStyles[i].GetComponentsInChildren<Renderer>()) r.material.color = Pick(hairColors, d.hairColor);
        }
    }

    static Color Pick(Color[] arr, int i) { return arr[Mathf.Clamp(i, 0, arr.Length - 1)]; }

    static void Tint(Renderer r, int index, Color c)
    {
        if (r == null) return;
        var mats = r.materials;
        if (index >= 0 && index < mats.Length) { mats[index].color = c; r.materials = mats; }
    }
}

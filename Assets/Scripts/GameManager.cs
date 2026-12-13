using System;
using UnityEngine;

/// XP, levels, cash and saved customization. Add to an empty "GameManager" object in your scene.
public class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    [Serializable]
    public class SaveData
    {
        public int level = 1, xp = 0, cash = 0;
        public int skin, top, pants, hair, hairColor, car;
    }

    public SaveData Data = new SaveData();
    public event Action OnChanged;
    public event Action<int> OnLevelUp;
    const string Key = "dd_save_v1";

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 60;
        if (PlayerPrefs.HasKey(Key)) JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString(Key), Data);
    }

    public int XpNeeded(int level) { return 80 + level * 40; }

    public void AddXp(int amount)
    {
        Data.xp += amount;
        bool up = false;
        while (Data.xp >= XpNeeded(Data.level))
        {
            Data.xp -= XpNeeded(Data.level);
            Data.level++;
            Data.cash += 100;
            up = true;
        }
        if (up) OnLevelUp?.Invoke(Data.level);
        Changed();
    }

    public void AddCash(int amount) { Data.cash = Mathf.Max(0, Data.cash + amount); Changed(); }

    public void Changed() { Save(); OnChanged?.Invoke(); }

    public void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }
}

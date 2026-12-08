
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("Base Stats")]
    public int ATK = 20;
    public int maxHP = 3000;
    public int DEF = 0;
    public float critRate = 0;

    [Header("Total Stats")]
    public int totalATK;
    public int totalHP;
    public int totalDEF;
    public float totalCritRate;

    [Header("Currency")]
    public float gold = 4000;
    public float diamond = 1100;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (PlayerPrefs.GetInt("TestBuildDataV1", 0) == 0)
        {
            PlayerPrefs.SetFloat("gold", 4000);
            PlayerPrefs.SetFloat("diamond", 1100);

            PlayerPrefs.SetInt("TestBuildDataV1", 1);
            PlayerPrefs.Save();
        }

        LoadData();
        UpdateTotalStats();
    }

    private void Start()
    {
        UpdateTotalStats();
    }

    public void UpdateTotalStats()
    {
        float bonusATK = 0;
        float bonusHP = 0;
        float bonusDEF = 0;
        float bonusCritRate = 0;

        if (EquipmentManager.Instance != null && InventoryManager.Instance != null)
        {
            EquipmentData[] items =
            {
                EquipmentManager.Instance.armor,
                EquipmentManager.Instance.helmet,
                EquipmentManager.Instance.legArmor,
                EquipmentManager.Instance.shield,
                EquipmentManager.Instance.sword,
                EquipmentManager.Instance.ring
            };

            foreach (EquipmentData item in items)
            {
                if (item == null) continue;
                string instanceID = EquipmentManager.Instance.GetEquippedInstanceID(item);

                if (string.IsNullOrEmpty(instanceID)) continue;

                EquipmentInstanceData instance = InventoryManager.Instance.GetInstance(instanceID);

                if (instance == null || instance.durability <= 0) continue;

                bonusATK += item.bonusATK;
                bonusHP += item.bonusHP;
                bonusDEF += item.bonusDEF;
                bonusCritRate += item.bonusCritRate;
            }
        }

        totalATK = ATK + Mathf.RoundToInt(bonusATK);
        totalHP = maxHP + Mathf.RoundToInt(bonusHP);
        totalDEF = DEF + Mathf.RoundToInt(bonusDEF);
        totalCritRate = critRate + bonusCritRate;
    }

    public void addGold(float amount)
    {
        gold += amount;
        SaveData();
    }

    public void addDiamond(float amount)
    {
        diamond += amount;
        SaveData();
    }

    public void UpgradeATK()
    {
        if (gold < 2000) return;

        gold -= 2000;
        ATK += 10;

        UpdateTotalStats();
        SaveData();
    }

    public void UpgradeHP()
    {
        if (gold < 2000) return;

        gold -= 2000;
        maxHP += 200;

        UpdateTotalStats();
        SaveData();
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("ATK", ATK);
        PlayerPrefs.SetInt("maxHP", maxHP);
        PlayerPrefs.SetInt("DEF", DEF);
        PlayerPrefs.SetFloat("critRate", critRate);
        PlayerPrefs.SetFloat("gold", gold);
        PlayerPrefs.SetFloat("diamond", diamond);

        PlayerPrefs.Save();
    }

    public void LoadData()
    {
        ATK = PlayerPrefs.GetInt("ATK", 20);
        maxHP = PlayerPrefs.GetInt("maxHP", 3000);
        DEF = PlayerPrefs.GetInt("DEF", 0);
        critRate = PlayerPrefs.GetFloat("critRate", 0f);
        gold = PlayerPrefs.GetFloat("gold", 4000);
        diamond = PlayerPrefs.GetFloat("diamond", 1100);
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) SaveData();
    }
}

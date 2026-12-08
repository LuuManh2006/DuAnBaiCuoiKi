using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;

    [Header("Equipped Items")]
    public EquipmentData armor;
    public EquipmentData helmet;
    public EquipmentData legArmor;
    public EquipmentData shield;
    public EquipmentData sword;
    public EquipmentData ring;

    private string armorInstanceID;
    private string helmetInstanceID;
    private string legArmorInstanceID;
    private string shieldInstanceID;
    private string swordInstanceID;
    private string ringInstanceID;

    private const string MigrationKey = "EquipmentInventoryMigrationV1";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadEquipment();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        EnsureEquippedInstances();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void EnsureEquippedInstances()
    {
        if (InventoryManager.Instance == null) return;

        bool migrated = PlayerPrefs.GetInt(MigrationKey, 0) == 1;

        EnsureSlotInstance(EquipmentType.Armor, armor, ref armorInstanceID, migrated);
        EnsureSlotInstance(EquipmentType.Helmet, helmet, ref helmetInstanceID, migrated);
        EnsureSlotInstance(EquipmentType.LegArmor, legArmor, ref legArmorInstanceID, migrated);
        EnsureSlotInstance(EquipmentType.Shield, shield, ref shieldInstanceID, migrated);
        EnsureSlotInstance(EquipmentType.Sword, sword, ref swordInstanceID, migrated);
        EnsureSlotInstance(EquipmentType.Ring, ring, ref ringInstanceID, migrated);

        PlayerPrefs.SetInt(MigrationKey, 1);
        PlayerPrefs.Save();

        SaveEquipment();
    }

    private void EnsureSlotInstance(EquipmentType type, EquipmentData item, ref string instanceID, bool migrated)
    {
        if (item == null)
        {
            instanceID = "";
            return;
        }

        if (!string.IsNullOrEmpty(instanceID))
        {
            EquipmentInstanceData existing = InventoryManager.Instance.GetInstance(instanceID);

            if (existing != null) return;
        }

        if (!migrated)
        {
            InventoryManager.Instance.RemoveEquipment(item);
        }

        EquipmentInstanceData created = InventoryManager.Instance.CreateEquippedInstance(item);

        instanceID = created != null ? created.instanceID : "";
    }

    public void Equip(EquipmentData item)
    {
        if (item == null || InventoryManager.Instance == null)  return;

        EquipmentInstanceData instance = InventoryManager.Instance.GetMostDamagedInventoryInstance(item);

        if (instance == null) return;

        Equip(item, instance.instanceID);
    }

    public void Equip(EquipmentData item, string instanceID)
    {
        if (item == null || string.IsNullOrEmpty(instanceID)) return;

        if (InventoryManager.Instance == null) return;

        if (!InventoryManager.Instance.IsInInventory(instanceID)) return;

        EquipmentInstanceData newInstance = InventoryManager.Instance.GetInstance(instanceID);

        if (newInstance == null) return;

        EquipmentData oldItem = GetEquipped(item.equipmentType);
        string oldInstanceID = GetEquippedInstanceID(item.equipmentType);

        if (oldInstanceID == instanceID) return;

        InventoryManager.Instance.TakeFromInventory(instanceID);

        if (oldItem != null && !string.IsNullOrEmpty(oldInstanceID))
        {
            InventoryManager.Instance.ReturnToInventory(oldInstanceID);
        }

        SetEquipped(item.equipmentType, item);
        SetEquippedInstanceID(item.equipmentType, instanceID);

        SaveEquipment();
        UpdatePlayerStats();
    }

    public void Unequip(EquipmentType type)
    {
        if (InventoryManager.Instance == null) return;

        EquipmentData oldItem = GetEquipped(type);
        string oldInstanceID = GetEquippedInstanceID(type);

        if (oldItem == null || string.IsNullOrEmpty(oldInstanceID)) return;

        InventoryManager.Instance.ReturnToInventory(oldInstanceID);

        SetEquipped(type, null);
        SetEquippedInstanceID(type, "");

        SaveEquipment();
        UpdatePlayerStats();
    }

    public EquipmentData GetEquipped(EquipmentType type)
    {
        switch (type)
        {
            case EquipmentType.Armor: return armor;
            case EquipmentType.Helmet: return helmet;
            case EquipmentType.LegArmor: return legArmor;
            case EquipmentType.Shield: return shield;
            case EquipmentType.Sword: return sword;
            case EquipmentType.Ring: return ring;
            default: return null;
        }
    }

    public string GetEquippedInstanceID(EquipmentType type)
    {
        switch (type)
        {
            case EquipmentType.Armor: return armorInstanceID;
            case EquipmentType.Helmet: return helmetInstanceID;
            case EquipmentType.LegArmor: return legArmorInstanceID;
            case EquipmentType.Shield: return shieldInstanceID;
            case EquipmentType.Sword: return swordInstanceID;
            case EquipmentType.Ring: return ringInstanceID;
            default: return "";
        }
    }

    public string GetEquippedInstanceID(EquipmentData item)
    {
        if (item == null) return "";

        return GetEquippedInstanceID(item.equipmentType);
    }

    private void SetEquipped(EquipmentType type, EquipmentData item)
    {
        switch (type)
        {
            case EquipmentType.Armor: armor = item; break;
            case EquipmentType.Helmet: helmet = item; break;
            case EquipmentType.LegArmor: legArmor = item; break;
            case EquipmentType.Shield: shield = item; break;
            case EquipmentType.Sword: sword = item; break;
            case EquipmentType.Ring: ring = item; break;
        }
    }

    private void SetEquippedInstanceID(EquipmentType type, string id)
    {
        switch (type)
        {
            case EquipmentType.Armor: armorInstanceID = id; break;
            case EquipmentType.Helmet: helmetInstanceID = id; break;
            case EquipmentType.LegArmor: legArmorInstanceID = id; break;
            case EquipmentType.Shield: shieldInstanceID = id; break;
            case EquipmentType.Sword: swordInstanceID = id; break;
            case EquipmentType.Ring: ringInstanceID = id; break;
        }
    }

    private void SaveEquipment()
    {
        SaveSlot("Armor", armor, armorInstanceID);
        SaveSlot("Helmet", helmet, helmetInstanceID);
        SaveSlot("LegArmor", legArmor, legArmorInstanceID);
        SaveSlot("Shield", shield, shieldInstanceID);
        SaveSlot("Sword", sword, swordInstanceID);
        SaveSlot("Ring", ring, ringInstanceID);

        PlayerPrefs.Save();
    }

    private void SaveSlot(string key, EquipmentData item, string instanceID)
    {
        PlayerPrefs.SetString("Equipped_" + key, item != null ? item.equipmentID : "");

        PlayerPrefs.SetString("EquippedInstance_" + key, item != null ? instanceID : "");
    }

    private void LoadEquipment()
    {
        armor = LoadSlot("Armor");
        helmet = LoadSlot("Helmet");
        legArmor = LoadSlot("LegArmor");
        shield = LoadSlot("Shield");
        sword = LoadSlot("Sword");
        ring = LoadSlot("Ring");

        armorInstanceID = PlayerPrefs.GetString("EquippedInstance_Armor", "");
        helmetInstanceID = PlayerPrefs.GetString("EquippedInstance_Helmet", "");
        legArmorInstanceID = PlayerPrefs.GetString("EquippedInstance_LegArmor", "");
        shieldInstanceID = PlayerPrefs.GetString("EquippedInstance_Shield", "");
        swordInstanceID = PlayerPrefs.GetString("EquippedInstance_Sword", "");
        ringInstanceID = PlayerPrefs.GetString("EquippedInstance_Ring", "");
    }

    private EquipmentData LoadSlot(string key)
    {
        string id = PlayerPrefs.GetString("Equipped_" + key, "");

        if (string.IsNullOrEmpty(id)) return null;

        EquipmentData[] allItems = Resources.LoadAll<EquipmentData>("Equipments");

        foreach (EquipmentData item in allItems)
        {
            if (item.equipmentID == id) return item;
        }
        return null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsLevelScene(scene.name)) return;

        StartCoroutine(ApplyLevelDurabilityLoss());
    }

    private bool IsLevelScene(string sceneName)
    {
        if (!sceneName.StartsWith("Lv ")) return false;

        string levelNumber = sceneName.Substring(3);

        return int.TryParse(levelNumber, out int level) && level >= 1 && level <= 20;
    }

    private IEnumerator ApplyLevelDurabilityLoss()
    {
        yield return null;

        EnsureEquippedInstances();

        if (InventoryManager.Instance == null) yield break;

        HashSet<string> damagedInstances = new HashSet<string>();

        DamageEquippedItem(armorInstanceID, damagedInstances);
        DamageEquippedItem(helmetInstanceID, damagedInstances);
        DamageEquippedItem(legArmorInstanceID, damagedInstances);
        DamageEquippedItem(shieldInstanceID, damagedInstances);
        DamageEquippedItem(swordInstanceID, damagedInstances);
        DamageEquippedItem(ringInstanceID, damagedInstances);

        UpdatePlayerStats();
    }

    private void DamageEquippedItem(string instanceID, HashSet<string> damagedInstances)
    {
        if (string.IsNullOrEmpty(instanceID)) return;

        if (damagedInstances.Contains(instanceID)) return;

        damagedInstances.Add(instanceID);

        InventoryManager.Instance.DamageDurability(instanceID, 1);
    }

    private void UpdatePlayerStats()
    {
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.UpdateTotalStats();
        }
    }
}


using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<EquipmentData> inventory = new List<EquipmentData>();

    private List<EquipmentInstanceData> allInstances = new List<EquipmentInstanceData>();

    private List<string> inventoryInstanceIDs = new List<string>();

    private Dictionary<string, int> quantities = new Dictionary<string, int>();

    private Dictionary<string, EquipmentData> equipmentLookup = new Dictionary<string, EquipmentData>();

    private const string inventoryKey = "Inventory";
    private const string durabilityKey = "EquipmentDurabilityData";

    [Serializable]
    private class InventorySaveData
    {
        public List<EquipmentInstanceData> instances;
        public List<string> inventoryIDs;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadEquipmentDatabase();
        LoadInventory();
    }

    private void LoadEquipmentDatabase()
    {
        equipmentLookup.Clear();

        EquipmentData[] equipments = Resources.LoadAll<EquipmentData>("Equipments");

        foreach (EquipmentData equipment in equipments)
        {
            if (equipment != null && !string.IsNullOrEmpty(equipment.equipmentID))
            {
                equipmentLookup[equipment.equipmentID] = equipment;
            }
        }
    }

    public EquipmentData GetEquipmentData(string equipmentID)
    {
        if (equipmentLookup.TryGetValue(equipmentID, out EquipmentData equipment))
        {
            return equipment;
        }
        return null;
    }

    private EquipmentInstanceData CreateInstance(EquipmentData equipment)
    {
        if (equipment == null) return null;

        EquipmentInstanceData instance = new EquipmentInstanceData();

        instance.instanceID = Guid.NewGuid().ToString("N");
        instance.equipmentID = equipment.equipmentID;
        instance.durability = equipment.GetMaxDurability();

        allInstances.Add(instance);

        return instance;
    }

    public void AddEquipment(EquipmentData equipment)
    {
        if (equipment == null) return;

        EquipmentInstanceData instance = CreateInstance(equipment);

        if (instance == null) return;

        inventoryInstanceIDs.Add(instance.instanceID);

        SyncInventoryView();
        SaveInventory();
    }

    public EquipmentInstanceData CreateEquippedInstance(EquipmentData equipment)
    {
        if (equipment == null) return null;

        EquipmentInstanceData instance = CreateInstance(equipment);

        SaveInventory();

        return instance;
    }

    public EquipmentInstanceData GetInstance(string instanceID)
    {
        if (string.IsNullOrEmpty(instanceID)) return null;

        return allInstances.Find(item => item.instanceID == instanceID);
    }

    public EquipmentInstanceData GetMostDamagedInventoryInstance(EquipmentData equipment)
    {
        if (equipment == null) return null;

        EquipmentInstanceData result = null;

        foreach (string id in inventoryInstanceIDs)
        {
            EquipmentInstanceData instance = GetInstance(id);

            if (instance == null || instance.equipmentID != equipment.equipmentID) continue;

            if (result == null || instance.durability < result.durability)
            {
                result = instance;
            }
        }

        return result;
    }

    public bool IsInInventory(string instanceID)
    {
        return inventoryInstanceIDs.Contains(instanceID);
    }

    public bool TakeFromInventory(string instanceID)
    {
        EquipmentInstanceData instance = GetInstance(instanceID);

        if (instance == null) return false;

        if (!inventoryInstanceIDs.Remove(instanceID))  return false;

        SyncInventoryView();
        SaveInventory();

        return true;
    }

    public void ReturnToInventory(string instanceID)
    {
        EquipmentInstanceData instance = GetInstance(instanceID);

        if (instance == null) return;

        if (inventoryInstanceIDs.Contains(instanceID)) return;

        inventoryInstanceIDs.Add(instanceID);

        SyncInventoryView();
        SaveInventory();
    }

    public bool DeleteInventoryInstance(string instanceID)
    {
        if (!inventoryInstanceIDs.Remove(instanceID)) return false;

        allInstances.RemoveAll(item => item.instanceID == instanceID);

        SyncInventoryView();
        SaveInventory();

        return true;
    }

    public bool RemoveEquipment(EquipmentData equipment)
    {
        EquipmentInstanceData instance = GetMostDamagedInventoryInstance(equipment);

        if (instance == null) return false;

        return DeleteInventoryInstance(instance.instanceID);
    }

    public bool SetDurability(string instanceID, int newDurability)
    {
        EquipmentInstanceData instance = GetInstance(instanceID);

        if (instance == null) return false;

        EquipmentData equipment = GetEquipmentData(instance.equipmentID);

        if (equipment == null) return false;

        instance.durability = Mathf.Clamp(newDurability, 0, equipment.GetMaxDurability());

        SaveInventory();

        return true;
    }

    public bool DamageDurability(string instanceID, int damage = 1)
    {
        EquipmentInstanceData instance = GetInstance(instanceID);

        if (instance == null) return false;

        return SetDurability(instanceID, instance.durability - damage);
    }

    public int GetQuantity(EquipmentData equipment)
    {
        if (equipment == null) return 0;

        if (quantities.TryGetValue(equipment.equipmentID, out int amount))
        {
            return amount;
        }
        return 0;
    }

    public bool HasEquipment(EquipmentData equipment)
    {
        return equipment != null && GetQuantity(equipment) > 0;
    }

    private void SyncInventoryView()
    {
        inventory.Clear();
        quantities.Clear();

        foreach (string id in inventoryInstanceIDs)
        {
            EquipmentInstanceData instance = GetInstance(id);

            if (instance == null) continue;

            EquipmentData equipment = GetEquipmentData(instance.equipmentID);

            if (equipment == null) continue;

            if (quantities.ContainsKey(equipment.equipmentID))
            {
                quantities[equipment.equipmentID]++;
            }
            else
            {
                quantities[equipment.equipmentID] = 1;
                inventory.Add(equipment);
            }
        }
    }

    public void SaveInventory()
    {
        InventorySaveData saveData =  new InventorySaveData();

        saveData.instances = allInstances;
        saveData.inventoryIDs = inventoryInstanceIDs;

        string json = JsonUtility.ToJson(saveData);

        PlayerPrefs.SetString(durabilityKey, json);

        List<string> ids = new List<string>();

        foreach (EquipmentData item in inventory)
        {
            if (item == null) continue;

            int amount = GetQuantity(item);

            ids.Add(item.equipmentID + ":" + amount);
        }

        PlayerPrefs.SetString(inventoryKey, string.Join(",", ids));

        PlayerPrefs.Save();
    }

    public void LoadInventory()
    {
        allInstances.Clear();
        inventoryInstanceIDs.Clear();

        if (PlayerPrefs.HasKey(durabilityKey))
        {
            string json = PlayerPrefs.GetString(durabilityKey, "");

            InventorySaveData saveData = JsonUtility.FromJson<InventorySaveData>(json);

            if (saveData != null)
            {
                if (saveData.instances != null)
                {
                    allInstances = saveData.instances;
                }

                if (saveData.inventoryIDs != null)
                {
                    inventoryInstanceIDs = saveData.inventoryIDs;
                }
            }
            SyncInventoryView();
            return;
        }
        LoadLegacyInventory();

        SyncInventoryView();
        SaveInventory();
    }

    private void LoadLegacyInventory()
    {
        string data = PlayerPrefs.GetString(inventoryKey, "");

        if (string.IsNullOrEmpty(data)) return;

        string[] entries = data.Split(',');

        foreach (string entry in entries)
        {
            if (string.IsNullOrEmpty(entry)) continue;

            string id = entry;
            int amount = 1;

            int separator = entry.LastIndexOf(':');

            if (separator > 0)
            {
                id = entry.Substring(0, separator);

                if (!int.TryParse(entry.Substring(separator + 1), out amount) || amount < 1)
                {
                    amount = 1;
                }
            }

            EquipmentData equipment = GetEquipmentData(id);

            if (equipment == null)  continue;

            for (int i = 0; i < amount; i++)
            {
                EquipmentInstanceData instance = CreateInstance(equipment);

                if (instance != null)
                {
                    inventoryInstanceIDs.Add(instance.instanceID);
                }
            }
        }
    }
}

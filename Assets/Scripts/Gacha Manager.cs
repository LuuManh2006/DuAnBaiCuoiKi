using UnityEngine;
using System.Collections.Generic;
public class GachaManager : MonoBehaviour
{
    public List<EquipmentData> equipments = new List<EquipmentData>();
    public EquipmentData Roll()
    {
        float random = Random.Range(0f, 100f);
        EquipmentRarity rarity;

        if (random < 90)
        {
            rarity = EquipmentRarity.Common;
        }
        else if (random < 95)
        {
            rarity = EquipmentRarity.Rare;
        }
        else if (random < 99)
        {
            rarity = EquipmentRarity.Epic;
        }
        else if (random < 99.8f)
        {
            rarity = EquipmentRarity.Legendary;
        }
        else
        {
            rarity = EquipmentRarity.Mythic;
        }
        List<EquipmentData> results = new List<EquipmentData>();
        foreach(EquipmentData equipment in equipments)
        {
            if(equipment.rarity == rarity)
            {
                results.Add(equipment);
            }
        }
        if (results.Count == 0)
        {
            return null;
        }
        return results[Random.Range(0, results.Count)];
    }

    public EquipmentData RollOne(out bool isNew)
    {
        isNew = false;
        if (PlayerStats.Instance.diamond < 100) return null;
        EquipmentData reward = Roll();
        if (reward == null) return null;
        isNew = !InventoryManager.Instance.HasEquipment(reward);
        PlayerStats.Instance.diamond -= 100;
        InventoryManager.Instance.AddEquipment(reward);
        PlayerStats.Instance.SaveData();
        return reward;
    }
    public List<EquipmentData> RollTen(out List<bool> newFlags)
    {
        newFlags = new List<bool>();
        if (PlayerStats.Instance.diamond < 1000) return null;
        List<EquipmentData> rewards = new List<EquipmentData>();
        for (int i = 0; i < 10; i++)
        {
            EquipmentData reward = Roll();
            if (reward == null) return null;
            bool isNew = !InventoryManager.Instance.HasEquipment(reward);
            rewards.Add(reward);
            newFlags.Add(isNew);
            InventoryManager.Instance.AddEquipment(reward);
        }
        PlayerStats.Instance.diamond -= 1000;
        PlayerStats.Instance.SaveData();
        return rewards;
    }
    
}

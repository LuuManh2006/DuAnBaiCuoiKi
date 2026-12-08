
using UnityEngine;

public enum EquipmentType
{
    Armor,
    Helmet,
    LegArmor,
    Shield,
    Sword,
    Ring
}

[CreateAssetMenu(fileName = "New Equipment", menuName = "Gacha/Equipment")]
public class EquipmentData : ScriptableObject
{
    public string equipmentID;
    public string equipmentName;
    public Sprite icon;
    public EquipmentType equipmentType;
    public EquipmentRarity rarity;

    [TextArea]
    public string description;

    public float bonusATK;
    public float bonusHP;
    public float bonusDEF;
    public float bonusCritRate;

    public int GetMaxDurability()
    {
        switch (rarity)
        {
            case EquipmentRarity.Common: return 3;
            case EquipmentRarity.Rare: return 5;
            case EquipmentRarity.Epic: return 10;
            case EquipmentRarity.Legendary: return 20;
            case EquipmentRarity.Mythic: return 30;

            default: return 50;
        }
    }

    public int GetRepairPricePerPoint()
    {
        switch (rarity)
        {
            case EquipmentRarity.Common: return 100;
            case EquipmentRarity.Rare: return 150;
            case EquipmentRarity.Epic: return 200;
            case EquipmentRarity.Legendary: return 300;
            case EquipmentRarity.Mythic: return 500;

            default: return 2;
        }
    }

    public int GetRepairCost(int currentDurability)
    {
        int missingDurability = Mathf.Max(0, GetMaxDurability() - currentDurability);

        return missingDurability * GetRepairPricePerPoint();
    }
}

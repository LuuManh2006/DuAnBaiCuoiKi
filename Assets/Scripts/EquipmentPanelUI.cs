using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EquipmentPanelUI : MonoBehaviour
{
    [Header("Equipment Slots")]
    public Image armorImage;
    public Image helmetImage;
    public Image legArmorImage;
    public Image shieldImage;
    public Image swordImage;
    public Image ringImage;

    [Header("Item Detail")]
    public ItemDetailUI itemDetailUI;

    [Header("Total Bonus")]
    public TMP_Text totalBonusText;

    private void Start()
    {
        SetupSlot(armorImage, EquipmentType.Armor);
        SetupSlot(helmetImage, EquipmentType.Helmet);
        SetupSlot(legArmorImage, EquipmentType.LegArmor);
        SetupSlot(shieldImage, EquipmentType.Shield);
        SetupSlot(swordImage, EquipmentType.Sword);
        SetupSlot(ringImage, EquipmentType.Ring);
    }

    private void OnEnable()
    {
        RefreshEquipment();
    }

    private void SetupSlot(Image slot, EquipmentType type)
    {
        if (slot == null) return;

        Button button = slot.GetComponent<Button>();

        if (button == null) button = slot.gameObject.AddComponent<Button>();

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => ShowEquippedItem(type));
    }

    private void ShowEquippedItem(EquipmentType type)
    {
        if (EquipmentManager.Instance == null || itemDetailUI == null) return;

        EquipmentData equipment = null;

        switch (type)
        {
            case EquipmentType.Armor:
                equipment = EquipmentManager.Instance.armor;
                break;

            case EquipmentType.Helmet:
                equipment = EquipmentManager.Instance.helmet;
                break;

            case EquipmentType.LegArmor:
                equipment = EquipmentManager.Instance.legArmor;
                break;

            case EquipmentType.Shield:
                equipment = EquipmentManager.Instance.shield;
                break;

            case EquipmentType.Sword:
                equipment = EquipmentManager.Instance.sword;
                break;

            case EquipmentType.Ring:
                equipment = EquipmentManager.Instance.ring;
                break;
        }

        if (equipment != null) itemDetailUI.ShowEquippedItem(equipment);
    }

    public void RefreshEquipment()
    {
        if (EquipmentManager.Instance == null) return;

        SetSlot(armorImage, EquipmentManager.Instance.armor);
        SetSlot(helmetImage, EquipmentManager.Instance.helmet);
        SetSlot(legArmorImage, EquipmentManager.Instance.legArmor);
        SetSlot(shieldImage, EquipmentManager.Instance.shield);
        SetSlot(swordImage, EquipmentManager.Instance.sword);
        SetSlot(ringImage, EquipmentManager.Instance.ring);

        UpdateTotalBonus();
    }

    private void SetSlot(Image slot, EquipmentData equipment)
    {
        if (slot == null) return;

        slot.sprite = equipment != null ? equipment.icon : null;
        slot.preserveAspect = true;
    }

    private bool HasValidDurability(EquipmentData equipment)
    {
        if (equipment == null) return false;

        if (EquipmentManager.Instance == null || InventoryManager.Instance == null) return false;

        string instanceID = EquipmentManager.Instance.GetEquippedInstanceID( equipment.equipmentType);

        if (string.IsNullOrEmpty(instanceID)) return false;

        EquipmentInstanceData instance = InventoryManager.Instance.GetInstance(instanceID);

        return instance != null && instance.durability > 0;
    }

    private void UpdateTotalBonus()
    {
        if (EquipmentManager.Instance == null || totalBonusText == null) return;

        EquipmentData[] items =
        {
            EquipmentManager.Instance.armor,
            EquipmentManager.Instance.helmet,
            EquipmentManager.Instance.legArmor,
            EquipmentManager.Instance.shield,
            EquipmentManager.Instance.sword,
            EquipmentManager.Instance.ring
        };

        float atk = 0;
        float hp = 0;
        float def = 0;
        float critRate = 0;

        foreach (EquipmentData item in items)
        {
            if (item == null) continue;

            if (!HasValidDurability(item)) continue;

            atk += item.bonusATK;
            hp += item.bonusHP;
            def += item.bonusDEF;
            critRate += item.bonusCritRate;
        }

        totalBonusText.text =
            "ATK + " + atk + "\n" +
            "HP + " + hp + "\n" +
            "DEF + " + def + "\n" +
            "Crit Rate + " + critRate + "%";
    }
}
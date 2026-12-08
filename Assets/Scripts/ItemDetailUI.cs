
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDetailUI : MonoBehaviour
{
    [Header("Detail Panel")]
    public GameObject detailPanel;

    [Header("Item Information")]
    public Image itemIcon;
    public TMP_Text nameText;
    public TMP_Text rarityText;
    public TMP_Text descriptionText;

    [Header("Durability")]
    public TMP_Text repairPriceText;
    public Button repairButton;

    [Header("Buttons")]
    public Button equipButton;
    public Button unequipButton;
    public Button sellButton;

    [Header("Sell Price")]
    public TMP_Text sellPriceText;

    [Header("Equipment Panel")]
    public EquipmentPanelUI equipmentPanelUI;

    [Header("Inventory")]
    public InventoryUI inventoryUI;

    [Header("Sound")]
    public AudioClip equipSound;
    public AudioClip unequipSound;
    public AudioClip sellSound;
    public AudioClip repairSound;

    private AudioSource audioSource;

    private EquipmentData currentEquipment;
    private string currentInstanceID;
    private bool isEquipped;

    private void Start()
    {
        if (detailPanel != null) detailPanel.SetActive(false);

        if (equipButton != null)  equipButton.onClick.AddListener(EquipItem);

        if (unequipButton != null)  unequipButton.onClick.AddListener(UnequipItem);

        if (sellButton != null) sellButton.onClick.AddListener(SellItem);

        if (repairButton != null) repairButton.onClick.AddListener(RepairItem);
    }

    public void ShowItem(EquipmentData equipment)
    {
        if (equipment == null || InventoryManager.Instance == null) return;

        EquipmentInstanceData instance = InventoryManager.Instance.GetMostDamagedInventoryInstance(equipment);

        string instanceID = instance != null ? instance.instanceID : "";

        ShowItemInformation(equipment, instanceID, false);
    }

    public void ShowEquippedItem(EquipmentData equipment)
    {
        if (equipment == null || EquipmentManager.Instance == null) return;

        string instanceID = EquipmentManager.Instance.GetEquippedInstanceID( equipment.equipmentType);

        ShowItemInformation(equipment, instanceID, true);
    }

    private void ShowItemInformation(EquipmentData equipment, string instanceID, bool equipped)
    {
        currentEquipment = equipment;
        currentInstanceID = instanceID;
        isEquipped = equipped;

        ShowInformation(equipment);
        RefreshButtons();
        RefreshDurabilityUI();
    }

    private void ShowInformation(EquipmentData equipment)
    {
        if (equipment == null) return;

        if (detailPanel != null) detailPanel.SetActive(true);

        if (itemIcon != null)
        {
            itemIcon.sprite = equipment.icon;
            itemIcon.preserveAspect = true;
        }

        if (nameText != null) nameText.text = equipment.equipmentName;

        if (rarityText != null)
        {
            rarityText.text = equipment.rarity.ToString();

            switch (equipment.rarity)
            {
                case EquipmentRarity.Common:
                    rarityText.color = new Color32(184, 184, 184, 255);
                    break;

                case EquipmentRarity.Rare:
                    rarityText.color = new Color32(74, 158, 255, 255);
                    break;

                case EquipmentRarity.Epic:
                    rarityText.color = new Color32(181, 106, 255, 255);
                    break;

                case EquipmentRarity.Legendary:
                    rarityText.color = new Color32(255, 181, 46, 255);
                    break;

                case EquipmentRarity.Mythic:
                    rarityText.color = new Color32(255, 69, 69, 255);
                    break;
            }
        }

        string description = "";

        if (equipment.bonusATK > 0)
            description += "ATK + " + equipment.bonusATK + "\n";

        if (equipment.bonusHP > 0)
            description += "HP + " + equipment.bonusHP + "\n";

        if (equipment.bonusDEF > 0)
            description += "DEF + " + equipment.bonusDEF + "\n";

        if (equipment.bonusCritRate > 0)
            description += "Crit rate + " + equipment.bonusCritRate + "%\n";

        EquipmentInstanceData instance = null;

        if (InventoryManager.Instance != null)
        {
            instance = InventoryManager.Instance.GetInstance(currentInstanceID);
        }

        int maxDurability = equipment.GetMaxDurability();

        if (instance != null)
        {
            description += "Durability: " + instance.durability + "/" + maxDurability;
        }
        else
        {
            description += "Durability: --/" + maxDurability;
        }

        if (descriptionText != null) descriptionText.text = description;

        if (sellPriceText != null)
        {
            int price = GetSellPrice(equipment.rarity);
            sellPriceText.text = price.ToString();
        }
    }

    private void RefreshButtons()
    {
        if (equipButton != null) equipButton.gameObject.SetActive(!isEquipped);

        if (unequipButton != null) unequipButton.gameObject.SetActive(isEquipped);

        if (sellButton != null) sellButton.gameObject.SetActive(!isEquipped);

        if (sellPriceText != null) sellPriceText.gameObject.SetActive(!isEquipped);
    }

    private void RefreshDurabilityUI()
    {
        if (repairPriceText != null) repairPriceText.gameObject.SetActive(true);

        if (repairButton != null) repairButton.gameObject.SetActive(true);

        if (currentEquipment == null || InventoryManager.Instance == null)
        {
            if (repairPriceText != null) repairPriceText.text = "-- Gold";

            if (repairButton != null) repairButton.interactable = false;

            return;
        }

        EquipmentInstanceData instance = InventoryManager.Instance.GetInstance(currentInstanceID);

        if (instance == null)
        {
            if (repairPriceText != null) repairPriceText.text = "-- Gold";

            if (repairButton != null) repairButton.interactable = false;

            return;
        }

        int maxDurability = currentEquipment.GetMaxDurability();
        int currentDurability = instance.durability;

        int repairCost = currentEquipment.GetRepairCost(currentDurability);

        bool needsRepair = currentDurability < maxDurability;

        if (repairPriceText != null) repairPriceText.text = repairCost.ToString();

        if (repairButton != null)
        {
            repairButton.interactable = needsRepair && PlayerStats.Instance != null && PlayerStats.Instance.gold >= repairCost;
        }
    }


    private void HideRepairUI()
    {
        if (repairPriceText != null)
            repairPriceText.gameObject.SetActive(false);

        if (repairButton != null)
            repairButton.gameObject.SetActive(false);
    }

    private void EquipItem()
    {
        if (currentEquipment == null) return;
        if (string.IsNullOrEmpty(currentInstanceID)) return;
        if (EquipmentManager.Instance == null) return;

        EquipmentManager.Instance.Equip(currentEquipment, currentInstanceID);

        PlaySound(equipSound);

        if (equipmentPanelUI != null) equipmentPanelUI.RefreshEquipment();

        if (inventoryUI != null) inventoryUI.RefreshInventory();

        HideItem();
    }

    private void UnequipItem()
    {
        if (currentEquipment == null) return;
        if (EquipmentManager.Instance == null) return;

        EquipmentManager.Instance.Unequip(currentEquipment.equipmentType);

        PlaySound(unequipSound);

        if (equipmentPanelUI != null) equipmentPanelUI.RefreshEquipment();

        if (inventoryUI != null) inventoryUI.RefreshInventory();

        ShowItemInformation(currentEquipment, currentInstanceID, false);
    }

    private void RepairItem()
    {
        if (currentEquipment == null) return;
        if (string.IsNullOrEmpty(currentInstanceID)) return;
        if (InventoryManager.Instance == null) return;
        if (PlayerStats.Instance == null) return;

        EquipmentInstanceData instance = InventoryManager.Instance.GetInstance(currentInstanceID);

        if (instance == null) return;

        int maxDurability = currentEquipment.GetMaxDurability();

        int repairCost = currentEquipment.GetRepairCost(instance.durability);

        if (instance.durability >= maxDurability) return;

        if (PlayerStats.Instance.gold < repairCost)  return;

        bool repaired = InventoryManager.Instance.SetDurability(currentInstanceID, maxDurability);

        if (!repaired) return;

        PlayerStats.Instance.gold -= repairCost;
        PlayerStats.Instance.SaveData();

        PlaySound(repairSound);

        if (isEquipped && PlayerStats.Instance != null)
        {
            PlayerStats.Instance.UpdateTotalStats();
        }

        if (inventoryUI != null) inventoryUI.RefreshInventory();

        if (equipmentPanelUI != null) equipmentPanelUI.RefreshEquipment();

        ShowInformation(currentEquipment);
        RefreshButtons();
        RefreshDurabilityUI();
    }

    private void SellItem()
    {
        if (currentEquipment == null) return;
        if (string.IsNullOrEmpty(currentInstanceID)) return;
        if (InventoryManager.Instance == null) return;
        if (PlayerStats.Instance == null) return;

        if (!InventoryManager.Instance.IsInInventory(currentInstanceID)) return;

        int price = GetSellPrice(currentEquipment.rarity);

        if (!InventoryManager.Instance.DeleteInventoryInstance(currentInstanceID)) return;

        PlayerStats.Instance.gold += price;
        PlayerStats.Instance.SaveData();

        PlaySound(sellSound);

        if (inventoryUI != null) inventoryUI.RefreshInventory();

        EquipmentData soldEquipment = currentEquipment;

        EquipmentInstanceData nextInstance = InventoryManager.Instance.GetMostDamagedInventoryInstance(soldEquipment);

        if (nextInstance != null)
        {
            ShowItemInformation(soldEquipment, nextInstance.instanceID, false);
        }
        else
        {
            HideItem();
        }
    }

    private int GetSellPrice(EquipmentRarity rarity)
    {
        switch (rarity)
        {
            case EquipmentRarity.Common: return 50;
            case EquipmentRarity.Rare: return 100;
            case EquipmentRarity.Epic: return 250;
            case EquipmentRarity.Legendary: return 500;
            case EquipmentRarity.Mythic: return 1000;

            default: return 0;
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(clip, 1f);
        }
    }

    public void OnInventoryOpened()
    {
        HideItem();
    }

    public void HideItem()
    {
        currentEquipment = null;
        currentInstanceID = "";
        isEquipped = false;

        if (detailPanel != null) detailPanel.SetActive(false);
    }
}

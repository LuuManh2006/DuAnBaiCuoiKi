
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GachaRewardItemUI : MonoBehaviour
{
    [Header("Item")]
    public Image itemIcon;
    public GameObject newText;

    [Header("Rarity Effect")]
    public TMP_Text rarityText;

    public void SetItem(EquipmentData equipment, bool isNew)
    {
        if (equipment == null) return;

        itemIcon.sprite = equipment.icon;
        newText.SetActive(isNew);

        Color rarityColor = GetRarityColor(equipment.rarity);

        rarityText.text = equipment.rarity.ToString().ToUpper();
        rarityText.color = rarityColor;
    }

    Color GetRarityColor(EquipmentRarity rarity)
    {
        switch (rarity)
        {
            case EquipmentRarity.Common:
                return new Color(0.65f, 0.65f, 0.65f);

            case EquipmentRarity.Rare:
                return new Color(0.2f, 0.55f, 1f);

            case EquipmentRarity.Epic:
                return new Color(0.7f, 0.3f, 1f);

            case EquipmentRarity.Legendary:
                return new Color(1f, 0.75f, 0.15f);

            case EquipmentRarity.Mythic:
                return new Color(1f, 0.2f, 0.2f);

            default:
                return Color.white;
        }
    }
}

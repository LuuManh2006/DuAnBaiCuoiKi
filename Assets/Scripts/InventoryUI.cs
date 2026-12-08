using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class InventoryUI : MonoBehaviour
{
    [Header("Item Detail")]
    public ItemDetailUI detailUI;

    public Transform equipmentGrid;
    public GameObject equipmentSlotPrefab;

    private void OnEnable()
    {
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        if (InventoryManager.Instance == null) return;
        if (equipmentGrid == null || equipmentSlotPrefab == null) return;

        foreach (Transform child in equipmentGrid)
        {
            Destroy(child.gameObject);
        }

        List<EquipmentData> sortedInventory = InventoryManager.Instance.inventory.Where(e => e != null).OrderByDescending(e => e.rarity).ThenBy(e => e.equipmentType).ToList();

        foreach (EquipmentData equipment in sortedInventory)
        {
            if (equipment == null) continue;

            GameObject slot = Instantiate(equipmentSlotPrefab, equipmentGrid);

            EquipmentSlotUI slotUI = slot.GetComponent<EquipmentSlotUI>();

            if (slotUI != null)
            {
                slotUI.Setup(equipment, detailUI);
            }

            Transform iconTransform = slot.transform.Find("ItemIcon");

            if (iconTransform != null)
            {
                Image icon = iconTransform.GetComponent<Image>();

                if (icon != null)
                {
                    icon.sprite = equipment.icon;
                    icon.preserveAspect = true;
                }
            }

            int amount = InventoryManager.Instance.GetQuantity(equipment);

            TMP_Text[] texts = slot.GetComponentsInChildren<TMP_Text>(true);

            foreach (TMP_Text txt in texts)
            {
                if (txt.gameObject.name == "QuantityText")
                {
                    txt.text = "x" + amount;
                    txt.gameObject.SetActive(true);
                    break;
                }
            }
        }

        GridLayoutGroup gridLayout = equipmentGrid.GetComponent<GridLayoutGroup>();

        if (gridLayout != null)
        {
            int itemCount = equipmentGrid.childCount;
            int columns = gridLayout.constraintCount;

            if (columns > 0)
            {
                int rows = Mathf.CeilToInt((float)itemCount / columns);

                float height = gridLayout.padding.top + gridLayout.padding.bottom + rows * gridLayout.cellSize.y + Mathf.Max(0, rows - 1) * gridLayout.spacing.y;

                RectTransform rect = equipmentGrid.GetComponent<RectTransform>();

                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            }
        }

        Canvas.ForceUpdateCanvases();

        ScrollRect scrollRect = equipmentGrid.parent.GetComponent<ScrollRect>();

        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }
}
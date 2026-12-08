using UnityEngine;
using UnityEngine.UI;
public class EquipmentSlotUI : MonoBehaviour
{
    public Image itemIcon;

    private EquipmentData equipment;
    private ItemDetailUI detailUI;

    public void Setup(EquipmentData data, ItemDetailUI ui)
    {
        equipment = data;
        detailUI = ui;

        if (itemIcon != null && equipment != null)
        {
            itemIcon.sprite = equipment.icon;
            itemIcon.preserveAspect = true;
        }

        Button button = GetComponent<Button>();

        if (button == null)
        {
            button = gameObject.AddComponent<Button>();
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(SelectItem);
    }

    private void SelectItem()
    {
        if (equipment != null && detailUI != null)
        {
            detailUI.ShowItem(equipment);
        }
    }

}

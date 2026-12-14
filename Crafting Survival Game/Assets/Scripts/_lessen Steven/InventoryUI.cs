using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private InventoryManager inv;

    public Item_Slot[] itemSlots;

    public void CreateInventoryUI()
    {
        int index = 0;
        foreach (var item in inv.Inventory)
        {
            itemSlots[index].GetComponent<Image>().sprite = item.Key.sprite;
            itemSlots[index].GetComponentInChildren<TextMeshProUGUI>().text = item.Value.ToString();
            index++;
        }
    }

    private void Start()
    {
        CreateInventoryUI();
    }
}

using Unity.VisualScripting;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.InputSystem;
public class Pickup : MonoBehaviour
{
    [Header("Components")] 
    public GameObject cam;

    private ItemSoHolder holder;
    private ItemSO itemSo;

    [Header("Raycast")] 
    RaycastHit hit;
    public float pickupDistance;
    public LayerMask pickupLayer;

    [Header("Values")] 
    public int amount = 1;
    InventoryManager inventoryManager;
    private PoolSystem pool = PoolSystem.poolSystem;

    private void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera");
        inventoryManager = GetComponent<InventoryManager>();
    }

    public void PickupItem(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            //shoots raycast
            bool hasHit = Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, pickupDistance, pickupLayer);
            //raycast checks hit object for the Pickup tag
            if (hasHit)
            {
                holder = hit.transform.GetComponent<ItemSoHolder>();
                itemSo = holder.itemSo;
                
                inventoryManager.AddItem(itemSo, amount);
                pool.ReturnToPool(hit.transform.gameObject);
            }
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public List<ItemSlot> slots = new List<ItemSlot>();
    // Start is called before the first frame update
    void Start()
    {
        //ReCalculateInventory();
    }
    public void ReCalculateInventory(){
        fillSlots();
        inventory = WorldData.inventory;
        for(int i=0;i<inventory.numItems;i++){
            //Debug.Log("Slots: " + slots.Count + " inv items: " + inventory.numItems);
            slots[i].EmptySlot();
            addToInventory(inventory.items[i]);
        }
    }

    public void addToInventory(ItemData item){
        int emptyPosition = findNextEmptySlot();
        if(emptyPosition!=-1 && slots[emptyPosition].itemObject==null){
            //Create new Item
            Debug.Log("Creating: " + item.itemName);
            GameObject itemObject = Instantiate(item.UIPrefab);
            itemObject.GetComponent<Item>().item = item;
            itemObject.GetComponent<Item>().Reload();
            itemObject.transform.SetParent(slots[emptyPosition].transform);
            itemObject.GetComponent<RectTransform>().localPosition = Vector3.zero;
            slots[emptyPosition].itemObject = itemObject;
            slots[emptyPosition].AddItemToSlot(item);
        }
        else{
            Debug.Log("Inventory Full");
        }
    }

    void fillSlots(){
        slots = new List<ItemSlot>();
        for(int i=0;i<transform.GetChild(2).transform.childCount;i++){
            if(transform.GetChild(2).transform.GetChild(i).GetComponent<ItemSlot>()!=null){
                slots.Add(transform.GetChild(2).transform.GetChild(i).GetComponent<ItemSlot>());
            }
        }
    }
    public int findNextEmptySlot(){
        int location = 0;
        foreach(ItemSlot slot in slots){
            if(slot.item==null){
                return location;
            }
            location++;
        }
        return -1;
    }
}

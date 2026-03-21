using System.Collections.Generic;
using UnityEngine;

public class Container
{
    List<ItemData> items;

    public Container(){
        items = new List<ItemData>();
    }
    public void addItem(ItemData item){
        items.Add(item);
        WorldData.inventory.removeItem(item);
    }
    public ItemData getItem(int location){
        try{
            return items[location];
        }
        catch{
            return null;
        }
    }
    public void RemoveItem(ItemData item){
        for (int i = items.Count - 1; i >= 0; i--){
        if (items[i].itemName == item.itemName){
            items.RemoveAt(i);
            //WorldData.inventory.addItem(item);
            Debug.Log("Item Removed: " + item.itemName);
            return;
        }
    }
    }
}

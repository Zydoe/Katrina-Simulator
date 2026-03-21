using System.Collections.Generic;
using System.Diagnostics;

public class Inventory
{
    public List<ItemData> items = new List<ItemData>();
    public int numItems=0;
    public void addItem(ItemData item){
        items.Add(item);
        numItems++;
        CanvasManager.DebugToConsole("Adding item: "+item.itemName);
    }
    public void removeItem(ItemData item){
        int indexToRemove = items.FindIndex(i => i.itemName == item.itemName);
        if(indexToRemove != -1){
            items.RemoveAt(indexToRemove);
            numItems--;
            CanvasManager.DebugToConsole("Removing item: "+item.itemName);
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.UI;
public class ItemData
{
    public Sprite image;
    public string itemName;
    public string itemDescription;
    public GameObject UIPrefab;

    public Transform startParent; //This is used for drag/droping items and resetting the space it started on
    public enum Status{
        Clean,
        Dirty,
        Normal 
    }
    public Status status;

    public ItemData(Sprite image, string itemName, string itemDescription, GameObject UIPrefab){
        this.image = image;
        this.itemName = itemName;
        this.itemDescription = itemDescription;
        this.UIPrefab = UIPrefab;
    }
    public ItemData(Item item){
        this.image = item.image;
        this.itemName = item.itemName;
        this.itemDescription = item.itemDescription;
        this.UIPrefab = item.UIPrefab;
    }


    public void Copy(ItemData item){
        image = item.image;
        itemName = item.itemName;
        itemDescription = item.itemName;
        status = item.status;
    }

    public ItemData Clone(){
        ItemData newItem = new ItemData(image,itemName,itemDescription,UIPrefab);
        newItem.status = this.status;
        return newItem;
    }
}

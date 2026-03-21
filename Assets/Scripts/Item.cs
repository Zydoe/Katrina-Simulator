using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Item : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject UIPrefab;
    public ItemData item;
    public Sprite image;
    public string itemName;
    public string itemDescription;
    public enum Status{
        Clean,
        Dirty,
        Normal 
    }
    public Status status;

    void Start()
    {
        image = gameObject.GetComponent<Image>().sprite;
        item = new ItemData(image,itemName,itemDescription,UIPrefab);
        SetDataState();
        //EventManager.Instance.interact += pickUpItem;
    }

    public void pickUpItem(){
        if(CanvasManager.Instance.inventory.GetComponent<InventoryUI>().findNextEmptySlot()!=-1){
            //Debug.Log("Item: Pick up Item " + itemName);
            EventManager.Instance.interact -= pickUpItem;
            WorldData.inventory.addItem(item);
            CanvasManager.Instance.inventory.GetComponent<InventoryUI>().addToInventory(item);
            gameObject.SetActive(false);
            if(gameObject.CompareTag("Clothes")){
                ClothesManager.Instance.UpdateClothesWorldData();
            }
        }
        else{
            Debug.Log("Cannot pick up item. Inventory full");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        EventManager.Instance.interact -= pickUpItem;
        EventManager.Instance.interact += pickUpItem;
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        EventManager.Instance.interact -= pickUpItem;
    }

    public void Copy(Item item){
        this.item = item.item;
        Reload();
    }
    public void Reload(){
        image = item.image;
        itemName = item.itemName;
        itemDescription = item.itemDescription;
        UIPrefab = item.UIPrefab;
        SetItemStaus();
        GetComponent<Image>().sprite = image;
    }
    void SetDataState(){
        switch (status){
            case Status.Clean:
                item.status = ItemData.Status.Clean;
                break;
            case Status.Dirty:
                item.status = ItemData.Status.Dirty;
                break;
            case Status.Normal:
                item.status = ItemData.Status.Normal;
                break;
        }
    }
    void SetItemStaus(){
        switch (item.status){
            case ItemData.Status.Clean:
                status = Status.Clean;
                break;
            case ItemData.Status.Dirty:
                status = Status.Dirty;
                break;
            case ItemData.Status.Normal:
                status = Status.Normal;
                break;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        CanvasManager.Instance.itemInfoUI.SetActive(true);
        CanvasManager.Instance.itemInfoUI.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = item.itemName;
        CanvasManager.Instance.itemInfoUI.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = item.itemDescription;
        CanvasManager.Instance.itemInfoUI.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = item.status.ToString();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CanvasManager.Instance.itemInfoUI.SetActive(false);
        CanvasManager.Instance.itemInfoUI.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
        CanvasManager.Instance.itemInfoUI.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "";
        CanvasManager.Instance.itemInfoUI.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = "";
    }
}

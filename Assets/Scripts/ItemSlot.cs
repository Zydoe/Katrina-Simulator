using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Net;
using Unity.VisualScripting;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    public GameObject itemObject;
    public ItemData item;
    public Sprite image;
    int frameCount = 0;
    int frameDelay = 5;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSlot();
    }
    void UpdateSlot(){
        //Frame Delay
        
        if(frameCount==frameDelay && item == null){
            frameCount = 0;
        }
        else if(frameCount==frameDelay && transform.childCount>=1){
            frameCount = 0;
            image = item.image;
            
            //GetComponentInChildren<Image>().sprite = image;
            // if(transform.CompareTag("Laundry Slot")){
            //     GetComponent<Image>().sprite = image;
            // }
            // if(transform.CompareTag("DresserSlot")){
            //     GetComponent<Image>().sprite = image;
            // }
            if(transform.CompareTag("Peppa's Bowl")){
                transform.GetChild(0).GetComponent<Image>().sprite = image;
            }
            
        }
        frameCount++;
    }
    public void AddItemToSlot(ItemData newItem){
        item = newItem;
        // if (itemObject == null){
        //     itemObject = Instantiate(newItem.UIPrefab, transform);
        //     itemObject.GetComponent<Item>().item = newItem;
        //     itemObject.GetComponent<Item>().Reload();
        //     itemObject.GetComponent<RectTransform>().localPosition = Vector3.zero;
        // }
    }

    public void OnDrop(PointerEventData eventData)
    {
        //Debug.Log("OnDrop");
        item = DragDrop.itemBeingDragged.GetComponent<Item>().item;

        if(transform.CompareTag("Peppa's Bowl")){
            EventManager.Instance.FillPeppasBowl();
        }
        else if(transform.CompareTag("Laundry Slot")){
            for(int i=0;i<WorldData.itemsInLaundry.Length;i++){
                if(WorldData.itemsInLaundry[i]==null){
                   WorldData.itemsInLaundry[i] = item.Clone();
                   break;
                }
            }
        }
        else if(transform.CompareTag("DresserSlot")){
            //WorldData.dresser.addItem(item.Clone());
        }




        //if there is not item already then set our item.
        if (!itemObject) //adding item to an empty space
        {
            DragDrop.itemBeingDragged.transform.SetParent(transform);
            DragDrop.itemBeingDragged.transform.localPosition = new Vector2(0, 0);
        }
        else{
            //WorldData.inventory.addItem(itemObject.GetComponent<Item>().item.Clone());
            //EmptySlot();
            Debug.Log("Inventory is adding On Drop");
        }
        
    }
    public void EmptySlot(){
        if(itemObject!=null){
            Destroy(itemObject.gameObject);
        }
        ResetSlot();
    }
    public void ResetSlot(){
        itemObject = null;
        item = null;
        image = null;
    }

    public void InstantiateSlot(){
        itemObject = Instantiate(item.UIPrefab, transform);
        itemObject.GetComponent<Item>().Reload();
        itemObject.transform.SetParent(gameObject.transform);
        itemObject.GetComponent<RectTransform>().localPosition = Vector3.zero;
    }
}
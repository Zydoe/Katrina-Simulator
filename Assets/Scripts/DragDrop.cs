using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
 
public class DragDrop : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
 
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    public Canvas canvas;
 
    public static GameObject itemBeingDragged;
    Vector3 startPosition;
    public Transform startParent;
 
 
 
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
 
    }
 
 
    public void OnBeginDrag(PointerEventData eventData)
    {
        //Debug.Log("OnBeginDrag");
        canvasGroup.alpha = .6f;
        //So the ray cast will ignore the item itself
        canvasGroup.blocksRaycasts = false;
        startPosition = transform.position;
        startParent = transform.parent;
        //itemBeingDragged.transform.parent.GetComponent<ItemSlot>().updateNumbers();
        transform.SetParent(transform.root);
        itemBeingDragged = gameObject;
        itemBeingDragged.GetComponent<Item>().item.startParent = startParent;
        //InventorySystem.Instance.ReCalculateList();
        if(startParent.CompareTag("Laundry Slot")){
            for(int i=0;i<WorldData.itemsInLaundry.Length;i++){
                if(WorldData.itemsInLaundry[i]!=null){
                    if(WorldData.itemsInLaundry[i].itemName == itemBeingDragged.GetComponent<Item>().itemName){
                        WorldData.itemsInLaundry[i] = null;
                    }
                }
            }
        }
    }
 
    public void OnDrag(PointerEventData eventData)
    {
        //So the item will move with our mouse (at same speed)  and so it will be consistant if the canvas has a different scale (other then 1);
        //rectTransform.anchoredPosition += eventData.delta;
        //startParent.GetComponent<ItemSlot>().EmptySlot();

        Vector2 localPoint;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, eventData.position, eventData.pressEventCamera, out localPoint))
        {
            rectTransform.anchoredPosition = localPoint;
        }
    }
 
 
 
    public void OnEndDrag(PointerEventData eventData)
    {
        
        
 
        if (transform.parent == startParent || transform.parent == transform.root)
        {
            transform.position = startPosition;
            transform.SetParent(startParent);
 
        }
        else{
           itemBeingDragged.GetComponent<Item>().item.startParent.GetComponent<ItemSlot>().ResetSlot();
        }


        //Remove from previous container
        if(startParent.CompareTag("InventorySlot")){
            WorldData.inventory.removeItem(itemBeingDragged.GetComponent<Item>().item);
        }
        else if(startParent.CompareTag("DresserSlot")){
            WorldData.dresser.RemoveItem(itemBeingDragged.GetComponent<Item>().item);
        }

        //Add item to new container
        if(transform.parent.CompareTag("InventorySlot")){
            WorldData.inventory.addItem(itemBeingDragged.GetComponent<Item>().item.Clone());
        }
        else if(transform.parent.CompareTag("DresserSlot")){
            WorldData.dresser.addItem(itemBeingDragged.GetComponent<Item>().item.Clone());
        }
        itemBeingDragged = null;
        //Debug.Log("OnEndDrag");
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        //InventorySystem.Instance.ReCalculateList();
    }
 
 
 
}
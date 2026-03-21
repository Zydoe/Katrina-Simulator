using System.Collections.Generic;
using UnityEngine;

public class Dresser : MonoBehaviour
{
    GameObject dresserUI;
    List<ItemSlot> slots = new List<ItemSlot>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dresserUI = CanvasManager.Instance.dresserUI;
        fillSlots();
        RecalculateDresser();
        // for(int i=0;i<dresserUI.transform.childCount;i++){
        //     if(dresserUI.transform.GetChild(i).transform.CompareTag("DresserSlot")){
        //         if(WorldData.dresser.getItem(i)!=null){
        //             dresserUI.transform.GetChild(i).GetComponent<ItemSlot>().AddItemToSlot(WorldData.dresser.getItem(i));
        //         }
        //     }
        // }
    }
    void RecalculateDresser(){
            for(int i=0;i<dresserUI.transform.childCount;i++){
                if(dresserUI.transform.GetChild(i).transform.CompareTag("DresserSlot")){
                    if(WorldData.dresser.getItem(i)!=null){
                        AddDresserItem(WorldData.dresser.getItem(i),i);
                    }
                }
            }
    }
    void AddDresserItem(ItemData item, int position){
        GameObject itemObject = Instantiate(item.UIPrefab);
        itemObject.GetComponent<Item>().item = item;
        itemObject.GetComponent<Item>().Reload();
        itemObject.transform.SetParent(slots[position].transform);
        itemObject.GetComponent<RectTransform>().localPosition = Vector3.zero;
        slots[position].itemObject = itemObject;
        slots[position].AddItemToSlot(item);
    }
    void fillSlots(){
        for(int i=0;i<dresserUI.transform.childCount;i++){
            if(dresserUI.transform.GetChild(i).transform.CompareTag("DresserSlot")){
                slots.Add(dresserUI.transform.GetChild(i).GetComponent<ItemSlot>());
            }
        }
    }
    void OpenDresser(){
        //EventManager.Instance.interact-=OpenDresser;
        CanvasManager.Instance.openMenu(dresserUI);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        EventManager.Instance.interact -= OpenDresser;
        EventManager.Instance.interact += OpenDresser;
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        EventManager.Instance.interact-=OpenDresser;
        CanvasManager.Instance.inventory.SetActive(false);
        dresserUI.SetActive(false);
    }
}

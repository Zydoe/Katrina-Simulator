using System.Collections;
using UnityEngine;

public class LaundryMachine : MonoBehaviour
{
    GameObject laundryUI;
    public void OnActivate(){
        laundryUI = CanvasManager.Instance.laundryUI;
        for(int i=0;i<laundryUI.transform.childCount;i++){
            if(laundryUI.transform.GetChild(i).CompareTag("Laundry Slot") && laundryUI.transform.GetChild(i).childCount>=2){
                StartCoroutine(LaundryTimer(4));
                laundryUI.SetActive(false);
                CanvasManager.Instance.inventory.SetActive(false);
            }
        }
    }
    void Start()
    {
        laundryUI = CanvasManager.Instance.laundryUI;
        for(int i=0;i<laundryUI.transform.childCount;i++){
            if(laundryUI.transform.GetChild(i).CompareTag("Laundry Slot") && laundryUI.transform.GetChild(i).childCount>=2){
                laundryUI.transform.GetChild(i).GetComponent<ItemSlot>().AddItemToSlot(WorldData.itemsInLaundry[i]);
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(WorldData.laundryFinished){
            EventManager.Instance.interact -= OpenUI;
            EventManager.Instance.interact += OpenUI;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        EventManager.Instance.interact -= OpenUI;
        CanvasManager.Instance.inventory.SetActive(false);
        CanvasManager.Instance.laundryUI.SetActive(false);
    }
    void OpenUI(){
        CanvasManager.Instance.openMenu(CanvasManager.Instance.laundryUI);
    }

    public IEnumerator LaundryTimer(int laundryTime){
      WorldData.laundryFinished = false;
      GetComponent<AudioSource>().enabled = true;
      yield return new WaitForSeconds(laundryTime);
      GetComponent<AudioSource>().enabled = false;
      CleanClothes();
      WorldData.laundryFinished = true;
      Debug.Log("Laundry Machine is finished");
   }
   void CleanClothes(){
    for(int i=0;i<laundryUI.transform.childCount;i++){
            if(laundryUI.transform.GetChild(i).CompareTag("Laundry Slot") && laundryUI.transform.GetChild(i).childCount>=2){
                WorldData.itemsInLaundry[i].status = ItemData.Status.Clean;
                laundryUI.transform.GetChild(i).GetComponent<ItemSlot>().item.status = ItemData.Status.Clean;
            }
        }
   }
}

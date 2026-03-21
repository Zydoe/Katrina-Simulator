using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasManager : MonoBehaviour
{
    public static CanvasManager Instance { get; set; }
    public GameObject infoBar;
    public GameObject confirmationPopup;
    public GameObject peppaBowl;
    public GameObject inventory;
    public GameObject laundryUI;
    public GameObject dresserUI;
    public GameObject itemInfoUI;
    public GameObject quitScreen;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab)){
            inventory.SetActive(!inventory.activeSelf);
            peppaBowl.SetActive(false);
        }
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(quitScreen.activeSelf){
                closeUI();
            }
            else if(!quitScreen.activeSelf){
                if(inventory.activeSelf){
                    closeUI();
                }else{
                    closeUI();
                    quitScreen.SetActive(true);
                }
            }
        }
    }
    void Start()
    {
        inventory.GetComponent<InventoryUI>().ReCalculateInventory();
    }
    public void closeUI(){
        peppaBowl.SetActive(false);
        inventory.SetActive(false);
        itemInfoUI.SetActive(false);
        quitScreen.SetActive(false);
    }
    public void openMenu(GameObject menu){
        inventory.SetActive(true);
        menu.SetActive(true);
    }

    public static void DebugToConsole(string message){
        Debug.Log(message);
    }



}

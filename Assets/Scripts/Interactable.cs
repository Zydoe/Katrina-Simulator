using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string InteractableName;
    public string useText;

    private GameObject infoBar;

    private bool inZone;


    // Start is called before the first frame update
    void Start()
    {
        infoBar = CanvasManager.Instance.infoBar;
    }

    // Update is called once per frame
    void Update()
    {
        if(inZone){
            if(Input.GetKeyDown(WorldData.keyInteract)){
                EventManager.Instance.InvokeInteract();
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        infoBar.GetComponent<infoBar>().setName(InteractableName);
        infoBar.GetComponent<infoBar>().setInfo(useText);
        infoBar.GetComponent<infoBar>().showInfo();
        inZone=true;
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(infoBar!=null){
            infoBar.GetComponent<infoBar>().hideInfo();
        }
        inZone = false;
    }
}

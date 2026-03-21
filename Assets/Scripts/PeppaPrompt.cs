using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeppaPrompt : MonoBehaviour
{
    void Start()
    {
        if(WorldData.hasBeenOutside == false){
            CanvasManager.Instance.infoBar.GetComponent<infoBar>().setName("Katrina:");
            CanvasManager.Instance.infoBar.GetComponent<infoBar>().setInfo("Uh oh... Peppa is out of her cage...");
            StartCoroutine(TimeInfo());
            WorldData.hasBeenOutside = true;
        }
    }

    private IEnumerator TimeInfo(){
        CanvasManager.Instance.infoBar.GetComponent<infoBar>().showInfo();
        yield return new WaitForSeconds(5);
        CanvasManager.Instance.infoBar.GetComponent<infoBar>().hideInfo();
    }
}

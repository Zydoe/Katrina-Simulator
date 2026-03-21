using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using System.Threading;

public class PeppasBowl : MonoBehaviour
{
    public GameObject filledBowl;
    public GameObject emptiedBowl;


    void Start()
    {
        EventManager.Instance.fillBowl += fillBowl;
        if(WorldData.peppaBowlIsFull){
            fillBowl();
        }
    }
    public void fillBowl(){
        filledBowl.gameObject.SetActive(true);
        emptiedBowl.gameObject.SetActive(false);
        WorldData.peppaBowlIsFull=true;
        StartCoroutine(closeBowl());
    }

    public void emptyBowl(){
        filledBowl.gameObject.SetActive(false);
        emptiedBowl.gameObject.SetActive(true);
        WorldData.peppaBowlIsFull=false;
    }
    public void openBowl(){
        CanvasManager.Instance.openMenu(CanvasManager.Instance.peppaBowl);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        switch(WorldData.peppaBowlIsFull){
            case true:
                //Rummage
            break;
            case false:
                EventManager.Instance.interact += openBowl;
            break;
        }
        
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        EventManager.Instance.interact -= openBowl;
    }

    private IEnumerator closeBowl(){
        yield return new WaitForSeconds(1);
        CanvasManager.Instance.closeUI();
    }
}

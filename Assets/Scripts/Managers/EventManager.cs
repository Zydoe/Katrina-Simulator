using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; set; }


    public delegate void changingScene();
    public event changingScene sceneChange;

    //Filling peppas bowl
    public delegate void Interact();
    public event Interact interact;

    public delegate void FillBowl();
    public event FillBowl fillBowl;

    public void changeScene(){
        try{
            sceneChange.Invoke();
        }
        catch{
            
        }
    }

    public void InvokeInteract(){
        //try{
            interact.Invoke();
        //}
        //catch (Exception e){
       //     Debug.Log("Interact Failed: " + e.Data);
       // }
    }
    public void FillPeppasBowl(){
        try{
            fillBowl.Invoke();
        }
        catch{
            
        }
    }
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

}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchMap : MonoBehaviour
{
    public GameObject previousMap;
   public GameObject newMap;

    void OnTriggerEnter2D(Collider2D collision)
    {
        newMap.SetActive(true);
        previousMap.SetActive(false);
        Debug.Log("Katrina has entered the " + newMap.name);
    }
}

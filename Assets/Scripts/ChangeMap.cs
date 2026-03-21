using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMap : MonoBehaviour
{
   public GameObject mainMap;
   public GameObject subMap;

    void OnTriggerEnter2D(Collider2D collision)
    {
        subMap.SetActive(true);
        Debug.Log("Katrina has entered the " + subMap.name);
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        subMap.SetActive(false);
        Debug.Log("Katrina has left the " + subMap.name);
    }
}

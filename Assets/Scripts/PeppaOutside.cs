using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeppaOutside : MonoBehaviour
{
    public GameObject bossFight;
    public GameObject player;
    void OnTriggerEnter2D(Collider2D collision)
    {
        bossFight.SetActive(true);
        player.GetComponent<PlayerMovement>().enabled = false;
    }
    void Start()
    {
        if(WorldData.peppaInside){
            gameObject.SetActive(false);
        }
    }
}

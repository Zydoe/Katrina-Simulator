using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartLocation : MonoBehaviour
{
    public GameObject player;
    public GameObject kitchenSpawn;
    public GameObject bedroomSpawn;
    // Start is called before the first frame update
    void Start()
    {
      if(WorldData.lastScene=="Bedroom"){
        player.transform.position = bedroomSpawn.transform.position;
      }
      else if(WorldData.lastScene=="Backyard"){
        player.transform.position = kitchenSpawn.transform.position;
      }
      else if(WorldData.lastScene=="Basement"){
        player.transform.position = kitchenSpawn.transform.position;
      }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

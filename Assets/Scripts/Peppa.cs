using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peppa : MonoBehaviour
{
    public GameObject peppa;
    // Start is called before the first frame update
    void Start()
    {
        if(WorldData.peppaInside){
            peppa.SetActive(true);
        }
        else{
            peppa.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

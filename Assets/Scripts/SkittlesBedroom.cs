using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkittlesBedroom : MonoBehaviour
{
    public GameObject location6;
    public GameObject location7;
    public GameObject location8;
    public GameObject skittles;
    // Start is called before the first frame update
    void Start()
    {
        MoveSkittles();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void MoveSkittles(){
        switch (WorldData.skittlesLocation){
            case 6:
                skittles.SetActive(true);
                skittles.transform.position = new Vector3(location6.transform.position.x,location6.transform.position.y,-1);
                break;
            case 7:
                skittles.SetActive(true);
                skittles.transform.position = new Vector3(location7.transform.position.x,location7.transform.position.y,-1);
                break;
            case 8:
                skittles.SetActive(true);
                skittles.transform.position = new Vector3(location8.transform.position.x,location8.transform.position.y,-1);
                break;

        }
    }
}

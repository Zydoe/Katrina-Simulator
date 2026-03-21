using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skittles : MonoBehaviour
{

    public GameObject location1;
    public GameObject location2;
    public GameObject location3;
    public GameObject location4;
    public GameObject location5;
    // Start is called before the first frame update
    void Start()
    {
        //EventManager.Instance.sceneChange += changeLocation;
        changeLocation();
    }
    public void changeLocation(){
        int Random = UnityEngine.Random.Range(1,8);
        switch (Random){
            case 1:
            gameObject.SetActive(true);
            transform.position = location1.transform.position;
            WorldData.skittlesLocation = 1;
            break;
            case 2:
            gameObject.SetActive(true);
            transform.position = location2.transform.position;
            WorldData.skittlesLocation = 2;
            break;
            case 3:
            gameObject.SetActive(true);
            transform.position = location3.transform.position;
            WorldData.skittlesLocation = 3;
            break;
            case 4:
            gameObject.SetActive(true);
            transform.position = location4.transform.position;
            WorldData.skittlesLocation = 4;
            break;
            case 5:
            gameObject.SetActive(true);
            transform.position = location5.transform.position;
            WorldData.skittlesLocation = 5;
            break;
            case 6:
            gameObject.SetActive(false);
            WorldData.skittlesLocation = 6;
            break;
            case 7:
            gameObject.SetActive(false);
            WorldData.skittlesLocation = 7;
            break;
            case 8:
            gameObject.SetActive(false);
            WorldData.skittlesLocation = 8;
            break;
        }
        Debug.Log("Skittles has moved...");
    }
    
}

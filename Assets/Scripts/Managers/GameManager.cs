using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject player;
    public GameObject bedroomSpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnterBedroom();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void EnterBedroom(){
        if(SceneManager.GetActiveScene().name == "Bedroom" && WorldData.lastScene=="MainFloor"){
            player.transform.position = bedroomSpawn.transform.position;
        }
    }
}

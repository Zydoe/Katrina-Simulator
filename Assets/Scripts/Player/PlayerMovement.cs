using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float speed = 7;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Awake()
    {
       if(WorldData.testingMode){
            WorldData.Reset();
        } 
    }
    // Update is called once per frame
    void Update()
    {
        manageMovement();
    }
    

    void manageMovement(){
        Vector3 move = new Vector2();
        //forward/back
        if(Input.GetKey(KeyCode.W)){
            move.y = speed*Time.deltaTime;
        }
        else if(Input.GetKey(KeyCode.S)){
            move.y = speed*Time.deltaTime*-1;
        }

        //Left/Right
        if(Input.GetKey(KeyCode.D)){
            move.x = speed*Time.deltaTime;
        }
        else if(Input.GetKey(KeyCode.A)){
            move.x = speed*Time.deltaTime*-1;
        }

        if(Input.GetKey(KeyCode.A) ||Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.S)){
            GetComponent<AudioSource>().enabled = true;
        }
        else{
            GetComponent<AudioSource>().enabled = false;
        }
        transform.position += move;
    }
}

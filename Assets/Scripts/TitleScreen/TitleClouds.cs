using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleClouds : MonoBehaviour
{
    public float speed;
    Vector3 startCoords;
    void Start()
    {
        startCoords = transform.position;
    }
    void Update()
    {
        transform.position += new Vector3(speed * Time.deltaTime, 0,0);
        ResetClouds();
    }
    void ResetClouds()
    {
        if(transform.position.x>=45){
            transform.position = startCoords-new Vector3(18,0,0);
        }
    }
}

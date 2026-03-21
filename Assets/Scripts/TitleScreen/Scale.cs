using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scale : MonoBehaviour
{
    public float growAmount;
    public float maxGrow;
    public float minShrink;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.localScale += new Vector3(growAmount,growAmount,growAmount);
        if(transform.localScale.x>=maxGrow||transform.localScale.x<=minShrink){
            growAmount *= -1;
        }
    }

}

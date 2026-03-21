using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float rotateAmount;
    bool isSpinning;
    // Start is called before the first frame update
    void Start()
    {
        isSpinning = true;
        StartCoroutine(WaitForSpin());
    }

    // Update is called once per frame
    void Update()
    {
        spin();
    }

    private IEnumerator WaitForSpin(){
        while(true){
            yield return new WaitForSeconds(1);
            isSpinning = false;
            yield return new WaitForSeconds(3);
            isSpinning = true;
        }
    }
    private void spin(){
        //gameObject.transform.localRotation *= Quaternion.Euler(new Vector3(0,0,transform.localRotation.z+rotateAmount));
        if(isSpinning){
            transform.Rotate(0,0,rotateAmount*Time.deltaTime);
        }
    }
}

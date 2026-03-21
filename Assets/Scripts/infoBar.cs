using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class infoBar : MonoBehaviour
{

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI infoText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setName(string newName){
        nameText.text = newName;
    }
    public void setInfo(string newInfo){
        infoText.text = newInfo;
    }

    public void showInfo(){
        gameObject.SetActive(true);
    }
    public void hideInfo()
    {
        gameObject.SetActive(false);
    }
}

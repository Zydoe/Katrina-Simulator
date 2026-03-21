using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;
using TMPro;

public class ConfirmationPopup : MonoBehaviour
{
    public TextMeshProUGUI question;

    public delegate void confirmationPopup();
    public event confirmationPopup confirmed;

    public void setQuestion(string q){
        question.text = q;
    }
    public void yesPressed(){
        confirmed.Invoke();
        gameObject.SetActive(false);
    }
    public void noPressed(){
        gameObject.SetActive(false);
    }
}

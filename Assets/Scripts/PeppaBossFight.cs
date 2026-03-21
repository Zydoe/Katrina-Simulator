using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PeppaBossFight : MonoBehaviour
{
    public GameObject peppa;
    public GameObject victoryScreen;
    public GameObject defeatScreen;
    public GameObject Timer;
    public GameObject player;
    public GameObject worldPeppa;
    public GameObject treatButton;
    public GameObject coolDownUI;
    public TextMeshProUGUI time;
    public GameObject backyard;
    public float BossTimer;
    [SerializeField]
    private float secondsRemaining;
    private float miliSecondsRemaining = 0;
    private float speed = 0;
    // Start is called before the first frame update
    void Start()
    {
        if(WorldData.testingMode){
            WorldData.Reset();
        }
        Timer.SetActive(true);
        secondsRemaining = BossTimer;
        StartCoroutine(CountDownSeconds());
        worldPeppa.GetComponent<AudioSource>().enabled = true;
        backyard.GetComponent<AudioSource>().enabled = false;
        speed = -10;

        treatButton.SetActive(WorldData.hasTreat());
    }

    // Update is called once per frame
    void Update()
    {
        peppa.transform.position += new Vector3(speed*Time.deltaTime,0,0);

        if(peppa.transform.localPosition.x >= 610){
            StartCoroutine(Victory(5));
            StopCoroutine(MoveTime(1));
            peppa.transform.position = new Vector3(609,peppa.transform.position.y,peppa.transform.position.z);
        }

        //Timer
        time.text = ConertTimeToString();
    }

    public void cry(){
        speed = 80;
        StartCoroutine(MoveTime(2));
    }
    public void whistle(){
        speed = 50;
        StartCoroutine(MoveTime(3));
    }
    public void call(){
        speed = 0;
        StartCoroutine(MoveTime(2));
    }
    public void treat(){
        speed = 120;
        StartCoroutine(MoveTime(5));
    }

    private IEnumerator MoveTime(float seconds){
        coolDownUI.SetActive(true);
        yield return new WaitForSeconds(seconds);
        speed = -15;
        StopCoroutine(MoveTime(seconds));
        coolDownUI.SetActive(false);
    }
    private IEnumerator Victory(float seconds){
        victoryScreen.SetActive(true);
        speed=0;
        Debug.Log("VICTORY: Katrina won against Peppa!");
        Timer.SetActive(false);
        yield return new WaitForSeconds(seconds);
        player.GetComponent<PlayerMovement>().enabled = true;
        worldPeppa.SetActive(false);
        WorldData.peppaInside = true;
        StopCoroutine(Victory(seconds));
        worldPeppa.GetComponent<AudioSource>().enabled = false;
        backyard.GetComponent<AudioSource>().enabled = true;
        gameObject.SetActive(false);
    }
    private IEnumerator FailBoss(float seconds){
        speed=0;
        Debug.Log("Katrina Failed to convice peppa to return");
        player.GetComponent<PlayerMovement>().enabled = true;
        defeatScreen.SetActive(true);
        Timer.SetActive(false);
        yield return new WaitForSeconds(seconds);
        worldPeppa.GetComponent<AudioSource>().enabled = false;
        backyard.GetComponent<AudioSource>().enabled = true;
        gameObject.SetActive(false);
        StopCoroutine(FailBoss(seconds));
        SceneManager.LoadScene("Bedroom");
    }
    private IEnumerator CountDownSeconds(){
        bool counting = true;
        while(counting){
            yield return new WaitForSeconds(0.016f);
            miliSeconds();
            if(secondsRemaining<=0){
                secondsRemaining = 0;
                miliSecondsRemaining = 0;
                StartCoroutine(FailBoss(5));
                counting=false;
            }
        }
    }
    private void miliSeconds(){
        if(miliSecondsRemaining<0){
            miliSecondsRemaining = 60;
            secondsRemaining-=1;
        }
        miliSecondsRemaining-=1;
    }
    /**
    Formats time to 2 digits
    Returns Time as String
    */
    private string ConertTimeToString(){
        string seconds;
        string miliSeconds;
        if(secondsRemaining<10){
            seconds = "0"+secondsRemaining;
        }
        else{
            seconds = secondsRemaining.ToString();
        }
        if(miliSecondsRemaining<10){
            miliSeconds = "0"+miliSecondsRemaining;
        }
        else{
            miliSeconds = miliSecondsRemaining.ToString();
        }
        
        return seconds + ":" + miliSeconds;
    }


}

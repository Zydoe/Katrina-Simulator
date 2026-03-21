using System;
using Unity.VisualScripting;
using UnityEngine;

public class ClothesManager : MonoBehaviour
{
    public static ClothesManager Instance {get;set;}
    public GameObject[] clothes = new GameObject[6];
    void Awake()
    {
       if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    public void UpdateClothes(){
        for(int i=0;i<clothes.Length;i++){
            clothes[i].SetActive(WorldData.clothes[i]);
        }
    }
    public void UpdateClothesWorldData(){
        for(int i=0;i<clothes.Length;i++){
            WorldData.clothes[i] = clothes[i].activeSelf;
        }
    }
    public void SpawnRandomClothes(){
        int random = UnityEngine.Random.Range(0,5);
        clothes[random].SetActive(true);
        UpdateClothesWorldData();
    }
    void Start()
    {
        UpdateClothes();
    }
}
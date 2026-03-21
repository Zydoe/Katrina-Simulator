using UnityEngine;

public class Bed : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Sleep(){
        ClothesManager.Instance.SpawnRandomClothes();
        WorldData.peppaBowlIsFull = false;
        Debug.Log("Sleeping");
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        EventManager.Instance.interact -= Sleep;
        EventManager.Instance.interact += Sleep;
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        EventManager.Instance.interact -= Sleep;
    }
}

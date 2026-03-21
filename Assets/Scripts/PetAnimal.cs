using UnityEngine;

public class PetAnimal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnInteract(){
        GetComponent<AudioSource>().Play();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        EventManager.Instance.interact -= OnInteract;
        EventManager.Instance.interact += OnInteract;
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        EventManager.Instance.interact -= OnInteract;
    }
}

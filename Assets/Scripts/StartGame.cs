using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    public void startGame(){
        SceneManager.LoadScene("Bedroom");
    }
    public void StartNewGame(){
        WorldData.Reset();
        SceneManager.LoadScene("Bedroom");
    }
}

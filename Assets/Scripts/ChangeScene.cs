using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public string question;
    public GameObject popup;
    public string sceneName;

    
    void Start()
    {
        popup = CanvasManager.Instance.confirmationPopup;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        popup.GetComponent<ConfirmationPopup>().confirmed += changeScene;
        popup.GetComponent<ConfirmationPopup>().setQuestion(question);
        popup.SetActive(true);
    }

    void changeScene(){
        popup.GetComponent<ConfirmationPopup>().confirmed -= changeScene;
        WorldData.lastScene=SceneManager.GetActiveScene().name;
        EventManager.Instance.changeScene();
        if(sceneName=="Bedroom" && WorldData.lastScene == "MainFloor" || sceneName=="MainFloor" && WorldData.lastScene == "Bedroom"){

        }
        else if(sceneName=="Bedroom" || sceneName=="MainFloor"){
            CheerMusic.Instance.PlayMusic();
        }
        else{
            CheerMusic.Instance.StopMusic();
        }
        SceneManager.LoadScene(sceneName);
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(popup!=null)
        popup.SetActive(false);
    }
}

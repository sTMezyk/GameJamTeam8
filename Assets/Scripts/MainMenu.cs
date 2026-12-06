using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
 public void Play(){
    SceneManager.LoadScene("House");
 }
 public void Credits(){
    SceneManager.LoadScene("Credits");
 }
 public void ExitGame(){
    Application.Quit();
    Debug.Log("quituje");
 }
}

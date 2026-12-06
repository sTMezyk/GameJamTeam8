using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
 public void Play(){
    SceneManager.LoadScene("Notes");
 }
 public void Credits(){
    SceneManager.LoadScene("Credits");
 }
 public void ExitGame(){
    Application.Quit();
    Debug.Log("quituje");
 }
 public void GoHome(){
    SceneManager.LoadScene("House");
 }
}

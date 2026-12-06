using UnityEngine;
using UnityEngine.SceneManagement;

public class NoteMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void GoPlay()
    {
        SceneManager.LoadScene("House");
    }
}

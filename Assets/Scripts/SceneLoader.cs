using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private string spawnPoint;
    [SerializeField] private float fadeDuration;
    [SerializeField] private SceneFade sceneFade;
    private Transform _playerPos;
    
    public IEnumerator Start()
    {
        _playerPos = GameObject.FindGameObjectWithTag("Player").transform;
        if (PlayerPrefs.HasKey("LastSceneIndex"))
        {
            var currentSpawn = PlayerPrefs.GetString("SpawnPoint");
            if(GameObject.Find(currentSpawn))
                _playerPos.position = GameObject.Find(currentSpawn).transform.position;
        }
        
        yield return sceneFade.FadeInCoroutine(fadeDuration);
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadSceneCoroutine());
        }
    }

    private IEnumerator LoadSceneCoroutine()
    {
        yield return sceneFade.FadeOutCoroutine(fadeDuration);
        
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        PlayerPrefs.SetInt("LastSceneIndex", currentSceneIndex);
        PlayerPrefs.SetString("SpawnPoint", spawnPoint);
        PlayerPrefs.SetString("NextScene", sceneName);
        PlayerPrefs.Save();

        SceneManager.LoadScene(sceneName);
    }
}

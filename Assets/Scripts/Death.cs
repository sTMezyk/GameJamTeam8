using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Death : MonoBehaviour
{
    private Animator _animator;
    void Start()
    {
        _animator = GetComponent<Animator>();
        StartCoroutine(PlayActionWithDuration("Death"));
    }

    private IEnumerator PlayActionWithDuration(string animName) {
        _animator.Play(animName);
        float duration = _animator.GetCurrentAnimatorClipInfo(0)[0].clip.length;
        yield return new WaitForSeconds(duration);
        
        SceneManager.LoadScene("MainMenu");
    }
}

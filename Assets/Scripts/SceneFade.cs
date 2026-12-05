using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SceneFade : MonoBehaviour
{
    private Image _fadeImage;

    private void Awake()
    {
        _fadeImage = GetComponent<Image>();
    }

    public IEnumerator FadeInCoroutine(float duration)
    {
        Color startColor = new Color(_fadeImage.color.r, _fadeImage.color.g, _fadeImage.color.b, 1);
        Color endColor = new Color(_fadeImage.color.r, _fadeImage.color.g, _fadeImage.color.b, 0);
        
        yield return FadeCoroutine(startColor, endColor, duration);
        gameObject.SetActive(false);
    }
    
    public IEnumerator FadeOutCoroutine(float duration)
    {
        Color startColor = new Color(_fadeImage.color.r, _fadeImage.color.g, _fadeImage.color.b, 0);
        Color endColor = new Color(_fadeImage.color.r, _fadeImage.color.g, _fadeImage.color.b, 1);
        
        gameObject.SetActive(true);
        yield return FadeCoroutine(startColor, endColor, duration);
    }

    private IEnumerator FadeCoroutine(Color startColor, Color endColor, float duration)
    {
        float elapsedTime = 0;
        float elapsedPerc = 0;

        while (elapsedPerc < 1)
        {
            elapsedPerc = elapsedTime / duration;
            _fadeImage.color = Color.Lerp(startColor, endColor, elapsedPerc);
            
            yield return null;
            elapsedTime += Time.deltaTime;
        }
    }
}

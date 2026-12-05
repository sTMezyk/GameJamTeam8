using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(TMP_Text))]
public class DialogManager : MonoBehaviour
{
    [FormerlySerializedAs("_popup")] [SerializeField] private TMP_Text popup;
    
    public Queue<string> PopupsQueue =  new Queue<string>();
    private bool _handlingQueue = false;

    void Awake()
    {
        popup = GetComponent<TMP_Text>();
        Thoughts.RegisterDialogManager(this);
        
        popup.text = "";
    }

    public void QueueDialog(string text)
    {
        PopupsQueue.Enqueue(text);
        StartCoroutine(HandlePopupsCoroutine());
    }
    
    IEnumerator HandlePopupsCoroutine()
    {
        if (!_handlingQueue)
        {
            _handlingQueue = true;
            
            while (PopupsQueue.Count > 0)
            {
                string text = PopupsQueue.Dequeue();
                popup.text = text;
                popup.alpha = 0f;
                
                float elapsed = 0f;
                float fadeInTime = 0.5f;
                float fadeOutTime = 1f;
                float readTime = text.Length * 0.1f;

                while (elapsed < fadeInTime + readTime + fadeOutTime)
                {
                    elapsed += Time.deltaTime;
                    if (elapsed < fadeInTime)
                    {
                        popup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeInTime);
                    }
                    else if (elapsed >= readTime + fadeInTime)
                    {
                        popup.alpha = Mathf.Lerp(1f, 0f, (elapsed - fadeInTime - readTime) / fadeOutTime);
                    }
                    yield return null;
                }

                popup.alpha = 0f;
            }
            popup.text = "";
            _handlingQueue = false;
        }
    }
}

using System;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public string objectiveDecription = "Pick up milk";
    private bool _isInteracted = false;

    public bool IsInteracted
    {
        get => _isInteracted;
        set
        {
            if (_isInteracted == value) return;
            if (_isInteracted && !value) return;

            _isInteracted = value;
            OnInteracted?.Invoke();
        }
    }
    public event Action OnInteracted;
    
    public void Interact()
    {
        IsInteracted = true;
    }
}

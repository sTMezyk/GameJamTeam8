using System;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public void Interact()
    {
        OnInteracted?.Invoke(this);
    }
    
    public event Action<Interactable> OnInteracted;
}

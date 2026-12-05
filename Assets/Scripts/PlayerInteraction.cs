using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class PlayerInteraction : MonoBehaviour
{
    private List<Interactable> overlappingInteractables =  new List<Interactable>();
    
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            foreach (Interactable interactable in overlappingInteractables)
            {
                interactable.Interact();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent<Interactable>(out Interactable interactable))
        {
            overlappingInteractables.Add(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent<Interactable>(out Interactable interactable))
        {
            overlappingInteractables.Remove(interactable);
        }
    }
}

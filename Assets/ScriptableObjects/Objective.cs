using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Objective", fileName = "Objective")] 
public class Objective : ScriptableObject
{
    public string description = "Pick up milk";
    public List<Interactable> interactables = new List<Interactable>();
    private List<Interactable> _interacted = new List<Interactable>();
    
    private bool _isCompleted = false;

    public bool IsCompleted
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted == value) return;
            if (_isCompleted && !value) return;

            _isCompleted = value;
            OnCompleted?.Invoke(this);
        }
    }
    public event Action<Objective> OnCompleted;

    private void OnEnable()
    {
        foreach (var interactable in interactables)
        {
            interactable.OnInteracted += ProgressObjective;
        }
    }

    private void ProgressObjective(Interactable interactable)
    {
        interactable.OnInteracted -= ProgressObjective;
        interactables.Remove(interactable);
        _interacted.Add(interactable);
        
        if (interactables.Count == 0) IsCompleted = true;
    }

    private void OnDisable()
    {
        foreach (var interactable in interactables)
        {
            interactable.OnInteracted -= ProgressObjective;
        }
    }
}
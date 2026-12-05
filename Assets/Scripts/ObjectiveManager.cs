using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private List<Objective> objectives;

    private Queue<Objective> _objectiveQueue;
    private Objective _currentObjective;
    
    public event Action OnObjectiveGroupProgressed;

    private void Awake()
    {
        _objectiveQueue = new Queue<Objective>(objectives);
    }

    private void OnEnable()
    {
        _currentObjective = _objectiveQueue.Dequeue();
        
        foreach (var objective in _currentObjective.interactables)
        {
            objective.OnInteracted += ProgressObjectiveGroup;
        }
    }

    private void OnDisable()
    {
        foreach (var interactable in _currentObjective.interactables)
        {
            interactable.OnInteracted -= ProgressObjectiveGroup;
        }
    }

    private void ProgressObjectiveGroup()
    {
        OnObjectiveGroupProgressed?.Invoke();
    }
    
    public string GetObjectiveGroupText()
    {
        return _currentObjective.ToString();
    }
}

[System.Serializable]
public class Objective
{
    public List<Interactable> interactables;

    public override string ToString()
    {
        string result = "";

        for (int i = 0; i < interactables.Count; i++)
        {
            result += interactables[i].IsInteracted ? $"<s>{interactables[i].objectiveDecription}</s>" : interactables[i].objectiveDecription;
            if (i < interactables.Count - 1) result += Environment.NewLine;
        }
        return result;
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private List<Objective> objectives;

    private Queue<Objective> _objectiveQueue;
    private Objective _currentObjective;
    private int _completed = 0;
    
    public event Action OnObjectiveGroupProgressed;

    private void Awake()
    {
        _objectiveQueue = new Queue<Objective>(objectives);
    }

    private void OnEnable()
    {
        LoadObjective();
    }

    private void LoadObjective()
    {
        if (_objectiveQueue.Count > 0)
        {
            _currentObjective = _objectiveQueue.Dequeue();

            foreach (var interactable in _currentObjective.interactables)
            {
                interactable.OnInteracted += ProgressObjectiveGroup;
                interactable.IsActive = true;
            }
        }
    }

    private void OnDisable()
    {
        foreach (var interactable in _currentObjective.interactables)
        {
            interactable.OnInteracted -= ProgressObjectiveGroup;
        }
    }

    private void ProgressObjectiveGroup(Interactable interactable)
    {
        interactable.OnInteracted -= ProgressObjectiveGroup;
        
        _completed++;
        if (_completed >= objectives.Count)
        {
            LoadObjective();
            _completed = 0;
        }
        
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

using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    [SerializeField] private List<ObjectiveGroup> objectives;

    private Queue<ObjectiveGroup> _objectiveGroupQueue;
    private ObjectiveGroup _currentObjectiveGroup;
    
    public event Action OnObjectiveGroupProgressed;

    private void Awake()
    {
        _objectiveGroupQueue = new Queue<ObjectiveGroup>(objectives);
    }

    private void OnEnable()
    {
        _currentObjectiveGroup = _objectiveGroupQueue.Dequeue();
        
        foreach (var objective in _currentObjectiveGroup.objectives)
        {
            objective.OnCompleted += ProgressObjectiveGroup;
        }
    }

    private void OnDisable()
    {
        foreach (var objective in _currentObjectiveGroup.objectives)
        {
            objective.OnCompleted -= ProgressObjectiveGroup;
        }
    }

    private void ProgressObjectiveGroup(Objective objective)
    {
        OnObjectiveGroupProgressed?.Invoke();
    }
    
    public string GetObjectiveGroupText()
    {
        return _currentObjectiveGroup.ToString();
    }
}

[System.Serializable]
public class ObjectiveGroup
{
    public List<Objective> objectives;

    public override string ToString()
    {
        string result = "";

        for (int i = 0; i <= objectives.Count; i++)
        {
            result += objectives[i].IsCompleted ? $"<s>{objectives[i].ToString()}</s>" : objectives[i].ToString();
            if (i <= objectives.Count - 1) result += Environment.NewLine;
        }
        return result;
    }
}

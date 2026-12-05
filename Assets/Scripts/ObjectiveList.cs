using System;
using TMPro;
using UnityEngine;

public class ObjectiveList : MonoBehaviour
{
    private ObjectiveManager _objectiveManager;
    [SerializeField] private TMP_Text objectiveDisplay;
    private void Start()
    {
        _objectiveManager = FindFirstObjectByType<ObjectiveManager>();
        DisplayObjectives();
        
        _objectiveManager.OnObjectiveGroupProgressed += DisplayObjectives;
    }

    private void DisplayObjectives()
    {
        objectiveDisplay.text = $"<color=#FFFF00>Objectives</color>{Environment.NewLine}{_objectiveManager.GetObjectiveGroupText()}";
    }
}

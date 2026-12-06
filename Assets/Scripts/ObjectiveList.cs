using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class ObjectiveList : MonoBehaviour
{
    [SerializeField] private ObjectiveManager _objectiveManager;
    [SerializeField] private TMP_Text objectiveDisplay;
    
    private void Start()
    {
        
        DisplayObjectives();
        _objectiveManager.OnObjectiveGroupProgressed += DisplayObjectives;
    }

    private void OnEnable()
    {
        DisplayObjectives();
        _objectiveManager.OnObjectiveGroupProgressed += DisplayObjectives;
    }

    private void OnDisable()
    {
        _objectiveManager.OnObjectiveGroupProgressed -= DisplayObjectives;
    }

    private void DisplayObjectives()
    {
        objectiveDisplay.text = $"<b><color=#000000>Objectives:</color></b>{Environment.NewLine}{Environment.NewLine}<color=#000000>{_objectiveManager.GetObjectiveGroupText()}</color>";
    }
}

using System;
using UnityEngine;

public static class Progression
{
    private static int _progress = 0;
    
    public static int Progress { get; private set; }
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        Progress = 0;
    }

    public static void IncrementProgress()
    {
        Progress++;
        PromptProgressDialog();
    }

    private static void PromptProgressDialog()
    {
        switch (Progress)
        {
            case 1: Thoughts.PromptDialog("I must visit mother's grave"); break;
            case 2: Thoughts.PromptDialog("Now I can go back home"); break;
        }
    }
}

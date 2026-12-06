using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class Progression
{
    private static int _progress = 0;
    public static int Progress { get; private set; }

    public static bool MonsterHintSeen { get; private set; }
    
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        Progress = 0;
        MonsterHintSeen = false;
    }

    public static void IncrementProgress()
    {
        Progress++;
        if(Progress>=3){
            SceneManager.SceneLoad("Ending");
        }
        PromptProgressDialog();
    }

    public static void TriggerMonsterHint()
    {
        MonsterHintSeen = true;
        Thoughts.PromptDialog("Pretend not to notice");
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

using JetBrains.Annotations;

public static class Thoughts
{
    [CanBeNull] private static DialogManager _dialogManager = null;

    public static void RegisterDialogManager(DialogManager dialogManager)
    { 
        _dialogManager = dialogManager;
    }

    public static void PromptDialog(string popup)
    {
        if (_dialogManager != null) _dialogManager.QueueDialog(popup);
    }
}

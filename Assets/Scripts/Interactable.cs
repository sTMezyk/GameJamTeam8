using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Interactable : MonoBehaviour
{
    [SerializeField] private Sprite interactedSprite;
    public string objectiveDecription = "Pick up milk";
    
    private bool _isInteracted = false;
    private bool _isActive = false;
    

    public bool IsInteracted
    {
        get => _isInteracted;
        set
        {
            if (_isInteracted == value) return;
            if (_isInteracted && !value) return;

            _isInteracted = value;
            OnInteracted?.Invoke(this);
        }
    }
    
    public bool IsActive
    {
        get => _isActive;
        set
        { 
            if (_isActive == value) return;
            if (_isInteracted && !value) return;
            
            _isActive = value;
        }
    }
    
    public event Action<Interactable> OnInteracted;

    private void Awake()
    {
        //if (!gameObject.GetComponent<Collider2D>().isTrigger) Debug.LogError($"Collider2D na {gameObject.name} musi być isTrigger");
    }
    
    private void ChangeSprite()
    {
        if (TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer))
        {
            if (interactedSprite) spriteRenderer.sprite = interactedSprite;
            else spriteRenderer.sprite = null;
        }
    }

    public void Interact()
    {
        if (!IsActive || IsInteracted)
        {
            Thoughts.PromptDialog("I need to do something else");
            return;
        }
        IsInteracted = true;
        ChangeSprite();
    }
}

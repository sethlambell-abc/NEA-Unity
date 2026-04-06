using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private string defaultPrompt = "Press E to interact";

    public virtual string PromptMessage
    {
        get { return defaultPrompt; }
    }

    public virtual void Interact()
    {
        Debug.Log($"Interacted with {gameObject.name}");
    }

    public virtual string GetPrompt()
    {
        return PromptMessage;
    }
}
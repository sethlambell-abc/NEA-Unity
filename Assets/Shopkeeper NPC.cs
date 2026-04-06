using UnityEngine;

public class ShopkeeperNPC : Interactable
{
    public override string PromptMessage => "Press E to interact";

    public override void Interact()
    {
        ShopMenuUI.Instance.OpenMenu();
    }
}

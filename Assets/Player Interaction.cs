using UnityEngine;
using TMPro;
using UnityEngine.Experimental.AI;
using System.Transactions;

public class PlayerPickup : MonoBehaviour
{
    public float pickupRange = 5f; //sets the distance of which things fcan be picked up from
    public Transform holdPosition; // sets how far away the object is held from the player
    public TMP_Text placePromptText; // where to put place prompt text
    public TMP_Text promptText; // where to place other prompt text
    private GameObject heldObject; // the object currently held
    private Collider playerCollider; // disables collision between held object and player
    private Collider heldCollider; // enables collision when dropped

    private void Start()
    {
        playerCollider = GetComponent<Collider>(); // gets collider

        if (placePromptText != null)
            placePromptText.gameObject.SetActive(false);  

        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) 
        {
            if (heldObject == null)
                TryPickupOrInteract(); // if not holding anything then pick up/interact
            else
                TryPlaceOrDrop(); // if holding then place/drop
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            TryMoveShelf();
        }
        if (heldObject != null) 
        {
            heldObject.transform.position = holdPosition.position; //makes it so the held object follows the player
            heldObject.transform.rotation = holdPosition.rotation; 
        }

        UpdatePrompt(); // change the prompt based on what the player is looking at
    }
    void TryPickupOrInteract()
    {
        Ray ray = new Ray(transform.position, transform.forward); //creates a forward ray from the playuer

        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange)) //checks if ray hits anything
        {
            Interactable interactable = hit.collider.GetComponent<Interactable>(); 
            if (interactable != null) 
            {
                Shelf shelf = interactable.GetComponent<Shelf>();
                if (shelf != null)
                {
                    promptText.text = "Press B to move shelf";
                }
                else
                {
                    promptText.text = interactable.PromptMessage;
                }
                promptText.gameObject.SetActive(true);
            }

            if (hit.rigidbody != null) // if item has rigidbody then it can be picked up
            {
                heldObject = hit.rigidbody.gameObject;
                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                rb.useGravity = false; 
                rb.isKinematic = true; // disable physics so it doesnt collide or fall
                heldCollider = heldObject.GetComponent<Collider>(); 
                Physics.IgnoreCollision(playerCollider, heldCollider, true); //stops object from hitting player
            }
        }
    }
    void TryPlaceOrDrop()
    {
        Ray ray = new Ray(transform.position, transform.forward); // another ray 

        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange)) // check if looking at shelf
        {
            Shelf shelf = hit.collider.GetComponent<Shelf>();

            if (shelf != null)
            {
                ContainerComponent container = heldObject.GetComponent<ContainerComponent>(); // if the object is a container, unload its items into the shelf
                if (container != null) 
                {
                    container.UnloadItems(shelf);
                    heldObject = null;
                    heldCollider = null;
                    HidePrompts();
                    return;
                }
                bool placed = shelf.TryPlaceItem(heldObject); // if the shelf has room and can take items, place them
                if (placed)
                {
                    heldObject = null;
                    heldCollider = null;
                    HidePrompts();
                    return;
                }
            }
        }
        Drop(); // if not placed, drop
    }
    void Drop()
    {
        if (heldObject == null) 
            return;
        Physics.IgnoreCollision(playerCollider, heldCollider, false);  // drops held item
        Rigidbody rb = heldObject.GetComponent<Rigidbody>(); 
        rb.useGravity = true; // starts collisions again
        rb.isKinematic = false; 

        heldObject = null; 
        heldCollider = null; // restores physics
        HidePrompts(); 
    }

    void UpdatePrompt()
    {
        Ray ray = new Ray(transform.position, transform.forward); // ray forward from player
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange)) // detect objects in front
        {
            if (heldObject != null) // if player holding an item
            {
                Shelf shelf = hit.collider.GetComponent<Shelf>(); // check if looking at shelf
                if (shelf != null) // if shelf found
                {
                    placePromptText.text = "Press E to place"; // tell player how to place
                    placePromptText.gameObject.SetActive(true); // show placement prompt
                    promptText.gameObject.SetActive(false); // hide pickup prompt
                    return; 
                }
                else
                {
                    placePromptText.gameObject.SetActive(false); // hide place prompt if not shelf
                }
            }
            else // not holding anything
            {
                Interactable interactable = hit.collider.GetComponent<Interactable>(); // check interactable
                if (interactable != null) // show interaction prompt
                {
                    promptText.text = interactable.PromptMessage; // use interactable message
                    promptText.gameObject.SetActive(true); // show interactable prompt
                    placePromptText.gameObject.SetActive(false); // hide place prompt
                    return; // done
                }
                if (hit.rigidbody != null) // pickable object detected
                {
                    promptText.text = "Press E to pick up"; // tell player to pick up
                    promptText.gameObject.SetActive(true); // show pickup prompt
                    placePromptText.gameObject.SetActive(false); // hide place prompt
                    return; // done
                }
            }
        }

        HidePrompts(); // hide prompts if nothing is in range
    }
    void HidePrompts()
    {
        if (promptText != null)
            promptText.gameObject.SetActive(false); // hide interaction prompt
        if (placePromptText != null)
            placePromptText.gameObject.SetActive(false); // hide placement prompt
    }
    
    void TryMoveShelf()
    {
        Ray ray = new Ray
            (transform.position + Vector3.up * 1.6f, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 5f))
        {
            Shelf shelf = hit.collider.GetComponent<Shelf>();
            if (shelf != null)
            {
                shelf.Move(transform);
            }
        }
    }
}
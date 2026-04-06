using UnityEngine;

public class Shelf : Interactable
{
    public Transform[] snapPoints; // spots on the shelf where items can snap into place
    public float snapRange = 2.5f; // how close an item needs to be to snap (not used here but good for future logic)
    public ContainerComponent currentBox; // keeps track of the box currently sitting on this shelf
    private bool isMoved = false;
    private Transform follow;
    public override string PromptMessage => "Press B to move shelf";
        public Transform GetFreeSnapPoint()
    {
        foreach (var point in snapPoints) // loops through all snap points and returns the first empty one
        {
            if (point.childCount == 0) // if nothing is snapped here
                return point;
        }
        return null; // no free spots left
    }

    public bool TryPlaceItem(GameObject item)
    {
        Transform point = GetFreeSnapPoint(); // find an empty snap point
        if (point == null)
        {
            Debug.Log("No free shelf slots available!"); // shelf is full
            return false;
        }
        item.transform.SetParent(point, false); // attach the item to the snap point and reset its local transform
        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;
        item.transform.localScale = Vector3.one;
        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true; // disable physics so item doesnt move
            rb.useGravity = false;
        }
        ContainerComponent box = item.GetComponent<ContainerComponent>(); // if the item is a container box, store a reference to it
        if (box != null)
        {
            currentBox = box;
        }
        Debug.Log($"{item.name} placed on shelf slot: {point.name}"); // tells in console what item was placed and where
        return true; // placement successful
    }

    public bool HasItem(ShopItemData item)
    {
        return currentBox != null && currentBox.HasItem(item); // checks if the shelf has a box AND that box contains the requested item
    }

    public int TakeItems(ShopItemData item, int amount)
    {
        if (currentBox == null) // no box on the shelf, nothing to take
            return 0;

        if (!currentBox.HasItem(item)) // box doesn't contain this item type
            return 0;
        int taken = currentBox.TakeItems(amount); // remove items from the box
        if (currentBox.itemCount <= 0) // if the box is now empty, destroy it and clear the reference
        {
            Destroy(currentBox.gameObject);
            currentBox = null;
        }
        return taken; // return how many items were actually taken
    }

    public void RemoveItem(GameObject item)
    {
        if (item.transform.parent != null && item.transform.parent.IsChildOf(transform)) // make sure the item is actually on the right shelf before removing it
        {
            item.transform.SetParent(null); // detach from shelf
            Rigidbody rb = item.GetComponent<Rigidbody>(); // turn physics back on so it behaves normally again
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }
            currentBox = null; // shelf no longer has a box
            Debug.Log($"{item.name} removed from shelf");
        }
    }

    public void Move(Transform playerCamera)
    {
        isMoved = !isMoved;
        if (isMoved)
        {
            follow = playerCamera;
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }
        }
        else
        {
            follow = null;
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }
        }
    }

    private void Update()
    {
        if (isMoved && follow != null)
        {
            Vector3 targetPos = follow.position + follow.forward * 2f;
            targetPos.y = transform.position.y;
            transform.position = targetPos;
        }
    }
    public override void Interact()
    {
          
    }
}

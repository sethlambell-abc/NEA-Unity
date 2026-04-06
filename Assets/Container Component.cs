using UnityEngine;

public class ContainerComponent : MonoBehaviour
{
    [Header("Contents")]
    public ItemData containedItemData;
    public int itemCount = 8;

    [Header("Prefabs")]
    public GameObject emptyBoxPrefab;

    PlayerXP playerXP;

    [System.Obsolete]
    void Awake()
    {
        playerXP = FindFirstObjectByType<PlayerXP>();
    }

    public void UnloadItems(Shelf shelf)
    {
        if (shelf == null)
        {
            Debug.LogError("UnloadItems: Shelf is NULL");
            return;
        }

        if (containedItemData == null || containedItemData.modelPrefab == null)
        {
            Debug.LogError("UnloadItems: ItemData or itemPrefab missing");
            return;
        }

        if (emptyBoxPrefab == null)
        {
            Debug.LogError("UnloadItems: EmptyBoxPrefab not assigned");
            return;
        }

        for (int i = 0; i < itemCount; i++)
        {
            GameObject item = Instantiate(containedItemData.modelPrefab);

            bool placed = shelf.TryPlaceItem(item);

            if (!placed)
            {
                Destroy(item);
                break;
            }

            if (playerXP != null)
            {
                playerXP.AddXP(5);
            }
        }

        Instantiate(
            emptyBoxPrefab,
            transform.position,
            transform.rotation
        );

        Destroy(gameObject);
    }
    public bool HasItem(ShopItemData item)
    {
        return containedItemData == item && itemCount > 0;
    }

    public int TakeItems(int amount)
    {
        int taken = Mathf.Min(amount, itemCount);
        itemCount -= taken;

        return taken;
    }
}

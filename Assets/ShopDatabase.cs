using UnityEngine;

public class ShopDatabase : MonoBehaviour
{
    public static ShopDatabase instance;

    public ShopItemData[] allItems;

    private void Awake()
    {
        instance = this;
    }
}
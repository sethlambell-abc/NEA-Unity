using UnityEngine;

[System.Serializable]
public class BasketItem
{
    public ShopItemData itemData; 
    public int quantity;
    public BasketItem(ShopItemData data, int qty)
    {
        itemData = data; 
        quantity = qty;
    }
}

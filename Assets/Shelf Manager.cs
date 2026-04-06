using UnityEngine;
using System.Collections.Generic;

public class ShelfManager : MonoBehaviour
{
    public static ShelfManager instance;
    public List<Shelf> shelves = new List<Shelf>();

    private void Awake()
    {
        instance = this;
    }

    public Shelf FindShelfWithItem(ShopItemData item)
    {
        foreach (Shelf shelf in shelves)
        {
            if (shelf.HasItem(item))
                return shelf;
        }
        return null;
    }
}
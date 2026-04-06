using UnityEngine;

[CreateAssetMenu(fileName = "Shop Item", menuName = "Shop/Item")]
public class ShopItemData : ScriptableObject
{
    public string itemName;
    public int price;

    [Header("Prefabs")]
    public GameObject boxPrefab;
    public GameObject itemPrefab;
}
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "StoreSim/Item")] // allows item to be made in unity
public class ItemData : ScriptableObject
{
    [Header("Basic Info")] // header for cleanliness/usability (used in inspector)
    public string itemName; // name  
    public float price; // price of item
    public float weight; // how much it weighs

    [Header("Visuals")] // header for visual related aspects
    public GameObject modelPrefab; // in-game prefab for item
    public GameObject boxPrefab; 

    [Header("Stacking")] // header for stacking logic
    public bool stackable = true; // determines whether the item can be stacked or has to be singular
    public int maxStack = 99; // determines max size if the item is stackable
}




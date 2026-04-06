using UnityEngine;

public class Item 
{
    public ItemData data; 
    
    public Item(ItemData data) 
    {
        this.data = data; 
    }

    public virtual float TotalWeight => data.weight; 
}
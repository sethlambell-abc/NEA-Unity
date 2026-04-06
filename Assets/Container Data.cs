using UnityEngine;

[CreateAssetMenu(fileName ="New Container", menuName = "StoreSim/Container")]
public class ContainerData : ItemData // inherets from ItemData
{
    [Header("Container Properties")] // header for inspector
    public int capacity = 10; // determines capacity of the container
}




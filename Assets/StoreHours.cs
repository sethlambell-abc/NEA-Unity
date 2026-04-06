using UnityEngine;

public class StoreHours : MonoBehaviour
{
    [Header("Store Times")]
    public int openHour = 7;
    public int closeHour = 3;

    public bool IsStoreOpen(int currentHour)
    {
        if (currentHour >= closeHour && currentHour < openHour)
            return false;
        return true;
    }
}

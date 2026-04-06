using UnityEngine;

public class StoreButtonInteractable : Interactable
{
    [Header("Store Control")]
    public Spawning spawner;
    public DayNightCycle dayNight;
    public StoreHours storeHours;

    public override string PromptMessage
    {
        get
        {
            if (!storeHours.IsStoreOpen(dayNight.currentHour))
                return "Store closed";
            return "Press E to open / close store";
        }
    }

    public override void Interact()
    {
        if (!storeHours.IsStoreOpen(dayNight.currentHour))
        {
            Debug.Log("Store is closed due to time");
            return;
        }

        spawner.ToggleStore();
    }
}

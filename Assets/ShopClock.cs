using UnityEngine;
using TMPro;

public class ShopClock : MonoBehaviour
{
    public DayNightCycle dayNightCycle; // tracks in-game time
    public TMP_Text clockText; // where the clock time will actually show

    private int lastMinute = -1; // stores the last minute shown > updates only when minute changes, not every frame

    void Update()
    {
        UpdateClock(); // update every frame
    }
    void UpdateClock()
    {
        float time = dayNightCycle.timeOfDay; // reads current time of day

        int hours = Mathf.FloorToInt(time); // takes the integer part of the time and displays that as the hour
        int minutes = Mathf.FloorToInt((time % 1f) * 60f); // takes the fraction part of the time and displays it as the minute

        if (minutes == lastMinute)
            return; // skip if minute hasnt changed

        lastMinute = minutes; 
        clockText.text = $"{hours:00}:{minutes:00}"; // puts zeros before the time

        string separator = (Time.time % 1f < 0.5f) ? ":" : " "; // makes the colon on the clock blink
        clockText.text = $"{hours:00}{separator}{minutes:00}";
    }
}







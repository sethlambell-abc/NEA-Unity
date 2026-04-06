using UnityEngine;
using TMPro;

public class DayNightCycle : MonoBehaviour
{
    [Range(0f, 24f)]
    public float timeOfDay = 8f; // starting time of day (0–24)
    public float dayLengthInMinutes = 10; // how long a full day lasts in real minutes
    public Light sun; // the directional light acting as the sun
    public Gradient sunColor; // changes the sun's color throughout the day
    public AnimationCurve sunIntensity; // controls how bright the sun is at different times
    public TMP_Text timeText; // UI text showing the current time
    private float timeSpeed; // how fast time passes in-game
    public int currentHour; // not used here but available if needed
    public int currentMinute; // same as above

    void Start()
    {
        timeSpeed = 24f / (dayLengthInMinutes * 60f); // converts day length into a speed multiplier
    }
    void Update()
    {
        AdvanceTime(); // moves the in-game time forward
        UpdateSun(); // rotates and adjusts the sun based on time
        UpdateUI(); // updates the on-screen clock
    }

    void AdvanceTime()
    {
        timeOfDay += timeSpeed * Time.deltaTime; // increase time smoothly

        if (timeOfDay >= 24f) // wrap back to 0 after midnight
            timeOfDay = 0f;
    }

    void UpdateSun()
    {
        float sunRotation = (timeOfDay / 24f) * 360f - 90f; // convert time to sun angle
        sun.transform.rotation = Quaternion.Euler(sunRotation, 170f, 0f); // rotate the sun

        float normalizedTime = timeOfDay / 24f; // 0–1 value for gradients/curves
        sun.color = sunColor.Evaluate(normalizedTime); // set sun color
        sun.intensity = sunIntensity.Evaluate(normalizedTime); // set brightness
    }

    void UpdateUI()
    {
        if (timeText == null) return; // skip if no UI assigned

        int hours = Mathf.FloorToInt(timeOfDay); // whole hours
        int minutes = Mathf.FloorToInt((timeOfDay % 1f) * 60f); // fractional minutes

        timeText.text = $"{hours:00}:{minutes:00}"; // format as HH:MM
    }
}

using UnityEngine;
using TMPro;
using System.Collections;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance; // simple singleton so other scripts can access money easily
    public TextMeshProUGUI moneyText; // UI text that shows the player's money
    public float flashDuration = 0.3f; // how long the color flash lasts
    public Color gainColor = Color.green; // color when gaining money
    public Color spendColor = Color.red; // color when spending money
    public Color defaultColor = Color.white; // normal text color
    private int currentMoney = 100; // stored money value
    private Coroutine flashCoroutine; // keeps track of the active flash so it can be stopped

    private void Awake()
    {
        // basic singleton setup so only one MoneyManager exists
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject); // keeps money between scenes
    }

    private void Start()
    {
        LoadMoney(); // load saved money from PlayerPrefs
        UpdateMoneyUI(); // update the UI to show the correct amount
    }

    public void AddMoney(int amount)
    {
        currentMoney += amount; // increase money
        SaveMoney(); // save new amount
        UpdateMoneyUI(); // update UI
        Flash(gainColor); // flash green to show gain
    }

    public void SpendMoney(int amount)
    {
        if (currentMoney >= amount) // check if player can afford it
        {
            currentMoney -= amount; // subtract money
            SaveMoney(); // save new amount
            UpdateMoneyUI(); // update UI
            Flash(spendColor); // flash red to show spending
        }
        else
        {
            Debug.Log("Not enough money!"); // can't afford it
        }
    }

    public int GetMoney()
    {
        return currentMoney; // returns current money amount
    }

    private void Flash(Color flashColor)
    {
        if (moneyText == null)
            return;
        if (flashCoroutine != null)
            StopCoroutine(flashCoroutine); // stop any previous flash so they don't overlap
        flashCoroutine = StartCoroutine(FlashCoroutine(flashColor)); // start new flash
    }

    private IEnumerator FlashCoroutine(Color flashColor)
    {
        moneyText.color = flashColor; // start with flash color
        float elapsed = 0f;
        // fade back to default color over time
        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            moneyText.color = Color.Lerp(flashColor, defaultColor, elapsed / flashDuration);
            yield return null;
        }
        moneyText.color = defaultColor; // ensure final color is correct
    }
    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${currentMoney}"; // update the UI text
        }
    }

    private void SaveMoney()
    {
        PlayerPrefs.SetInt("Money", currentMoney); // save money to PlayerPrefs
        PlayerPrefs.Save();
    }

    private void LoadMoney()
    {
        currentMoney = PlayerPrefs.GetInt("Money", 100); // load saved money or default to 100
    }
}

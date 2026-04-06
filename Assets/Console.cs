using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DeveloperConsole : MonoBehaviour
{
    [Header("UI References")]
    public GameObject consoleUI;     
    public TMP_InputField inputField;   
    public TMP_Text outputText;        

    [Header("Spawn References")]
    public GameObject appleBoxPrefab;  
    public Transform player;           

    private bool isOpen = false;

    void Start()
    {
        if (consoleUI != null)
            consoleUI.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            ToggleConsole();
        }

        if (isOpen && Input.GetKeyDown(KeyCode.Return))
        {
            ProcessCommand(inputField.text);
            inputField.text = "";
            inputField.ActivateInputField();
        }
    }

    void ToggleConsole()
    {
        isOpen = !isOpen;

        consoleUI.SetActive(isOpen);
        inputField.text = "";

        if (isOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            inputField.ActivateInputField();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void ProcessCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return;

        string[] args = input.ToLower().Trim().Split(' ');

        switch (args[0])
        {
            case "addmoney":
                if (args.Length > 1 && int.TryParse(args[1], out int addAmount))
                {
                    MoneyManager.instance.AddMoney(addAmount);
                    LogOutput($"Added ${addAmount}");
                }
                else
                    LogOutput("Usage: addmoney <amount>");
                break;

            case "removemoney":
                if (args.Length > 1 && int.TryParse(args[1], out int removeAmount))
                {
                    MoneyManager.instance.SpendMoney(removeAmount);
                    LogOutput($"Removed ${removeAmount}");
                }
                else
                    LogOutput("Usage: removemoney <amount>");
                break;

            case "spawn":
                if (args.Length > 1)
                {
                    if (args[1] == "apple_box")
                        SpawnAppleBox();
                    else
                        LogOutput("Unknown item. Try: spawn apple_box");
                }
                else
                    LogOutput("Usage: spawn <object_name>");
                break;

            case "help":
                LogOutput("Commands: addmoney <amt>, removemoney <amt>, spawn apple_box");
                break;

            default:
                LogOutput($"Unknown command: {input}");
                break;
        }
    }

    void SpawnAppleBox()
    {
        if (appleBoxPrefab == null || player == null)
        {
            LogOutput("Missing appleBoxPrefab or player reference!");
            return;
        }

        Vector3 spawnPos = player.position + player.forward * 2f + Vector3.down * 0.1f;
        Instantiate(appleBoxPrefab, spawnPos, Quaternion.identity);
        LogOutput("Spawned an apple box!");
    }

    void LogOutput(string message)
    {
        if (outputText != null)
            outputText.text += "\n" + message;

        Debug.Log(message);
    }
}
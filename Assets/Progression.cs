using UnityEngine;
using TMPro;

public class ProgressionUI : MonoBehaviour
{
    public GameObject panel; // the UI panel that shows the progression info
    public TextMeshProUGUI levelText; // displays the player's current level
    public TextMeshProUGUI xpText; // shows current XP and required XP
    public TextMeshProUGUI unlockText; // shows what the player unlocks next
    PlayerXP playerXP; // reference to the XP system
    LevelRewards levelRewards; // reference to the rewards system

    void Start()
    {
        playerXP = Object.FindFirstObjectByType<PlayerXP>(); // find the XP script in the scene
        levelRewards = Object.FindFirstObjectByType<LevelRewards>(); // find the rewards script
        panel.SetActive(false); // hide the panel at the start
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            bool isOpen = panel.activeSelf;
            panel.SetActive(!isOpen);
            if (!isOpen)
            {
                UpdateUI();
            }
        }
    }
    void UpdateUI()
    {
        levelText.text = "Level: " + playerXP.level; // show current level
        xpText.text = $"XP: {playerXP.currentXP} / {playerXP.nextLevelXP}"; // show XP progress
        unlockText.text = "Next Unlock:\n" + levelRewards.GetNextRewardDescription(playerXP.level); // show next reward
    }
}

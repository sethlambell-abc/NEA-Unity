using UnityEngine;

[System.Serializable]
public class LevelReward
{
    public static LevelRewards instance; // not actually used here, but meant to hold a global reference
    public int level; // the level at which this reward unlocks
    public string description; // what the player gets when they reach that level
}

public class LevelRewards : MonoBehaviour
{
    public LevelReward[] rewards; // list of all rewards the player can unlock

    public string GetNextRewardDescription(int currentLevel)
    {
        // loop through all rewards and find the one for the next level
        foreach (LevelReward reward in rewards)
        {
            if (reward.level == currentLevel + 1) // if this reward matches the next level
                return reward.description; // return what the player unlocks
        }

        return "No more unlocks"; // if nothing matches, player is max level
    }
}

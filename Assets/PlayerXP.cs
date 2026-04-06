using UnityEngine;

public class PlayerXP : MonoBehaviour
{
    public static PlayerXP instance; // simple singleton so other scripts can access XP easily
    public int level = 1; // current player level
    public int currentXP = 0; // how much XP the player has right now
    public int nextLevelXP = 100; // XP needed to reach the next level

    public void AddXP(int amount)
    {
        currentXP += amount; // add XP to the total
        if (currentXP >= nextLevelXP) // check if player has enough to level up
        {
            LevelUp(); // level up if right amount reached
        }
    }

    void LevelUp()
    {
        currentXP -= nextLevelXP; // carry leftover XP into the next level
        level++; // increase level by 1
        nextLevelXP = Mathf.RoundToInt(nextLevelXP * 1.25f); // increase XP requirement for next level
        Debug.Log("Level Up! New level: " + level); // show level up in console 
    }
}


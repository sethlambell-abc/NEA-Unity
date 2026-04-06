using UnityEngine;
public class BuyableObject : Interactable 
{
    [Header("Buy Settings")]
    public int cost = 50; 
    public GameObject shelfPrefab; 

    public override void Interact() 
    {
        int currentMoney = MoneyManager.instance.GetMoney(); 

        if (currentMoney >= cost) 
        {
            MoneyManager.instance.SpendMoney(cost); 

            SpawnShelfNearPlayer(); 

            Debug.Log($"Purchased a shelf for ${cost}"); 
        }
        else
        {
            Debug.Log("Not enough money!"); 
        }
    }
    public override string PromptMessage 
    {
        get
        {
            int currentMoney = MoneyManager.instance.GetMoney(); 
            if (currentMoney >= cost)
            {
                return $"Press 'E' to buy -- (${cost})"; 
            }
            else
            {
                return $"Need ${cost} to buy..."; 
            }
        }
    }
    private void SpawnShelfNearPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning("Player not found!");
            return;
        }

        Vector3 behindPlayer = player.transform.position - player.transform.forward * 2f;

        if (Physics.Raycast(behindPlayer + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f))
        {
            behindPlayer = hit.point + Vector3.up * 0.01f; 
        }

        Quaternion rotation = Quaternion.Euler(0, player.transform.eulerAngles.y, 0);

        Instantiate(shelfPrefab, behindPlayer, rotation);
    }

}



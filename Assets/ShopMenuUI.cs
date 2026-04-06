using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class ShopMenuUI : MonoBehaviour
{
    public static ShopMenuUI Instance;

    [Header("UI References")]
    public GameObject menuRoot;
    public Transform itemsParent;
    public Button itemButtonPrefab;
    public TMP_Text basketText;
    public TMP_Text totalCostText;
    public Button buyButton;
    public Button backButton;

    [Header("Shop Settings")]
    public List<ShopItemData> shopItems;
    public Transform spawnPoint;
    public int basketLimit = 10;

    [Header("Delivery Settings")]
    public float baseDeliveryDelay = 2f;
    public float perItemDelay = 1f;

    [Header("Delivery UI")]
    public TMP_Text deliveryTimerText;
    public AudioSource deliveryAudio;


    private List<BasketItem> basket = new List<BasketItem>();
    private float deliveryTimeRemaining;
    private bool deliveryInProgress;
    
    private void Awake()
    {
        Instance = this;
        menuRoot.SetActive(false);
        PopulateMenu();
        UpdateBasketUI();
    }

    void PopulateMenu()
    {
        foreach (ShopItemData item in shopItems)
        {
            Button btn = Instantiate(itemButtonPrefab, itemsParent);
            btn.GetComponentInChildren<TMP_Text>().text =
                $"{item.itemName} - ${item.price}";

            btn.onClick.AddListener(() => AddToBasket(item));
        }
    }

    public void OpenMenu()
    {
        menuRoot.SetActive(true);
        UnlockCursor();
        UpdateBasketUI();
    }

    public void CloseMenu()
    {
        menuRoot.SetActive(false);
        LockCursor();
    }

    void AddToBasket(ShopItemData item)
    {
        if (GetBasketCount() >= basketLimit)
        {
            Debug.Log("Basket full!");
            return;
        }

        BasketItem existing = basket.Find(b => b.itemData == item);

        if (existing != null)
            existing.quantity++;
        else
            basket.Add(new BasketItem(item, 1));

        UpdateBasketUI();
    }

    public void BuyItems()
    {
        int totalCost = GetTotalCost();

        if (MoneyManager.instance.GetMoney() < totalCost)
        {
            Debug.Log("Not enough money!");
            return;
        }

        MoneyManager.instance.SpendMoney(totalCost);

        List<BasketItem> deliveryBasket = new List<BasketItem>();
        foreach (var item in basket)
        {
            deliveryBasket.Add(new BasketItem(item.itemData, item.quantity));
        }

        int totalItems = GetBasketCount();
        float totalDelay = baseDeliveryDelay + (totalItems * perItemDelay);

        deliveryTimeRemaining = totalDelay;
        deliveryInProgress = true;

        deliveryTimerText.gameObject.SetActive(true);

        StartCoroutine(DeliverItems(deliveryBasket, totalDelay));

        basket.Clear();
        UpdateBasketUI();
    }

    private IEnumerator DeliverItems(List<BasketItem> deliveryBasket, float startDelay)
    {
        // initial delivery delay (order processing)
        yield return new WaitForSecondsRealtime(startDelay);

        // spawn all ordered items
        foreach (BasketItem basketItem in deliveryBasket)
        {
            for (int i = 0; i < basketItem.quantity; i++)
            {
                Instantiate(
                    basketItem.itemData.boxPrefab,
                    spawnPoint.position,
                    spawnPoint.rotation
                );

                // delay between each delivered item
                yield return new WaitForSecondsRealtime(perItemDelay);
            }
        }

        // delivery complete
        deliveryInProgress = false;

        deliveryTimerText.text = "Delivery arrived!";
        deliveryAudio.Play();

        yield return new WaitForSecondsRealtime(1.5f);
        deliveryTimerText.gameObject.SetActive(false);
    }

    int GetBasketCount()
    {
        int count = 0;
        foreach (var item in basket)
            count += item.quantity;
        return count;
    }

    int GetTotalCost()
    {
        int total = 0;
        foreach (var item in basket)
            total += item.itemData.price * item.quantity;
        return total;
    }

    void UpdateBasketUI()
    {
        basketText.text = $"Basket: {GetBasketCount()}/{basketLimit}";
        totalCostText.text = $"Total: ${GetTotalCost()}";
        buyButton.interactable = GetBasketCount() > 0;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (!deliveryInProgress)
            return;

        deliveryTimeRemaining -= Time.unscaledDeltaTime;

        if (deliveryTimeRemaining < 0f )
            deliveryTimeRemaining = 0f;

        deliveryTimerText.text =
            $"Delivery arriving in: {deliveryTimeRemaining:F1}s";
    }

    private void FixedUpdate()
    {
        if (menuRoot.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseMenu();
        }
    }
}
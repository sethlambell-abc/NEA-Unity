using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Customer : MonoBehaviour
{
    [Header("Movement")]
    public NavMeshAgent agent;

    [Header("Order")]
    public List<CustomerOrder> shoppingList = new List<CustomerOrder>();
    private int currentItemIndex = 0;

    [Header("Targets")]
    public Transform entrancePoint;
    public Transform checkoutPoint;
    public Transform exitPoint;

    private Shelf targetShelf;
    private bool goingToCheckout = false;
    private bool hasEnteredStore = false;

    public System.Action OnCustomerLeft;
    public List<OrderTemplate> possibleOrders;
    public Spawning spawner;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Customer not on NavMesh");
            return;
        }
        agent.SetDestination(entrancePoint.position);
    }

    void Update()
    {

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            OnArrived();
        }
    }

    void CreateOrder()
    {
        shoppingList.Clear();

        int itemsToBuy = Random.Range(1, 3);

        for (int i = 0; i < itemsToBuy; i++)
        {
            OrderTemplate template =
                possibleOrders[Random.Range(0, possibleOrders.Count)];

            CustomerOrder order = new CustomerOrder();
            order.item = template.item;
            order.quantity = Random.Range(template.minAmount, template.maxAmount + 1);

            shoppingList.Add(order);
        }
    }

    void GoToNextShelf()
    {
        if (currentItemIndex >= shoppingList.Count)
        {
            goingToCheckout = true;
            agent.SetDestination(checkoutPoint.position);
            return;
        }

        CustomerOrder wantedItem = shoppingList[currentItemIndex];

        targetShelf = ShelfManager.instance.FindShelfWithItem(wantedItem.item);

        if (targetShelf == null)
        {
            currentItemIndex++;
            GoToNextShelf();
            return;
        }

        agent.SetDestination(targetShelf.transform.position);
    }

    void OnArrived()
    {
        if (!goingToCheckout && currentItemIndex == 0)
        {
            GoToNextShelf();
            return;
        }
        if (goingToCheckout)
        {
            PayAndLeave();
            return;
        }
        TakeItemsFromShelf();
    }

    void TakeItemsFromShelf()
    {
        CustomerOrder order = shoppingList[currentItemIndex];

        int taken = targetShelf.TakeItems(order.item, order.quantity);
        order.quantity -= taken;

        if (order.quantity <= 0)
            currentItemIndex++;

        GoToNextShelf();
    }

    void PayAndLeave()
    {
        int totalCost = 0;

        foreach (CustomerOrder order in shoppingList)
            totalCost += order.item.price * order.quantity;

        MoneyManager.instance.AddMoney(totalCost);

        agent.SetDestination(exitPoint.position);

        StartCoroutine(LeaveAfterDelay());
    }

    IEnumerator LeaveAfterDelay()
    {
        yield return new WaitForSeconds(5f);

        if (spawner != null)
            spawner.CustomerLeft();

        Destroy(gameObject);
    }    
}

using UnityEngine;
using System.Collections;

public class Spawning : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject customerPrefab;
    public Transform spawnPoint;

    [Header("Store Points")]
    public Transform entrancePoint;
    public Transform checkoutPoint;
    public Transform exitPoint;

    [Header("Timing")]
    public float minSpawnTime = 5f;
    public float maxSpawnTime = 10f;

    [Header("Store Control")]
    public DayNightCycle dayNight;
    public StoreHours storeHours;

    private bool storeOpen = true;

    [Header("Limits")]
    public int maxCustomersInStore = 5;

    private int currentCustomers = 0;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            CheckStoreState();

            if (storeOpen && currentCustomers < maxCustomersInStore)
            {
                SpawnCustomer();
            }

            float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(waitTime);
        }
    }

    void SpawnCustomer()
    {
        GameObject obj = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation);

        Customer customer = obj.GetComponent<Customer>();
        customer.entrancePoint = entrancePoint;
        customer.checkoutPoint = checkoutPoint;
        customer.exitPoint = exitPoint;

        currentCustomers++;
    }

    public void CustomerLeft()
    {
        currentCustomers--;
    }

    public void ToggleStore()
    {
        storeOpen = !storeOpen;
        Debug.Log(storeOpen ? "Store OPEN" : "Store CLOSED");
    }

    public bool IsStoreOpen()
    {
        return storeOpen;
    }

    void CheckStoreState()
    {
        int hour = dayNight.currentHour;
        storeOpen = storeHours.IsStoreOpen(hour);
    }
}

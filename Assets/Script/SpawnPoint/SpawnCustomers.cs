using UnityEngine;
using System.Collections;

public class SpawnCustomers : MonoBehaviour
{
    //Customer Prefabs
    [Header("Customer Prefabs")]
    public Customer[] customers;

    //Customer Destination
    [Header("Customer Destination")]
    public Transform storeEntrance;

    //Spawn Setting
    [Header("Spawn Setting")]
    public float firstSpawnDelay = 3f;
    public float spawnInterval = 10f;
    public Transform pointA;
    public Transform pointB;



    private void Start()
    {
        RestartSpawning();
    }

    public void RestartSpawning()
    {
        StopAllCoroutines();
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        yield return new WaitForSeconds(firstSpawnDelay);

        while (TimeManager.instance.currentMinutes < TimeManager.ClosingMinute)
        {
            SpawnCustomer();
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    private void SpawnCustomer()
    {
        bool fromA = Random.value < 0.5f;

        Transform start = fromA ? pointA : pointB;
        Transform exit = fromA ? pointB: pointA;

        int randomIndex = Random.Range(0, customers.Length);
        Customer customerPrefab = customers[randomIndex];

        Vector3 direction = storeEntrance.position - start.position;
        direction.y = 0f;

        Quaternion startRotation = Quaternion.LookRotation(direction);

        GameObject customerObject = PoolManager.instance.Get(customerPrefab.gameObject);
        Customer customer = customerObject.GetComponent<Customer>();

        customer.SpawnAndShop( start.position,startRotation,storeEntrance,exit);
    }
}




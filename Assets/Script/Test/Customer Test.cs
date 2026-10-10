using UnityEngine;

public class CustomerTest : MonoBehaviour
{
    public Customer customer;
    public Transform storeEntrance;
    public Transform exitDestination;

    private void Start()
    {
        customer.SpawnAndShop(customer.transform.position,customer.transform.rotation,storeEntrance,exitDestination);
    }
}

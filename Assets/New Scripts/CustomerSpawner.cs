using System.Collections;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject[] customerPrefabs;
    public Transform spawnPoint;
    public Transform exitPoint;
    public Transform[] stopLocations;
    public float spawnInterval = 5f;

    private bool[] stopOccupied;

    void Start()
    {
        stopOccupied = new bool[stopLocations.Length];
        StartCoroutine(SpawnCustomers());
    }

    IEnumerator SpawnCustomers()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            for (int i = 0; i < stopLocations.Length; i++)
            {
                if (!stopOccupied[i])
                {
                    SpawnCustomer(i);
                    break;
                }
            }
        }
    }

    void SpawnCustomer(int stopIndex)
    {
        int randomCustomer = Random.Range(0, customerPrefabs.Length);

        GameObject customer = Instantiate(
            customerPrefabs[randomCustomer],
            spawnPoint.position,
            Quaternion.identity
        );

        stopOccupied[stopIndex] = true;

        CustomerMovement movement =
            customer.GetComponent<CustomerMovement>();

        CustomerOrder customerOrder =
            customer.GetComponent<CustomerOrder>();

        if (customerOrder != null)
        {
            customerOrder.SetExitPoint(exitPoint);
        }

        movement.OnCustomerLeft += () =>
        {
            stopOccupied[stopIndex] = false;
        };

        movement.GoToStop(stopLocations[stopIndex]);
    }
}

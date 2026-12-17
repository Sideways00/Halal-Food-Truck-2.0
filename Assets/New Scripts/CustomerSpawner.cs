using UnityEngine;
using System.Collections;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Customer Setup")]
    public GameObject[] customerPrefabs;
    public Transform spawnPoint;
    public Transform exitPoint;
    public Transform[] stopLocations;

    [Header("Difficulty Settings")]
    public float spawnInterval = 5f;
    public bool[] stopOccupied;

    void Start()
    {
        stopOccupied = new bool[stopLocations.Length];

        StartCoroutine(SpawnCustomers());
    }

    IEnumerator SpawnCustomers()
    {
        while (true)
        {
            // Wait according to current difficulty
            yield return new WaitForSeconds(GetSpawnInterval());

            // Find an available customer location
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

        GameObject newCustomer = Instantiate(
            customerPrefabs[randomCustomer],
            spawnPoint.position,
            Quaternion.identity
        );

        CustomerMovement movement =
            newCustomer.GetComponent<CustomerMovement>();

        CustomerOrder order =
            newCustomer.GetComponent<CustomerOrder>();

        if (movement == null)
        {
            Debug.LogError("Customer prefab is missing CustomerMovement!");
            Destroy(newCustomer);
            return;
        }

        if (order != null)
        {
            order.SetExitPoint(exitPoint);
        }

        stopOccupied[stopIndex] = true;

        int occupiedIndex = stopIndex;

        movement.OnCustomerLeft += () =>
        {
            stopOccupied[occupiedIndex] = false;
        };

        movement.GoToStop(stopLocations[stopIndex]);
    }

    float GetSpawnInterval()
    {
        if (GameManager.Instance == null)
            return spawnInterval;

        int served = GameManager.Instance.CustomersServedCount;

        if (served >= 15)
            return 2f;

        if (served >= 10)
            return 3f;

        if (served >= 5)
            return 4f;

        return 5f;
    }
}

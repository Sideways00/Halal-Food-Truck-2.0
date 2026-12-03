using UnityEngine;

public class IngredientSpawner2D : MonoBehaviour
{
    [Header("Food Settings")]
    public GameObject foodPrefab;
    public Transform spawnPoint;

    public void SpawnFood()
    {
        if (foodPrefab == null)
        {
            Debug.LogWarning("Food prefab is missing!");
            return;
        }

        Vector3 position = spawnPoint != null
            ? spawnPoint.position
            : Vector3.zero;

        Instantiate(foodPrefab, position, Quaternion.identity);
    }
}

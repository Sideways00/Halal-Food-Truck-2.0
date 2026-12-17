using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class CustomerOrder : MonoBehaviour
{
    [Header("Order Display")]
    public TMP_Text orderText;
    public float leaveDelay = 2f;

    [Header("Customer Movement")]
    private CustomerMovement movement;
    private Transform exitPoint;

    [Header("Order Information")]
    private List<string> remainingMeals = new List<string>();

    private bool orderReady = false;
    private bool orderCompleted = false;

    private string[] availableMeals =
    {
        "Chicken over White Rice",
        "Chicken over Yellow Rice",
        "Lamb over White Rice",
        "Lamb over Yellow Rice",
        "Salad"
    };

    void Start()
    {
        movement = GetComponent<CustomerMovement>();
        GenerateOrder();
    }

    // Allows CustomerSpawner to assign the exit location
    public void SetExitPoint(Transform point)
    {
        exitPoint = point;
    }

    // Generate a random order of one or two meals
    void GenerateOrder()
    {
        remainingMeals.Clear();

        int numberOfMeals = Random.Range(1, 3);

        List<string> possibleMeals =
            new List<string>(availableMeals);

        for (int i = 0; i < numberOfMeals; i++)
        {
            int randomIndex = Random.Range(0, possibleMeals.Count);

            remainingMeals.Add(possibleMeals[randomIndex]);
            possibleMeals.RemoveAt(randomIndex);
        }

        orderReady = true;
        UpdateOrderDisplay();
    }

    // Check and accept a delivered meal
    public bool TryAcceptMeal(string mealID, GameObject deliveredFood = null)
    {
        if (!orderReady || orderCompleted)
            return false;

        // Reject incorrect meals
        if (!remainingMeals.Contains(mealID))
        {
            Debug.Log("Incorrect meal delivered: " + mealID);

            if (deliveredFood != null)
                Destroy(deliveredFood);

            return false;
        }

        // Remove the correctly delivered meal
        remainingMeals.Remove(mealID);

        if (deliveredFood != null)
            Destroy(deliveredFood);

        Debug.Log("Correct meal delivered: " + mealID);

        // Award money for the delivered meal
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMoneyForMeal(mealID);
        }
        else
        {
            Debug.LogWarning("GameManager instance not found!");
        }

        UpdateOrderDisplay();

        // Check whether the entire order is complete
        if (remainingMeals.Count == 0)
        {
            CompleteOrder();
        }

        return true;
    }

    // Complete the customer's order
    void CompleteOrder()
    {
        if (orderCompleted)
            return;

        orderCompleted = true;

        Debug.Log("Customer order completed!");

        // Count one customer served
        if (GameManager.Instance != null)
        {
            GameManager.Instance.CustomerServed();
        }

        StartCoroutine(LeaveAfterDelay());
    }

    // Update the order above the customer's head
    void UpdateOrderDisplay()
    {
        if (orderText == null)
            return;

        if (remainingMeals.Count == 0)
        {
            orderText.text = "Order Complete!";
            return;
        }

        orderText.text = "Order:\n";

        foreach (string meal in remainingMeals)
        {
            orderText.text += meal + "\n";
        }
    }

    // Send the customer away after their order is completed
    IEnumerator LeaveAfterDelay()
    {
        yield return new WaitForSeconds(leaveDelay);

        if (movement != null && exitPoint != null)
        {
            movement.LeaveCustomer(exitPoint.position);
        }
        else
        {
            Debug.LogWarning(
                "CustomerMovement or Exit Point is missing!"
            );
        }
    }
}


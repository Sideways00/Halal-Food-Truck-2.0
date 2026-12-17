using UnityEngine;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;

public class CustomerOrder : MonoBehaviour
{
    public TMP_Text orderText;
    public float leaveDelay = 2f;

    private CustomerMovement movement;
    private Transform exitPoint;

    public List<string> remainingMeals = new List<string>();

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

    void Awake()
    {
        movement = GetComponent<CustomerMovement>();
    }

    void OnEnable()
    {
        if (movement != null)
            movement.OnReachedStop += GenerateOrder;
    }

    void OnDisable()
    {
        if (movement != null)
            movement.OnReachedStop -= GenerateOrder;
    }

    public void SetExitPoint(Transform point)
    {
        exitPoint = point;
    }

    void GenerateOrder()
    {
        remainingMeals.Clear();
        orderCompleted = false;

        List<string> choices = new List<string>(availableMeals);

        int orderSize = UnityEngine.Random.Range(1, 3);

        for (int i = 0; i < orderSize; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, choices.Count);

            remainingMeals.Add(choices[randomIndex]);
            choices.RemoveAt(randomIndex);
        }

        orderReady = true;
        UpdateOrderDisplay();

        Debug.Log("Customer ordered: " +
            string.Join(", ", remainingMeals));
    }

    public bool TryAcceptMeal(string mealID, GameObject deliveredMeal)
    {
        if (!orderReady || orderCompleted)
            return false;

        // Check if the delivered meal is incorrect
        if (!remainingMeals.Contains(mealID))
        {
            Debug.Log("Wrong meal: " + mealID);

            // Destroy the incorrectly delivered meal
            if (deliveredMeal != null)
            {
                Destroy(deliveredMeal);
            }

            return false;
        }

        // Correct meal delivery
        remainingMeals.Remove(mealID);

        Debug.Log("Meal accepted: " + mealID);

        UpdateOrderDisplay();

        // Check if the entire order is complete
        if (remainingMeals.Count == 0)
        {
            orderCompleted = true;
            orderReady = false;

            StartCoroutine(LeaveAfterDelay());
        }

        return true;
    }

    void UpdateOrderDisplay()
    {
        if (orderText == null) return;

        if (remainingMeals.Count == 0)
        {
            orderText.text = "Order Complete!";
        }
        else
        {
            orderText.text = "Order:\n" +
                string.Join("\n", remainingMeals);
        }
    }

    IEnumerator LeaveAfterDelay()
    {
        yield return new WaitForSeconds(leaveDelay);

        if (exitPoint != null && movement != null)
        {
            movement.LeaveCustomer(exitPoint.position);
        }
        else
        {
            Debug.LogWarning("Customer exit point is missing!");
        }
    }
}


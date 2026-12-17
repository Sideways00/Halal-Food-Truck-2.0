using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Money Settings")]
    public int startingMoney = 0;
    private int totalMoney;

    [Header("Customer Settings")]
    private int customersServed = 0;

    public int CustomersServedCount => customersServed;

    [Header("UI References")]
    public TMP_Text moneyText;
    public TMP_Text customersServedText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        totalMoney = startingMoney;
        UpdateUI();
    }

    public void AddMoneyForMeal(string mealID)
    {
        int price = 0;

        switch (mealID)
        {
            case "Lamb over White Rice":
            case "Lamb over Yellow Rice":
            case "Chicken over White Rice":
            case "Chick over Yellow Rice":
                price = 10;
                break;

            case "Salad":
                price = 5;
                break;

            default:
                Debug.LogWarning("Unknown meal ID: " + mealID);
                return;
        }

        totalMoney += price;
        Debug.Log("Earned $" + price + " from " + mealID);

        UpdateUI();
    }

    public void CustomerServed()
    {
        customersServed++;

        Debug.Log("Customers served: " + customersServed);

        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = "$" + totalMoney;

        if (customersServedText != null)
            customersServedText.text =
                "Customers Served: " + customersServed;
    }
}
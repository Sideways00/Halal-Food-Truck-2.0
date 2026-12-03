using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class FoodRecipe
{
    public string recipeName;
    public string[] requiredIngredients;
    public GameObject completedMealPrefab;
}

public class FoodAssembly2D : MonoBehaviour
{
    public FoodRecipe[] recipes;

    private List<Ingredient2D> ingredients =
        new List<Ingredient2D>();

    private bool isCombining = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ingredient2D ingredient =
            other.GetComponentInParent<Ingredient2D>();

        if (ingredient == null) return;

        if (!ingredients.Contains(ingredient))
        {
            ingredients.Add(ingredient);

            Debug.Log("Detected ingredient: " +
                      ingredient.ingredientID);

            TryCombine();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Ingredient2D ingredient =
            other.GetComponentInParent<Ingredient2D>();

        if (ingredient != null)
        {
            ingredients.Remove(ingredient);
        }
    }

    public void TryCombine()
    {
        if (isCombining) return;

        ingredients.RemoveAll(item => item == null);

        Debug.Log("Checking recipes. Ingredient count: " +
                  ingredients.Count);

        foreach (FoodRecipe recipe in recipes)
        {
            if (MatchesRecipe(recipe))
            {
                MakeMeal(recipe);
                return;
            }
        }
    }

    private bool MatchesRecipe(FoodRecipe recipe)
    {
        if (ingredients.Count !=
            recipe.requiredIngredients.Length)
            return false;

        List<string> remaining =
            new List<string>(recipe.requiredIngredients);

        foreach (Ingredient2D ingredient in ingredients)
        {
            int index = remaining.IndexOf(
                ingredient.ingredientID);

            if (index == -1)
                return false;

            remaining.RemoveAt(index);
        }

        return remaining.Count == 0;
    }

    private void MakeMeal(FoodRecipe recipe)
    {
        isCombining = true;

        Debug.Log("Recipe completed: " + recipe.recipeName);

        foreach (Ingredient2D ingredient in ingredients)
        {
            if (ingredient != null)
                Destroy(ingredient.gameObject);
        }

        ingredients.Clear();

        if (recipe.completedMealPrefab != null)
        {
            Instantiate(
                recipe.completedMealPrefab,
                transform.position,
                Quaternion.identity
            );
        }
        else
        {
            Debug.LogWarning(
                "Missing completed meal prefab: " +
                recipe.recipeName);
        }

        isCombining = false;
    }
}

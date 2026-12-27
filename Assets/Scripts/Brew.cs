using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Brew : MonoBehaviour
{
    private Ingredient[] ingredients = new Ingredient[2];

    private void AddIngredient(Ingredient ingredient)
    {
        if (ingredients[0] == null)
        {
            ingredients[0] = ingredient;
        }
        else if (ingredients[1] == null)
        {
            ingredients[1] = ingredient;
        }
        else
        {
            Debug.LogWarning("Both ingredient slots are already filled.");
        }
    }

    private void RemoveIngredient(Ingredient ingredient)
    {
        if (ingredients[0] == ingredient)
        {
            ingredients[0] = null;
        }
        else if (ingredients[1] == ingredient)
        {
            ingredients[1] = null;
        }
        else
        {
            Debug.LogWarning("Ingredient not found in the brew.");
        }
    }

    private void BrewPotion()
    {
        if (ingredients[0] != null && ingredients[1] != null)
        {
            Debug.Log($"Brewing potion with {ingredients[0].name} and {ingredients[1].name}.");
            // Implement potion brewing logic here
        }
        else
        {
            Debug.LogWarning("Cannot brew potion. Both ingredient slots must be filled.");
        }
    }

    private void ClearIngredients()
    {
        ingredients[0] = null;
        ingredients[1] = null;
    }
}

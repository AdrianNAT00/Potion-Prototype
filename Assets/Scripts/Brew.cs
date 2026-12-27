using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Brew : MonoBehaviour
{
    [SerializeField] private ScriptableObject potionRecipeList;

    [SerializeField] private List<GameObject> potions;

    private Ingredient[] ingredients = new Ingredient[2];

    private void Awake()
    {
        potionRecipeList = Resources.Load<ScriptableObject>("RecipeList");
        if (potionRecipeList is not PotionRecipeList recipeList)
        {
            Debug.LogError("Invalid potion recipe list assigned.");
        }
    }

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
            string potionID = (potionRecipeList as PotionRecipeList)?.GetPotionIDByIndex(ingredients[0].id, ingredients[1].id);
            if (!string.IsNullOrEmpty(potionID))
            {
                foreach (GameObject potion in potions)
                {
                    Potion potionComponent = potion.GetComponent<Potion>();
                    if (potionComponent != null && potionComponent.id == potionID)
                    {
                        Instantiate(potion, transform.position, Quaternion.identity);
                        Debug.Log($"Brewed potion: {potionComponent.potionName}");
                        ClearIngredients();
                        return;
                    }
                }
            }
            else
            {
                Debug.LogWarning("No valid potion recipe found for the selected ingredients.");
            }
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

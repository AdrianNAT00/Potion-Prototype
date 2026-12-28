using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Brew : MonoBehaviour
{
    // Reference to the ScriptableObject that contains the potion recipes
    [SerializeField] private ScriptableObject potionRecipeList;

    [SerializeField] private UI ui;

    // List of potion prefabs that can be instantiated when brewing
    [SerializeField] private List<GameObject> potions;

    // Array of Ingredient structs to hold the two ingredients for brewing
    private Inventory.Ingredient[] ingredients = new Inventory.Ingredient[2];

    private void Awake()
    {
        potionRecipeList = Resources.Load<ScriptableObject>("RecipeList");
        if (potionRecipeList is not PotionRecipeList recipeList)
        {
            Debug.LogError("Invalid potion recipe list assigned.");
        }
    }

    public void AddIngredient(Inventory.Ingredient ingredient)
    {
        // Check if the ingredient is already in the array
        for (int i = 0; i < ingredients.Length; i++)
        {
            if (ingredients[i].id == ingredient.id && ingredients[i].amount > 0)
            {
                Debug.LogWarning($"Ingredient {ingredient.name} is already added.");
                ui.UpdateBrewUI(ingredients);
                return;
            }
        }
        // Add the ingredient to the first empty slot
        for (int i = 0; i < ingredients.Length; i++)
        {
            if (ingredients[i].amount == 0)
            {
                ingredients[i] = ingredient;
                Debug.Log($"Added ingredient: {ingredient.name}");
                ui.UpdateBrewUI(ingredients);
                return;
            }
        }
        Debug.LogWarning("Cannot add more than two ingredients.");
    }

    public void BrewPotion()
    {
        // Check if both ingredient slots are filled
        if (ingredients[0].amount == 0 || ingredients[1].amount == 0)
        {
            Debug.LogWarning("Please add two ingredients before brewing.");
            return;
        }
        if (potionRecipeList is PotionRecipeList recipeList)
        {
            // Check if the combination of ingredients matches a recipe in the ScriptableObject
            string potionID = recipeList.GetPotionIDByIndex(ingredients[0].id, ingredients[1].id);
            if (!string.IsNullOrEmpty(potionID))
            {
                GameObject potionPrefab = potions.Find(p => p.GetComponent<Potion>().id == potionID);
                if (potionPrefab != null)
                {
                    // Add the potion to the inventory
                    Inventory inventory = FindAnyObjectByType<Inventory>();
                    inventory.AddPotion(potionPrefab.name, potionID, potionPrefab);
                    Debug.Log($"Brewed potion: {potionPrefab.name}");
                }
                else
                {
                    Debug.LogError($"Potion prefab not found for ID: {potionID}");
                }
            }
            else
            {
                Debug.LogWarning("No valid potion recipe found for the selected ingredients.");
            }
        }
        else
        {
            Debug.LogError("Invalid potion recipe list assigned.");
        }
        // Clear the ingredients after brewing
        ClearIngredients();
    }

    //Method to clear the ingredients after brewing
    public void ClearIngredients()
    {
        ingredients[0] = new Inventory.Ingredient();
        ingredients[1] = new Inventory.Ingredient();
        ui.UpdateBrewUI(ingredients);
    }

    //Method to remove the last added ingredient from the brew
    public void RemoveIngredient()
    {
        for (int i = ingredients.Length - 1; i >= 0; i--)
        {
            if (ingredients[i].amount > 0)
            {
                Debug.Log($"Removed ingredient: {ingredients[i].name}");
                ingredients[i] = new Inventory.Ingredient();
                ui.UpdateBrewUI(ingredients);
                return;
            }
        }
    }
}

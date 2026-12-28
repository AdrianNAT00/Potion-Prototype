using System;
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI inventoryDisplay;
    [SerializeField] private TMPro.TextMeshProUGUI brewDisplay;

    //Method to update the inventory UI
    public void UpdateInventoryUI(Inventory.Ingredient[] ingredients, Inventory.Potion[] potions)
    {
        string displayText = "Ingredients:\n";
        foreach (var ingredient in ingredients)
        {
            if (ingredient.amount > 0)
            {
                displayText += $"{ingredient.name} x{ingredient.amount}\n";
            }
        }
        displayText += "\nPotions:\n";
        foreach (var potion in potions)
        {
            if (potion.amount > 0)
            {
                displayText += $"{potion.potionName} x{potion.amount}\n";
            }
        }
        inventoryDisplay.text = displayText;
    }

    //Method to update the brew UI
    public void UpdateBrewUI(Inventory.Ingredient[] ingredients)
    {
        string displayText = "Brewing:\n";
        foreach (var ingredient in ingredients)
        {
            if (ingredient.amount > 0)
            {
                displayText += $"{ingredient.name} x{ingredient.amount}\n";
            }
        }
        brewDisplay.text = displayText;
    }
}

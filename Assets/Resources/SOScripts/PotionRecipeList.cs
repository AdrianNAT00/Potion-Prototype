using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PotionRecipeList", menuName = "Scriptable Objects/PotionRecipeList")]
public class PotionRecipeList : ScriptableObject
{
    // List of potion recipes that can be created by combining ingredients
    [SerializeField] private List<string> potionID;

    // Method to get the potion ID by combining two ingredient IDs
    public string GetPotionIDByIndex(int ingredient1, int ingredient2)
    {
        // Connecting the two ingredient IDs in both ways to account for different orderings
        string key1 = $"{ingredient1}{ingredient2}";
        string key2 = $"{ingredient2}{ingredient1}";

        foreach (string potion in potionID)
        {
            if (potion.Contains(key1) || potion.Contains(key2))
            {
                return potion;
            }
        }

        Debug.LogError($"No potion recipe found for ingredients: {ingredient1} and {ingredient2}");
        return string.Empty;
    }
}

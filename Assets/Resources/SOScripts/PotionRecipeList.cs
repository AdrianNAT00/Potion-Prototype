using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PotionRecipeList", menuName = "Scriptable Objects/PotionRecipeList")]
public class PotionRecipeList : ScriptableObject
{
    [SerializeField] private List<string> potionID;

    public string GetPotionIDByIndex(int ingredient1, int ingredient2)
    {
        // Connect the two ingredient IDs as a string key. If the string key contains the same ingredient IDs in any order, return the corresponding potion ID.
        string key1 = $"{ingredient1}-{ingredient2}";
        string key2 = $"{ingredient2}-{ingredient1}";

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

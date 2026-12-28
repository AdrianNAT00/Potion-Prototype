using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PotionIngredientList", menuName = "Scriptable Objects/PotionIngredientList")]
public class PotionIngredientList : ScriptableObject
{
    //List of ingredient names that can be used in potions
    [SerializeField] private List<string> ingredientNames;

    //Method to get the ingredient name by its ID
    public string GetIngredientNameById(int id)
    {
        if (id >= 0 && id < ingredientNames.Count)
        {
            return ingredientNames[id];
        }
        else
        {
            Debug.LogError($"Invalid ingredient ID: {id}");
            return string.Empty;
        }
    }
}

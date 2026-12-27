using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PotionIngredientList", menuName = "Scriptable Objects/PotionIngredientList")]
public class PotionIngredientList : ScriptableObject
{
    [SerializeField] private List<string> ingredientNames;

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

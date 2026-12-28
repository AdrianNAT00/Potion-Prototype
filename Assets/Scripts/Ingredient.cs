using UnityEngine;

public class Ingredient : MonoBehaviour
{
    // ScriptableObject reference to the PotionIngredientList
    [SerializeField] private ScriptableObject ingredientList;

    // Unique ID for the ingredient
    public int id;

    // Name of the ingredient
    [SerializeField] private string ingredientName;

    private void Awake()
    {
        // Load the ScriptableObject from the Resources folder
        ingredientList = Resources.Load<ScriptableObject>("IngredientList");

        // Get the ingredient name from the ScriptableObject using the ID
        if (ingredientList is PotionIngredientList potionIngredientList)
        {
            ingredientName = potionIngredientList.GetIngredientNameById(id);
        }
        else
        {
            Debug.LogError("Invalid ingredient list assigned.");
        }
    }
}

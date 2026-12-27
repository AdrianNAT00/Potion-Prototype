using UnityEngine;

public class Ingredient : MonoBehaviour
{
    [SerializeField] private ScriptableObject ingredientList;

    [SerializeField] private int id;

    [SerializeField] private string ingredientName;

    private void Awake()
    {
        ingredientList = Resources.Load<ScriptableObject>("IngredientList");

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

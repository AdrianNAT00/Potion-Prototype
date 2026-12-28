using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private UI ui;
    [SerializeField] private Brew brew;

    // Array of ingredient prefabs that can be instantiated when adding ingredients to the inventory
    [SerializeField] private GameObject[] ingredientPrefabs = new GameObject[5];

    //Struct to hold the ingredient and potion data, to be able to hold amounts and names in a single array
    public struct Ingredient
    {
        public int id;
        public string name;
        public int amount;
        public GameObject prefab;
    }
    public struct Potion
    {
        public string potionName;
        public string id;
        public int amount;
        public GameObject prefab;
    }

    // Arrays to hold the ingredients and potions in the inventory
    private Ingredient[] ingredients = new Ingredient[5];
    private Potion[] potions = new Potion[5];

    private void Start()
    {
        ui.UpdateInventoryUI(ingredients, potions);
    }

    //Method to add ingredient to the inventory
    public void AddIngredient(int id)
    {
        // Check if the ingredient is already in the inventory
        for (int i = 0; i < ingredients.Length; i++)
        {
            if (ingredients[i].id == id && ingredients[i].amount > 0)
            {
                //Add one to the amount of the ingredient if it is already in the inventory
                ingredients[i].amount++;
                ui.UpdateInventoryUI(ingredients, potions);
                return;
            }
        }
        // If the ingredient is not found, add it to the empty slot corresponding to its ID
        if (id >= 0 && id < ingredients.Length)
        {
            ingredients[id].id = id;
            ingredients[id].name = ingredientPrefabs[id].name;
            ingredients[id].amount = 1;
            ingredients[id].prefab = ingredientPrefabs[id];
        }
        else
        {
            Debug.LogError($"Invalid ingredient ID: {id}");
        }
        ui.UpdateInventoryUI(ingredients, potions);
    }

    // Method to add a potion to the inventory
    public void AddPotion(string potionName, string id, GameObject prefab)
    {
        for (int i = 0; i < potions.Length; i++)
        {
            if (potions[i].id == id)
            {
                potions[i].amount++;
                ui.UpdateInventoryUI(ingredients, potions);
                return;
            }
        }
        // If the potion is not found, add it to the empty slot corresponding to its ID
        for (int i = 0; i < potions.Length; i++)
        {
            if (string.IsNullOrEmpty(potions[i].id))
            {
                potions[i].potionName = potionName;
                potions[i].id = id;
                potions[i].amount = 1;
                potions[i].prefab = prefab;
                ui.UpdateInventoryUI(ingredients, potions);
                return;
            }
        }
        Debug.LogError($"No empty slot available to add potion: {potionName} with ID: {id}");
        
    }

    // Method to remove an ingredient from the inventory
    public void RemoveIngredient(int id)
    {
        for (int i = 0; i < ingredients.Length; i++)
        {
            if (ingredients[i].id == id && ingredients[i].amount > 0)
            {
                ingredients[i].amount--;
                if (ingredients[i].amount <= 0)
                {
                    ingredients[i] = new Ingredient(); 
                }
                ui.UpdateInventoryUI(ingredients, potions);
                return;
            }
        }
        Debug.LogWarning($"Ingredient with ID {id} not found in inventory.");
    }

    //Method to add an ingredient to brew
    public void IngredientToBrew(int id)
    {
        if(brew != null)
        {
            for (int i = 0; i < ingredients.Length; i++)
            {
                if (ingredients[i].id == id && ingredients[i].amount > 0)
                {
                    // Add the ingredient to the brew and remove it from the inventory
                    brew.AddIngredient(ingredients[i]);
                    RemoveIngredient(id);
                    ui.UpdateInventoryUI(ingredients, potions);
                    return;
                }
            }
            Debug.LogWarning($"Ingredient with ID {id} not found or has zero amount in inventory.");
        }
        else
        {
            Debug.LogError("Brew component is not assigned.");
        }
    }
}

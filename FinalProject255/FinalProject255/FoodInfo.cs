using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace FinalProject255
{
    //NOTE: comments are heavy in this class file because everything in the project relies on or uses this file to store and manage the order as well as save it to a json file for later viewing
    public class FoodInfo
    {
        public string BreadName { get; set; }
        public string BreadDescription { get; set; }
        public string Breadimage { get; set; }
        public string BreadPrice { get; set; }
        public string BreadCalories { get; set; }
        public string IngName { get; set; }
        public string Ingimage { get; set; }
        public string IngPrice { get; set; }
        public string IngCalories { get; set; }
        public string SidesName { get; set; }
        public string SidesDescription { get; set; }
        public string SidesImage { get; set; }
        public string SidesPrice { get; set; }
        public string SidesCalories { get; set; }
        public string DessertName { get; set; }
        public string DessertDescription { get; set; }
        public string DessertImage { get; set; }
        public string DessertPrice { get; set; }
        public string DessertCalories { get; set; }
        public string DrinksName { get; set; }
        public string DrinksDescription { get; set; }
        public string DrinksImage { get; set; }
        public string DrinksPrice { get; set; }
        public string DrinksCalories { get; set; }

    }

    // Maintains the selected items and calculated totals for the current order.
    public static class OrderSummary
    {
        public static FoodInfo? SelectedBread { get; private set; }
        public static FoodInfo? SelectedSide { get; private set; }
        public static FoodInfo? SelectedDessert { get; private set; }
        public static FoodInfo? SelectedDrink { get; private set; }
        public static List<FoodInfo> SelectedIngredients { get; } = new List<FoodInfo>();
        public static decimal PriceTotal { get; private set; }
        public static int CaloriesTotal { get; private set; }
        public static void SetBread(FoodInfo bread)
        {
            SelectedBread = bread;
            RecalculateTotals();
        }
        //Resets the order when completed.
        public static void Reset()
        {
            SelectedBread = null;
            SelectedSide = null;
            SelectedDessert = null;
            SelectedDrink = null;
            SelectedIngredients.Clear();
            RecalculateTotals();
        }

        // Serializes the completed order to json.
        public static async Task<string> SaveToJsonAsync()
        {
            var order = new
            {
                Bread = SelectedBread?.BreadName,
                Ingredients = SelectedIngredients.Select(ingredient => ingredient.IngName).ToList(),
                Side = SelectedSide?.SidesName,
                Dessert = SelectedDessert?.DessertName,
                Drink = SelectedDrink?.DrinksName,
                PriceTotal,
                CaloriesTotal
            };
            //order is added to make each order unique with a timestamp in the filename to avoid overwriting previous orders then writes the order.
            var fileName = $"order-{DateTime.Now:yyyyMMdd-HHmmssfff}.json";
            var filePath = Path.Combine(FileSystem.Current.AppDataDirectory, fileName);
            var json = JsonSerializer.Serialize(order, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(filePath, json);
            return filePath;
        }

        public static void SetDrink(FoodInfo drink)
        {
            SelectedDrink = drink;
            RecalculateTotals();
        }

        public static void SetSide(FoodInfo side)
        {
            SelectedSide = side;
            RecalculateTotals();
        }


        public static void SetDessert(FoodInfo dessert)
        {
            SelectedDessert = dessert;
            RecalculateTotals();
        }

        //checks for additions or removal of ingredients and updates the total for such.
        public static void SetIngredient(FoodInfo ingredient, bool isSelected)
        {
            if (isSelected && !SelectedIngredients.Contains(ingredient))
            {
                SelectedIngredients.Add(ingredient);
            }
            else if (!isSelected)
            {
                SelectedIngredients.Remove(ingredient);
            }

            RecalculateTotals();
        }

        // Calculates the total price and calories based on the selected items.
        private static void RecalculateTotals()
        {
            PriceTotal = GetPrice(SelectedBread?.BreadPrice)
                + GetPrice(SelectedSide?.SidesPrice)
                + GetPrice(SelectedDessert?.DessertPrice)
                + GetPrice(SelectedDrink?.DrinksPrice);
            CaloriesTotal = GetCalories(SelectedBread?.BreadCalories)
                + GetCalories(SelectedSide?.SidesCalories)
                + GetCalories(SelectedDessert?.DessertCalories)
                + GetCalories(SelectedDrink?.DrinksCalories);

            foreach (var ingredient in SelectedIngredients)
            {
                PriceTotal += GetPrice(ingredient.IngPrice);
                CaloriesTotal += GetCalories(ingredient.IngCalories);
            }
        }

        // Converts a formatted price string into a decimal value for a total money calculation.
        private static decimal GetPrice(string? price)
        {
            decimal.TryParse(price?.TrimStart('$'), out var result);
            return result;
        }

        // Converts a calorie string into an integer value for the total calorie calculation.
        private static int GetCalories(string? calories)
        {
            int.TryParse(calories, out var result);
            return result;
        }
    }
}

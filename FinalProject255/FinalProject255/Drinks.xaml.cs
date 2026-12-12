namespace FinalProject255;

public partial class Drinks : ContentPage
{
    private readonly List<FoodInfo> DrinksList = new List<FoodInfo>();

    public Drinks()
    {
        InitializeComponent();

        DrinksList.Add(new FoodInfo { DrinksName = "Water", DrinksDescription = "I guess?", DrinksImage = "https://imgs.search.brave.com/-bUGED3pNZibApa0pd9aEzuHH7UwCaKzCK2xcsDObFk/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5pc3RvY2twaG90/by5jb20vaWQvNDg1/Njg1MDQ2L3Bob3Rv/L2dsYXNzLW9mLXdh/dGVyLmpwZz9zPTYx/Mng2MTImdz0wJms9/MjAmYz1JaG5CSlZ4/Y0RrUl9JZ2sxd0lh/RllWaEc4RVdUdHJ4/d1hZQ2xoT1Q3Z09z/PQ", DrinksPrice = "$0.00", DrinksCalories = "0" });
        DrinksList.Add(new FoodInfo { DrinksName = "Soda", DrinksDescription = "Pretty good but dont be suprised if your stomach doesnt work the best in 10 years", DrinksImage = "https://imgs.search.brave.com/SPY0ewxHgiw3339LPjSr9wslyZ3GF1WZ_Mvn19soefg/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5pc3RvY2twaG90/by5jb20vaWQvMTU1/MjQ2OTg5L3Bob3Rv/L2dsYXNzLW9mLXNv/ZGEtd2l0aC1pY2Ut/Y3ViZXMuanBnP3M9/NjEyeDYxMiZ3PTAm/az0yMCZjPUs4RzBO/SkpZcGEzMnNoRkdh/UF8xM1FhRUlLa2I3/a0tkTDBpdlhMSmNw/Rmc9", DrinksPrice = "$1.49", DrinksCalories = "150" });
        DrinksList.Add(new FoodInfo { DrinksName = "Lemmonade", DrinksDescription = "Probably lemmonade", DrinksImage = "https://imgs.search.brave.com/LHkGnZcV4pP1Km9KcW_CeY2iE_tO396PZ3nU7ud0Njg/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly90NC5m/dGNkbi5uZXQvanBn/LzE1LzU2LzcwLzQ5/LzM2MF9GXzE1NTY3/MDQ5OTBfWjJxdFBI/ZU1IRGRnc0xlWGNP/M0IwRm9Qb3R5RDJ5/VEQuanBn", DrinksPrice = "$1.99", DrinksCalories = "120" });
        DrinksPicker.ItemsSource = DrinksList;
    }

    private void DrinksPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        var selectedDrink = DrinksPicker.SelectedIndex;
        if (selectedDrink < 0)
        {
            return;
        }

        DrinksImage.Source = DrinksList[selectedDrink].DrinksImage;
        DrinksDescription.Text = DrinksList[selectedDrink].DrinksDescription;
        DrinksPrice.Text = $"Price: {DrinksList[selectedDrink].DrinksPrice}";
        DrinksCalories.Text = $"Calories: {DrinksList[selectedDrink].DrinksCalories}";
        OrderSummary.SetDrink(DrinksList[selectedDrink]);
    }

    private async void ViewCheckout_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(Checkout));
    }
}
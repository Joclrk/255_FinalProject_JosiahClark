namespace FinalProject255;

public partial class Checkout : ContentPage
{
    // Displays the final order summary.
    public Checkout()
    {
        InitializeComponent();
        var ingredients = OrderSummary.SelectedIngredients.Count == 0
            ? "None"
            : string.Join(", ", OrderSummary.SelectedIngredients.Select(ingredient => ingredient.IngName));

        BreadValueLabel.Text = OrderSummary.SelectedBread?.BreadName ?? "None";
        IngredientsValueLabel.Text = ingredients;
        SideValueLabel.Text = OrderSummary.SelectedSide?.SidesName ?? "None";
        DessertValueLabel.Text = OrderSummary.SelectedDessert?.DessertName ?? "None";
        DrinkValueLabel.Text = OrderSummary.SelectedDrink?.DrinksName ?? "None";
        PriceTotalValueLabel.Text = OrderSummary.PriceTotal.ToString("C");
        CaloriesTotalValueLabel.Text = OrderSummary.CaloriesTotal.ToString();
    }

    // Saves the completed order, clears the current order, and starts a new order.
    private async void CompleteOrder_Clicked(object sender, EventArgs e)
    {
        //Similar to mainpage is used to make more apperent to the user what happpened and that the order is done and reset.
        DisplayAlert("Order Complete", "Will now redirect to starting page for new order. Check Json file for finished order!", "OK");
        await OrderSummary.SaveToJsonAsync();
        OrderSummary.Reset();
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}
using static System.Net.Mime.MediaTypeNames;

namespace FinalProject255
{
    public partial class MainPage : ContentPage
    {
        List<FoodInfo> BreadList = new List<FoodInfo>();

        public List<FoodInfo> IngredientList { get; } = new List<FoodInfo>();

        // Creates the main page and loads the bread and ingredient choices for picker and checkboxes.
        public MainPage()
        {
            InitializeComponent();
            BreadList.Add(new FoodInfo { BreadName = "White", Breadimage = "https://imgs.search.brave.com/XyJVz9FjT7LwsMIQCLlTNdMGFmyzof00tVK2O1OTtHg/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5pc3RvY2twaG90/by5jb20vaWQvMTkx/NzQ3NzU3Ni9waG90/by9zbGljZWQtYnJl/YWQtaXNvbGF0ZWQt/b24td2hpdGUuanBn/P3M9NjEyeDYxMiZ3/PTAmaz0yMCZjPXFM/NzktOVp3SndfWm10/NG82eGtPZDhEWHFf/Y3pyS2R1OUc4bmxO/MkhEVUU9", BreadDescription = "The most basic bread ever.", BreadPrice = "$2.99", BreadCalories = "200" });
            BreadList.Add(new FoodInfo { BreadName = "Wheat", Breadimage = "https://imgs.search.brave.com/i7eNhA2iwB_PihFg6tY5bDIsYSJ2_EtCHjrt6s6G8cw/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9zdGF0/aWMudmVjdGVlenku/Y29tL3N5c3RlbS9y/ZXNvdXJjZXMvdGh1/bWJuYWlscy8wNTkv/NTc4Lzk4Ny9zbWFs/bC9mcmVzaGx5LXNs/aWNlZC13aG9sZS1n/cmFpbi1icmVhZC1v/bi1hLXdoaXRlLWJh/Y2tncm91bmQtcGhv/dG8uanBlZw", BreadDescription = "Healthy but tastes horrible", BreadPrice = "$3.49", BreadCalories = "250" });
            BreadList.Add(new FoodInfo { BreadName = "Rye", Breadimage = "https://imgs.search.brave.com/sbntzBe0Afg3Rf4G5_qIZxcnoq_qAbCz61QWuT2Eb6U/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5pc3RvY2twaG90/by5jb20vaWQvMjE4/NTYwNDI5Mi9waG90/by9zbGljZWQtbG9h/Zi1vZi1yeWUtYnJl/YWQtaXNvbGF0ZWQt/b24td2hpdGUuanBn/P3M9NjEyeDYxMiZ3/PTAmaz0yMCZjPWJX/NmdweXlkUzRCQmk0/THNUYUc4d2dUZjlf/YUtZaDUzSkJjTEti/ZG8xUWc9", BreadDescription = "Who ever goes out there way to picks this?", BreadPrice = "$3.99", BreadCalories = "300" });
            BreadPicker.ItemsSource = BreadList;

            IngredientList.Add(new FoodInfo { IngName = "Lettuce", Ingimage = "https://imgs.search.brave.com/WuuAMxXU6d3vWlUDUPRLDKi87zJl0u1cvPBZPdzEPCs/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5nZXR0eWltYWdl/cy5jb20vaWQvMjI3/Mzc1NzM4OC9waG90/by9vdmVyaGVhZC12/aWV3LW9mLWZyZXNo/LWFuZC1jcmlzcHkt/YnV0dGVyaGVhZC1s/ZXR0dWNlLWlzb2xh/dGVkLW9uLXdoaXRl/LWJhY2tncm91bmQt/d2l0aC1zaGFkb3cu/anBnP3M9NjEyeDYx/MiZ3PTAmaz0yMCZj/PVBrMTB6eXBZQkNz/VWtkRVhRd0FOd2pV/Mzd6SWQyOFEyUWhT/b2UyYUhEMDg9", IngPrice = "$0.99", IngCalories = "10" });
            IngredientList.Add(new FoodInfo { IngName = "Tomato", Ingimage = "https://imgs.search.brave.com/vnsR6mITOZP3Z-5LcnTdCU0rTAXy3NLuVjWr81Mw6O0/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly90NC5m/dGNkbi5uZXQvanBn/LzIwLzE5Lzc5LzY5/LzM2MF9GXzIwMTk3/OTY5NTdfcVRFNWZN/TDdCOFVVQ1lwOWpv/QTZ5MkdXMG5weU9i/RUIuanBn", IngPrice = "$1.29", IngCalories = "15"   });
            IngredientList.Add(new FoodInfo { IngName = "Onion", Ingimage = "https://imgs.search.brave.com/TJZUBbNT9ZnxZt9F3vwl91BbsC9K9hR4wV2Yb4p5jPQ/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly90My5m/dGNkbi5uZXQvanBn/LzE4LzQyLzMwLzA2/LzM2MF9GXzE4NDIz/MDA2NTJfaUdjRGto/VjhYSGM3R0hBbVpZ/NHlveVUyTm1tbE5Y/bzguanBn", IngPrice = "$0.79", IngCalories = "20" });
            IngredientList.Add(new FoodInfo { IngName = "Cheese", Ingimage = "https://imgs.search.brave.com/UH6yDrsbr_dwy-E3ohWXC8eU8tgh8BHYTlQKxg7wFzc/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5pc3RvY2twaG90/by5jb20vaWQvNTIy/MzcyNzEwL3Bob3Rv/L2NoZWVzZS1zbGlj/ZXMtaXNvbGF0ZWQt/b24tdGhlLXdoaXRl/LWJhY2tncm91bmQu/anBnP3M9NjEyeDYx/MiZ3PTAmaz0yMCZj/PWk1LUNhamdJR1Ri/ZTgtT1JtelRRWk05/UjJNTTF2Z3lGVmZy/Q0szTFNkc1U9", IngPrice = "$2.49", IngCalories = "100" });
            BindingContext = this;
        }

        // Clears the previous order selections whenever a new order starts.
        protected override void OnAppearing()
        {
            base.OnAppearing();

            BreadPicker.SelectedIndex = -1;
            BreadImage.Source = null;
            BreadDescription.Text = string.Empty;
            BreadPrices.Text = string.Empty;
            BreadCalories.Text = string.Empty;

            foreach (var row in IngredientOptions.Children.OfType<HorizontalStackLayout>())
            {
                if (row.Children.FirstOrDefault() is CheckBox checkBox)
                {
                    checkBox.IsChecked = false;
                }
            }
        }

        // Updates the bread details and adds the selected bread to the current order. 
        private void BreadPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            var SelectedBread = BreadPicker.SelectedIndex; 
            if (SelectedBread < 0)
            {
                return;
            }

            BreadImage.Source = BreadList[SelectedBread].Breadimage;
            BreadDescription.Text = BreadList[SelectedBread].BreadDescription;
            BreadPrices.Text = $"Price: {BreadList[SelectedBread].BreadPrice}";
            BreadCalories.Text = $"Calories: {BreadList[SelectedBread].BreadCalories}";
            OrderSummary.SetBread(BreadList[SelectedBread]);
        }

        // Adds or removes the selected ingredient from the current order based on the checkbox state.
        private void IngredientCheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.BindingContext is FoodInfo ingredient)
            {
                OrderSummary.SetIngredient(ingredient, e.Value);
            }
        }

        // Requires a bread selection before opening the sides page as the minimum requirement for a order.
        private async void ViewSides_Clicked(object sender, EventArgs e)
        {
            if (BreadPicker.SelectedIndex < 0)
            {   
                //display alert used to make it more apperent rahter than a minor text or label added to the button.
                await DisplayAlert("Bread Required", "Please select a bread before continuing.", "OK");
                return;
            }

            await Shell.Current.GoToAsync(nameof(Sides));
        }

    }
}

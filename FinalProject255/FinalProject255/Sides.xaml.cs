namespace FinalProject255;

public partial class Sides : ContentPage
{
    List<FoodInfo> SidesList = new List<FoodInfo>();
    List<FoodInfo> DessertList = new List<FoodInfo>();
    //Create list of sides and dessert to be shown in pickers.
    public Sides()
	{
		InitializeComponent();
        SidesList.Add(new FoodInfo { SidesName = "Fries", SidesImage = "https://imgs.search.brave.com/TwjI8AzAf83zeLN-FEUJQlpDdfDA4Kr_WW2nX4trRbk/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9zdGF0/aWMudmVjdGVlenku/Y29tL3N5c3RlbS9y/ZXNvdXJjZXMvdGh1/bWJuYWlscy8wNDcv/Mjc5LzkwOC9zbWFs/bC9mcmVuY2gtZnJp/ZXMtb24td2hpdGUt/YmFja2dyb3VuZC1m/cmVlLXBob3RvLmpw/Zw", SidesDescription = "Has a non zero chance to be too crispy warned ya.", SidesPrice = "$1.99", SidesCalories = "300" });
        SidesList.Add(new FoodInfo { SidesName = "Onion Rings", SidesImage = "https://imgs.search.brave.com/GJ4_vhfjqcI3LxlFBug31tw41BIW6vyj9KW3cHSrEYo/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly90NC5m/dGNkbi5uZXQvanBn/LzE2Lzk4LzQxLzcz/LzM2MF9GXzE2OTg0/MTczNDJfRldSN3Fq/dHBibHFtMjBVa3ZZ/SHNPNmtOTXB3aVBG/OXAuanBn", SidesDescription = "Go play horseshoes with these bad boys.", SidesPrice = "$2.49", SidesCalories = "350" });
        SidesList.Add(new FoodInfo { SidesName = "Nuggets", SidesImage = "https://imgs.search.brave.com/gZAj6j4C16l4n4EHHS6EJiLCoc9v5i_yfgTLW-c6IMk/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly90NC5m/dGNkbi5uZXQvanBn/LzAyLzU4LzE5LzE1/LzM2MF9GXzI1ODE5/MTU0MV9SUzkxWXRB/TG9zbUF1QzhrSjB4/dEVXN3dPNGdxMVFI/Si5qcGc", SidesDescription = "Nuggets may or may not be chicken", SidesPrice = "$2.99", SidesCalories = "250" });
        SidesPicker.ItemsSource = SidesList;

        DessertList.Add(new FoodInfo { DessertName = "Ice Cream", DessertImage = "https://imgs.search.brave.com/-8rdlFHu3NfV5ZfpGC15bMAE_R4059XoLEuCg-3WMns/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5pc3RvY2twaG90/by5jb20vaWQvMTYy/NDU0NjI4L3Bob3Rv/L3N0cmF3YmVycnkt/aWNlLWNyZWFtLWNv/bmUuanBnP3M9NjEy/eDYxMiZ3PTAmaz0y/MCZjPWk5RWdmYXZq/aGtITkpRUUlocHFQ/YW5SbGQxTW9uTXdV/NUJFblVQMXdLUVU9", DessertDescription = "The only correct dessert option.", DessertPrice = "$2.99", DessertCalories = "200" });
        DessertList.Add(new FoodInfo { DessertName = "Cake", DessertImage = "https://imgs.search.brave.com/aXwYVxeoLCtDpXQ01lDCJMq_f8_nAgN0EDpiCeL_VNs/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9hc3Nl/dHMuZXBpY3VyaW91/cy5jb20vcGhvdG9z/LzY2M2EzYTk3NTA3/YjZjNzk2MDBhMmJl/MS8xOjEvd183NzUs/Y19saW1pdC8zNF9S/ZWRWZWx2ZXRDYWtl/XzEwMzRfQ09NUC5q/cGc", DessertDescription = "Not as good as ice cream.", DessertPrice = "$3.99", DessertCalories = "300" });
        DessertList.Add(new FoodInfo { DessertName = "Pie", DessertImage = "https://imgs.search.brave.com/1sfukNN0BbEBhV9keoTurm87dg9Uv6shvrAqfESyyLg/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly9tZWRp/YS5pc3RvY2twaG90/by5jb20vaWQvMTg0/MzUwMDA1L3Bob3Rv/L3NsaWNlLW9mLWFw/cGxlLXBpZS1vbi1h/LXBsYXRlLWlzb2xh/bHRlZC1vbi1hLXdo/aXRlLWJhY2tncm91/bmQuanBnP3M9NjEy/eDYxMiZ3PTAmaz0y/MCZjPVgxNDBLTkxX/OGRuTVA4WHp0S3lr/M2ROU2lvcVk2YVoy/VkduM0JoUnU2OHM9", DessertDescription = "Almost as good as ice cream.", DessertPrice = "$4.99", DessertCalories = "400" });
        DessertPicker.ItemsSource = DessertList;
    }

    //Checks for details and updates the order summary when a side is selected.
    private void SidesPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        var SelectedSides = SidesPicker.SelectedIndex;
        SidesImage.Source = SidesList[SelectedSides].SidesImage;
        SidesDescription.Text = SidesList[SelectedSides].SidesDescription;
        SidesPrice.Text = $"Price: {SidesList[SelectedSides].SidesPrice}";
        SidesCalories.Text = $"Calories: {SidesList[SelectedSides].SidesCalories}";
        OrderSummary.SetSide(SidesList[SelectedSides]);
    }

    //Checks for details and updates the order summary when a dessert is selected.
    private void DessertPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        var SelectedDessert = DessertPicker.SelectedIndex;
        DessertImage.Source = DessertList[SelectedDessert].DessertImage;
        DessertDescription.Text = DessertList[SelectedDessert].DessertDescription;
        DessertPrice.Text = $"Price: {DessertList[SelectedDessert].DessertPrice}";
        DessertCalories.Text = $"Calories: {DessertList[SelectedDessert].DessertCalories}";
        OrderSummary.SetDessert(DessertList[SelectedDessert]);
    }

    //Go to async when finished to go to checkout and see full order.
    private async void ViewDrinks_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(Drinks));
    }
}
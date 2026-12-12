namespace FinalProject255
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Sides), typeof(Sides));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(Checkout), typeof(Checkout));
            Routing.RegisterRoute(nameof(Drinks), typeof(Drinks));
        }
    }
}

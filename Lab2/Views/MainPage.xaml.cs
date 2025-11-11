// MainPage.xaml.cs
namespace Lab2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            // BindingContext is already set in XAML. If you prefer code:
            // BindingContext = new ViewModels.PetViewModel();
        }
    }
}

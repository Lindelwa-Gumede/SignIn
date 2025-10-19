using MauiApp1.ViewModels;

namespace MauiApp1;

public partial class AddProductPage : ContentPage
{
    public AddProductViewModel ViewModel { get; set; }

    public AddProductPage()
    {
        InitializeComponent();
        ViewModel = new AddProductViewModel();
        BindingContext = ViewModel;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        await ViewModel.SaveProductAsync();  // Calls ViewModel logic (DB placeholder)
        await DisplayAlert("Success", "Product added!", "OK");
        // Clear form or navigate
        ViewModel.Name = string.Empty;
        ViewModel.Price = 0;
        ViewModel.Description = string.Empty;
    }

    private async void OnViewProductsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("viewproducts");
    }
}
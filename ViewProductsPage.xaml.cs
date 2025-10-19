using MauiApp1.Models;
using MauiNavigationTutorial.ViewModels;

namespace MauiApp1;

public partial class ViewProductsPage : ContentPage
{
    public ViewProductsViewModel ViewModel { get; set; }

    public ViewProductsPage()
    {
       
        ViewModel = new ViewProductsViewModel();
        BindingContext = ViewModel;
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("addproduct");
    }

    private async void OnAddToCartClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Product product)
        {
            await ViewModel.AddToCartAsync(product);  // ViewModel logic
            await DisplayAlert("Cart", $"{product.Name} added to cart!", "OK");
        }
    }

    private async void OnViewCartClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("viewcart");
    }
}
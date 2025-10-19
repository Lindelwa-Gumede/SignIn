using MauiApp1.ViewModels;
using Mauiapp1;
namespace MauiApp1;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent(); }
		   // Existing class
   private async void OnSignUpClicked(object sender, EventArgs e)
   {
       // Replace 'ViewModel' with the actual instance of your ViewModel, e.g., 'BindingContext as SignUpViewModel'
       var viewModel = BindingContext as SignUpViewModel;
       if (viewModel == null)
       {
           await DisplayAlert("Error", "ViewModel not found.", "OK");
           return;
       }

       (bool success, string message) = await viewModel.SignUpWithDatabaseAsync();

       if (success)
       {
           await DisplayAlert("Success", message, "OK");
           await Shell.Current.GoToAsync("//main");
       }
       else
       {
           await DisplayAlert("Error", message, "OK");
       }
   }
   
	}

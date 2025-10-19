using MauiApp1.ViewModels;

namespace MauiApp1;

public partial class SignInPage : ContentPage
{
    // Add a ViewModel property if missing
    public SignInViewModel ViewModel { get; } = new SignInViewModel();

    // Add the following field to your SignInPage class to fix CS0103.
    // This assumes you have an Entry control named "EmailEntry" in your SignInPage.xaml.
    // If you do not have such a control, you need to add it to your XAML file.
    public Entry? EmailEntry { get; set; }

    public SignInPage()
    {
        InitializeComponent();
    }

    private async void OnSignInClicked(object sender, EventArgs e)
    {
        // Get the email address from the Entry control
        string emailAddress = EmailEntry?.Text ?? string.Empty;

        // Pass the email address string directly to your ViewModel method
        (bool success, string message) = await ViewModel.SignInWithDatabaseAsync(emailAddress);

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

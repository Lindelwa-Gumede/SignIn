using MauiApp1.ViewModel;
using Microsoft.Maui.Controls;

namespace MauiApp1;

public partial class AboutPage : ContentPage
{
	public AboutViewModel viewModel { get; set; } //Expose for bindings
	public AboutPage()
	{
		InitializeComponent();

		//Link to View Model
		viewModel = new AboutViewModel();
		BindingContext = viewModel; //This connects XAML bindings to ViewModel

	}
	public async void OnButtonClicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new MainPage());
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        // Navigate to the main page or perform your desired action
        // For example:
        // await Navigation.PopAsync();
    }
}
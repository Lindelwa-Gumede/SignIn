using Mauiapp1;
using Microsoft.Maui.Controls;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnNavigateToAboutClicked(object sender, EventArgs e)
        {
            
            await Shell.Current.GoToAsync(nameof(AboutPage));
        }
        // In MainPage constructor or OnAppearing
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (AppState.IsLoggedIn)
            {
                var dbHelper = new UserDatabaseHelper();
                var user = await dbHelper.GetUserByEmailAsync(AppState.CurrentUserEmail ?? "");
                if (user != null)
                {
                    // Example: Display in a label or navigate to profile
                    await DisplayAlert("Profile", $"Hi, {user.FullName}! Joined: {user.CreatedDate}", "OK");
                }
            }
        }

        // Example Update: Add a button to change name (demo)
        private async void OnUpdateProfileClicked(object sender, EventArgs e)
        {
            var dbHelper = new UserDatabaseHelper();
            var user = await dbHelper.GetUserByEmailAsync(AppState.CurrentUserEmail ?? "");
            if (user != null)
            {
                user.FullName = "Updated Name";  // Example change
                await dbHelper.UpdateUserAsync(user);
                await DisplayAlert("Updated", "Profile saved!", "OK");
            }
        }

        // Example Delete: Careful! Add confirmation
        private async void OnDeleteAccountClicked(object sender, EventArgs e)
        {
            var result = await DisplayAlert("Confirm", "Delete account? This can't be undone.", "Yes", "No");
            if (result)
            {
                var dbHelper = new UserDatabaseHelper();
                var user = await dbHelper.GetUserByEmailAsync(AppState.CurrentUserEmail ?? "");
                if (user != null)
                {
                    await dbHelper.DeleteUserAsync(user.Id);
                    AppState.IsLoggedIn = false;
                    await Shell.Current.GoToAsync("signin");
                }
            }
        }

        // Add this event handler to fix XFC0002
        private void OnNavigateToAboutpage(object sender, EventArgs e)
        {
            // Navigation logic here, e.g.:
            // await Navigation.PushAsync(new AboutPage());
        }
    }

}

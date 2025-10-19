using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Simple static class to track app state (e.g., logged in)
namespace MauiApp1;

public static class AppState
{
    public static bool IsLoggedIn { get; set; } = false;  // Default: Not logged in
    public static string? CurrentUserEmail { get; set; }  // Optional: Track user
}

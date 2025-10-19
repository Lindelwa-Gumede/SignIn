using MauiApp1.Models;

using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Namespace for helpers
namespace MauiApp1;

// Simple DB manager: Handles connection and basic CRUD (Create, Read, Update, Delete)
public class DatabaseHelper
{
    // SQLite connection string: Creates a local DB file in app data folder
    readonly SQLiteAsyncConnection _database;

    // Constructor: Initializes DB and creates tables
    public DatabaseHelper()
    {
        // Get the DB path (platform-agnostic in MAUI)
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "ecommerce.db3");
        _database = new SQLiteAsyncConnection(dbPath);

        // Create tables if they don't exist (run once)
        _database.CreateTableAsync<Product>().Wait();  // Synchronous for init; use async in methods
        _database.CreateTableAsync<CartItem>().Wait();
    }

    // Placeholder methods: Implement later for full DB integration
    public Task<List<Product>> GetProductsAsync() => Task.FromResult(new List<Product>());  // Mock for now
    public Task<int> SaveProductAsync(Product product) => Task.FromResult(1);  // Mock
    public Task<List<CartItem>> GetCartItemsAsync() => Task.FromResult(new List<CartItem>());  // Mock
    public Task<int> AddToCartAsync(CartItem item) => Task.FromResult(1);  // Mock
    public Task<int> RemoveFromCartAsync(int id) => Task.FromResult(1);  // Mock
}
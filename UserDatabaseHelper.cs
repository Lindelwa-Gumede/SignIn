using MauiApp1.Models;

using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Namespace for database helpers
namespace Mauiapp1;

// UserDatabaseHelper: Manages SQLite CRUD and auth operations
public class UserDatabaseHelper
{
    // SQLite connection: Points to local DB file
    readonly SQLiteAsyncConnection _database;

    // Constructor: Initializes DB connection and creates table
    public UserDatabaseHelper()
    {
        // DB path: Stored in app's local data directory (platform-safe)
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "UserDatabase.db3");
        _database = new SQLiteAsyncConnection(dbPath);

        // Create Users table if it doesn't exist (runs once)
        _database.CreateTableAsync<User>().Wait();  // Use .Wait() for init; async elsewhere
    }

    // ===== CRUD OPERATIONS =====

    // CREATE: Insert a new user (returns inserted Id or -1 on failure)
    public async Task<int> CreateUserAsync(User user)
    {
        // First, check if email exists (custom method)
        if (await EmailExistsAsync(user.Email))
        {
            return -1;  // Duplicate email
        }

        // Hash password before saving (using BCrypt for security)
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);  // Note: Pass plain password as input, hash here

        // Insert into DB
        return await _database.InsertAsync(user);
    }

    // READ: Get all users (for admin/debug; returns list)
    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _database.Table<User>().ToListAsync();
    }

    // READ: Get user by Id
    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _database.Table<User>().Where(u => u.Id == id).FirstOrDefaultAsync();
    }

    // UPDATE: Update existing user (e.g., change name or password; returns rows affected)
    public async Task<int> UpdateUserAsync(User user)
    {
        // Re-hash password if provided (assume input is plain if changing)
        if (!string.IsNullOrEmpty(user.PasswordHash) && !user.PasswordHash.StartsWith("$2"))  // Simple check if not hashed
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
        }

        return await _database.UpdateAsync(user);
    }

    // DELETE: Delete user by Id (returns rows affected)
    public async Task<int> DeleteUserAsync(int id)
    {
        var user = await GetUserByIdAsync(id);
        if (user != null)
        {
            return await _database.DeleteAsync(user);
        }
        return 0;
    }

    // ===== CUSTOM METHODS =====

    // Check if email already exists (for registration validation)
    public async Task<bool> EmailExistsAsync(string email)
    {
        var count = await _database.Table<User>().Where(u => u.Email == email).CountAsync();
        return count > 0;
    }

    // Authenticate user: Check email and password match (returns true if valid)
    public async Task<bool> AuthenticateAsync(string email, string plainPassword)
    {
        var user = await _database.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();
        if (user == null)
        {
            return false;  // Email not found
        }

        // Verify hashed password (BCrypt compares plain input to hash)
        return BCrypt.Net.BCrypt.Verify(plainPassword, user.PasswordHash);
    }

    // Get specific user details by email (for profile pages, etc.)
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _database.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();
    }
}
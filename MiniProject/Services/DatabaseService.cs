using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using MiniProject.Models;


namespace MiniProject.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;
        public DatabaseService()
        {
            _dbPath = DBSettings.DatabasePath;
        }
        public DatabaseService(string dbPath)
        {
            _dbPath = dbPath;
        }
        private async Task Init()
        {
            if (_database != null)
                return;
            _database = new SQLiteAsyncConnection(_dbPath, DBSettings.Flags);
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Item>();
            await _database.CreateTableAsync<Category>();
            await SeedSampleDataAsync();
        }
        private async Task SeedSampleDataAsync()
        {
            int usersCount = await _database!.Table<User>().CountAsync();
            if (usersCount == 0)
            {
                User admin = new User
                {
                    UserName = "admin",
                    Email = "admin@donations.com",
                    Password = "Admin123",
                    Role = "Organization"
                };
                await _database.InsertAsync(admin);
            }
            int categoriesCount = await _database.Table<Category>().CountAsync();
            if (categoriesCount == 0)
            {
                List<Category> categories = new List<Category>
                {
                    new Category { Name = "ריהוט" },
                    new Category { Name = "ביגוד" },
                    new Category { Name = "מוצרי חשמל" },
                    new Category { Name = "ספרים" },
                    new Category { Name = "צעצועים" },
                    new Category { Name = "כלי בית" }
                };
                await _database.InsertAllAsync(categories);
            }
        }
    }
}

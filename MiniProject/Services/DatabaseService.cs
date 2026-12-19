using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using MiniProject.Models;


namespace MiniProject.Services
{
    public class DatabaseService : IDatabaseService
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
        //CRUD טבלת משתמשים
        public async Task<int> AddUserAsync(User user)
        {
            await Init();
            return await _database!.InsertAsync(user);
        }
        public async Task<User?> GetUserByUserNameAsync(string userName)
        {
            await Init();
            return await _database!.Table<User>()
                .Where(u => u.UserName == userName)
                .FirstOrDefaultAsync();
        }
        public async Task<bool> IsUserNameTakenAsync(string userName)
        {
            await Init();
            int count = await _database!.Table<User>()
                .Where(u => u.UserName == userName)
                .CountAsync();
            return count > 0;
        }
        public async Task<bool> IsEmailTakenAsync(string email)
        {
            await Init();
            int count = await _database!.Table<User>()
                .Where(u => u.Email == email)
                .CountAsync();
            return (count > 0);
        }
        public async Task<int> UpdateUserAsync(User user)
        {
            await Init();
            return await _database!.UpdateAsync(user);
        }
        public async Task<List<User>> GetAllUsersAsync()
        {
            await Init();
            return await _database!.Table<User>()
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }
        //CRUD טבלת קטגוריות
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            await Init();
            return await _database!.Table<Category>()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        //CRUD טבלת חפצים
        public async Task<int> AddItemAsync(Item item)
        {
            await Init();
            return await _database!.InsertAsync(item);
        }
        public async Task<List<Item>> GetAvailableItemsAsync()
        {
            await Init();
            return await _database!.Table<Item>()
                .Where(i => i.Status == "Available")
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
        public async Task<List<Item>> GetAvailableItemsByCategoryAsync(int categoryId)
        {
            await Init();
            return await _database!.Table<Item>()
                .Where(i => i.Status == "Available" && i.CategoryId == categoryId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
        public async Task<List<Item>> GetItemsByDonorAsync(int donorId)
        {
            await Init();
            return await _database!.Table<Item>()
                .Where(i => i.DonorId == donorId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
        public async Task<int> UpdateItemAsync(Item item)
        {
            await Init();
            return await _database!.UpdateAsync(item);
        }
        public async Task<int> DeleteItemAsync(Item item)
        {
            await Init();
            return await _database!.DeleteAsync(item);
        }
        //שאילתות
        public async Task<List<NameCount>> GetItemCountByCategoryAsync()
        {
            await Init();
            string sql = @"
                SELECT c.Name AS Name, COUNT(i.Id) AS Count
                FROM Categories c
                LEFT JOIN Items i ON i.CategoryId = c.Id
                GROUP BY c.Id, c.Name
                ORDER BY Count DESC";
            return await _database!.QueryAsync<NameCount>(sql);
        }
        public async Task<int> GetDeliveredItemsCountAsync()
        {
            await Init();
            string sql = "SELECT COUNT(*) FROM Items WHERE Status = ?";
            return await _database!.ExecuteScalarAsync<int>(sql, "Delivered");
        }
        public async Task<NameCount?> GetTopDonorAsync()
        {
            await Init();
            string sql = @"
                SELECT u.UserName AS Name, COUNT(i.Id) AS Count
                FROM Items i
                JOIN Users u ON u.Id = i.DonorId
                GROUP BY u.Id, u.UserName
                ORDER BY Count DESC
                LIMIT 1";
            List<NameCount> result = await _database!.QueryAsync<NameCount>(sql);
            return result.FirstOrDefault();
        }
        public async Task<double> GetAverageDaysToDeliveryAsync()
        {
            await Init();
            string sql = @"
                SELECT AVG((DeliveredAt - CreatedAt) / 864000000000.0)
                FROM Items
                WHERE Status = ? AND DeliveredAt IS NOT NULL";
            return await _database!.ExecuteScalarAsync<double>(sql, "Delivered");
        }
    }
}

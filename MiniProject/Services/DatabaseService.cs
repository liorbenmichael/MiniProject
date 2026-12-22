// שירות הגישה למסד הנתונים SQLite.
// יוצר את הטבלאות, מכניס נתוני התחלה, ומספק פעולות CRUD ושאילתות סטטיסטיקה.
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using MiniProject.Models;


namespace MiniProject.Services
{
    public class DatabaseService : IDatabaseService
    {
        // החיבור למסד הנתונים (נוצר בפעם הראשונה שצריך אותו)
        private SQLiteAsyncConnection? _database;
        // נתיב קובץ מסד הנתונים
        private readonly string _dbPath;
        // בנאי רגיל: משתמש בנתיב ברירת המחדל מ-DBSettings
        public DatabaseService()
        {
            _dbPath = DBSettings.DatabasePath;
        }
        // בנאי עם נתיב מותאם (למשל לבדיקות)
        public DatabaseService(string dbPath)
        {
            _dbPath = dbPath;
        }
        // אתחול חד-פעמי: פתיחת החיבור, יצירת טבלאות והכנסת נתוני התחלה
        private async Task Init()
        {
            // אם כבר אותחל – אין מה לעשות
            if (_database != null)
                return;
            _database = new SQLiteAsyncConnection(_dbPath, DBSettings.Flags);
            // יצירת הטבלאות (אם עדיין לא קיימות)
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Item>();
            await _database.CreateTableAsync<Category>();
            await SeedSampleDataAsync();
        }
        // הכנסת נתוני התחלה: משתמש מנהל (עמותה) ורשימת קטגוריות
        private async Task SeedSampleDataAsync()
        {
            // אם אין משתמשים – יוצרים משתמש admin מסוג עמותה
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
            // אם אין קטגוריות – מכניסים רשימת קטגוריות בסיסית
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
        // הוספת משתמש חדש
        public async Task<int> AddUserAsync(User user)
        {
            await Init();
            return await _database!.InsertAsync(user);
        }
        // שליפת משתמש לפי שם משתמש (או null אם לא נמצא)
        public async Task<User?> GetUserByUserNameAsync(string userName)
        {
            await Init();
            return await _database!.Table<User>()
                .Where(u => u.UserName == userName)
                .FirstOrDefaultAsync();
        }
        // בדיקה האם שם המשתמש כבר תפוס
        public async Task<bool> IsUserNameTakenAsync(string userName)
        {
            await Init();
            int count = await _database!.Table<User>()
                .Where(u => u.UserName == userName)
                .CountAsync();
            return count > 0;
        }
        // בדיקה האם המייל כבר רשום
        public async Task<bool> IsEmailTakenAsync(string email)
        {
            await Init();
            int count = await _database!.Table<User>()
                .Where(u => u.Email == email)
                .CountAsync();
            return (count > 0);
        }
        // עדכון פרטי משתמש קיים
        public async Task<int> UpdateUserAsync(User user)
        {
            await Init();
            return await _database!.UpdateAsync(user);
        }
        // שליפת כל המשתמשים ממוינים לפי שם משתמש
        public async Task<List<User>> GetAllUsersAsync()
        {
            await Init();
            return await _database!.Table<User>()
                .OrderBy(u => u.UserName)
                .ToListAsync();
        }
        //CRUD טבלת קטגוריות
        // שליפת כל הקטגוריות ממוינות לפי שם
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            await Init();
            return await _database!.Table<Category>()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        //CRUD טבלת חפצים
        // הוספת חפץ חדש
        public async Task<int> AddItemAsync(Item item)
        {
            await Init();
            return await _database!.InsertAsync(item);
        }
        // שליפת כל החפצים הזמינים, מהחדש לישן
        public async Task<List<Item>> GetAvailableItemsAsync()
        {
            await Init();
            return await _database!.Table<Item>()
                .Where(i => i.Status == "Available")
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
        // שליפת החפצים הזמינים בקטגוריה מסוימת
        public async Task<List<Item>> GetAvailableItemsByCategoryAsync(int categoryId)
        {
            await Init();
            return await _database!.Table<Item>()
                .Where(i => i.Status == "Available" && i.CategoryId == categoryId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
        // שליפת כל החפצים של תורם מסוים
        public async Task<List<Item>> GetItemsByDonorAsync(int donorId)
        {
            await Init();
            return await _database!.Table<Item>()
                .Where(i => i.DonorId == donorId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }
        // עדכון חפץ קיים (למשל שינוי סטטוס)
        public async Task<int> UpdateItemAsync(Item item)
        {
            await Init();
            return await _database!.UpdateAsync(item);
        }
        // מחיקת חפץ
        public async Task<int> DeleteItemAsync(Item item)
        {
            await Init();
            return await _database!.DeleteAsync(item);
        }
        //שאילתות
        // כמות החפצים בכל קטגוריה (כולל קטגוריות ריקות), מהגדולה לקטנה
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
        // כמה חפצים כבר נמסרו
        public async Task<int> GetDeliveredItemsCountAsync()
        {
            await Init();
            string sql = "SELECT COUNT(*) FROM Items WHERE Status = ?";
            return await _database!.ExecuteScalarAsync<int>(sql, "Delivered");
        }
        // התורם שהעלה הכי הרבה חפצים (או null אם אין חפצים)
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
        // ממוצע הימים מהעלאת חפץ ועד מסירתו
        public async Task<double> GetAverageDaysToDeliveryAsync()
        {
            await Init();
            // התאריכים נשמרים כ-Ticks, ולכן מחלקים במספר ה-Ticks ביום
            string sql = @"
                SELECT AVG((DeliveredAt - CreatedAt) / 864000000000.0)
                FROM Items
                WHERE Status = ? AND DeliveredAt IS NOT NULL";
            return await _database!.ExecuteScalarAsync<double>(sql, "Delivered");
        }
    }
}

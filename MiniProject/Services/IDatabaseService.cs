// ממשק שירות מסד הנתונים: מגדיר את כל הפעולות על הטבלאות.
// ה-ViewModels עובדים מול הממשק ולא מול המימוש עצמו.
using MiniProject.Models;

namespace MiniProject.Services
{
    public interface IDatabaseService
    {
        //User
        // פעולות על משתמשים: הוספה, שליפה, בדיקת כפילות ועדכון
        Task<int> AddUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByUserNameAsync(string userName);
        Task<bool> IsEmailTakenAsync(string email);
        Task<bool> IsUserNameTakenAsync(string userName);
        Task<int> UpdateUserAsync(User user);
        //Category
        // שליפת כל הקטגוריות
        Task<List<Category>> GetAllCategoriesAsync();
        //Item
        // פעולות על חפצים: הוספה, שליפה לפי סינון, עדכון ומחיקה
        Task<int> AddItemAsync(Item item);
        Task<List<Item>> GetAvailableItemsAsync();
        Task<List<Item>> GetAvailableItemsByCategoryAsync(int categoryId);
        Task<List<Item>> GetItemsByDonorAsync(int donorId);
        Task<int> UpdateItemAsync(Item item);
        Task<int> DeleteItemAsync(Item item);
        //שאילתות
        // שאילתות סטטיסטיקה עבור הדשבורד
        Task<List<NameCount>> GetItemCountByCategoryAsync();
        Task<int> GetDeliveredItemsCountAsync();
        Task<NameCount?> GetTopDonorAsync();
        Task<double> GetAverageDaysToDeliveryAsync();
    }
}
using MiniProject.Models;

namespace MiniProject.Services
{
    public interface IDatabaseService
    {
        //User
        Task<int> AddUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByUserNameAsync(string userName);
        Task<bool> IsEmailTakenAsync(string email);
        Task<bool> IsUserNameTakenAsync(string userName);
        Task<int> UpdateUserAsync(User user);
        //Category
        Task<List<Category>> GetAllCategoriesAsync();
        //Item
        Task<int> AddItemAsync(Item item);
        Task<List<Item>> GetAvailableItemsAsync();
        Task<List<Item>> GetAvailableItemsByCategoryAsync(int categoryId);
        Task<List<Item>> GetItemsByDonorAsync(int donorId);
        Task<int> UpdateItemAsync(Item item);
        Task<int> DeleteItemAsync(Item item);
        //שאילתות
        Task<List<NameCount>> GetItemCountByCategoryAsync();
        Task<int> GetDeliveredItemsCountAsync();
        Task<NameCount?> GetTopDonorAsync();
        Task<double> GetAverageDaysToDeliveryAsync();
    }
}
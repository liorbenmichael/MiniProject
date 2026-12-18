using MiniProject.Models;

namespace MiniProject.Services
{
    public interface IDatabaseService
    {
        Task<int> AddUserAsync(User user);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByUserNameAsync(string userName);
        Task<bool> IsEmailTakenAsync(string email);
        Task<bool> IsUserNameTakenAsync(string userName);
        Task<int> UpdateUserAsync(User user);
    }
}
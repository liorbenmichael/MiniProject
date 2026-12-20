using MiniProject.Models;

namespace MiniProject.Services
{
    public interface ISessionService
    {
        User? CurrentUser { get; }
        bool IsLoggedIn { get; }
        bool IsDonor { get; }
        bool IsReceiver { get; }
        bool IsOrganization { get; }

        void Login(User user);
        void Logout();
        event Action? SessionChanged;
    }
}
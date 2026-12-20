using MiniProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProject.Services
{
    public class SessionService: ISessionService
    {
        
        public User? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;
        public bool IsDonor => CurrentUser?.Role == "Donor";
        public bool IsReceiver => CurrentUser?.Role == "Receiver";
        public bool IsOrganization => CurrentUser?.Role == "Organization";

        public void Login(User user)
        {
            CurrentUser = user;
            SessionChanged?.Invoke();
        }

        public void Logout()
        {
            CurrentUser = null;
            SessionChanged?.Invoke();
        }
        public event Action? SessionChanged;
    }
}

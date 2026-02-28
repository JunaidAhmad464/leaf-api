using LPS_DataModels.Users;
using LPS_Dtos.Users;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Users.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> Register(ApplicationUser user, string password);
        Task<ApplicationUser> Login(LoginDto model);
        Task<bool> UserExist(string username);
        Task<bool> SaveAll();
    }
}

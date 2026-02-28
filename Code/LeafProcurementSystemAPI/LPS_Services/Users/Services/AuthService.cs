using LPS_Context;
using LPS_DataModels.Users;
using LPS_Dtos.Users;
using LPS_Services.Users.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Users.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly LeafDbContext _context;
        public AuthService(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<ApplicationRole> roleManager,
            LeafDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }
        public async Task<ApplicationUser> Login(LoginDto model)
        {
            ApplicationUser user = new ApplicationUser();
            try
            {
                // This doesn't count login failures towards account lockout
                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    user = _context.Users.FirstOrDefault(c => c.UserName == model.Email);
                    return user;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IdentityResult> Register(ApplicationUser userdata, string password)
        {
            try
            {
                var User = new ApplicationUser
                {
                    UserName = userdata.UserName,
                    Email = userdata.Email,
                    FirstName = userdata.FirstName,
                    LastName = userdata.LastName,
                    Phone = userdata.Phone,
                    LastActive = userdata.LastActive

                };
                var user = await _userManager.CreateAsync(User, password);
                ApplicationRole res = await _roleManager.FindByNameAsync("User");
                await _userManager.AddToRoleAsync(User, res.Name);
                var result = await _userManager.FindByEmailAsync(User.Email);
                var role = _roleManager.Roles.FirstOrDefault(c => c.Name == res.Name);
                return user;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> SaveAll()
        {
           return await _context.SaveChangesAsync() > 0;
        }

        public Task<bool> UserExist(string username)
        {
            throw new NotImplementedException();
        }
    }
}

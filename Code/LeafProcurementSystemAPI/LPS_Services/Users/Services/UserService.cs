using LPS_Context;
using LPS_DataModels.Users;
using LPS_Services.Users.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Users.Services
{
    public class UserService : IUserService
    {
        private readonly LeafDbContext _context;
        private readonly UserManager<ApplicationUser> _usercontext;

        public UserService(LeafDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _usercontext = userManager;
        }
        public void Delete<T>(T entity) where T : class
        {
            throw new NotImplementedException();
        }
        public async Task<ApplicationUser> GetUser(int Id, bool isCurrentUser)
        {
            var quary = _context.Users.AsQueryable();
            if (isCurrentUser)
                quary = quary.IgnoreQueryFilters();
            var user = await quary.FirstOrDefaultAsync(u => u.Id == Id);
            return user;
        }
        public Task<IEnumerable<ApplicationUser>> GetUsers()
        {
            throw new NotImplementedException();
        }
        public List<string> GetUserRole(int id)
        {
            List<string> roles = new List<string>();
            var userRoles = _context.Roles.ToList();
            var usersRoleIds = _context.UserRoles.Where(c => c.UserId == id).ToList();
            foreach (var item in usersRoleIds)
            {
                string userRoleName = userRoles.FirstOrDefault(c => c.Id == item.RoleId).NormalizedName;
                roles.Add(userRoleName);
            }
            return roles;
        }
        public async Task<bool> SaveAll()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        #region Get
        public IEnumerable<ApplicationUser> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public ApplicationUser GetUsersById(int Id)
        {
            return _context.Users.Where(x => x.Id == Id).FirstOrDefault();
        }

        public void ManageUserAuthHistory(int userId)
        {
            //string hostname = System.Net.Dns.GetHostName();
            var userAuthHistory = _context.UserAuthHistories.Where(x => x.UserId == userId && x.Duration == null).FirstOrDefault();
            if (userAuthHistory != null)
            {
                double difrnc = DateTime.Now.Subtract(userAuthHistory.SignedIn).TotalHours;
                userAuthHistory.SignedOut = DateTime.Now;
                userAuthHistory.Duration = String.Format("{0:0.00}", difrnc) + "h";
                _context.UserAuthHistories.Update(userAuthHistory);
                _context.SaveChanges();

                var newEntry = new UserAuthHistory
                {
                    SignedIn = DateTime.Now,
                    UserId = userId
                };
                _context.UserAuthHistories.Add(newEntry);
                _context.SaveChanges();
            }
            else
            {
                var newEntry = new UserAuthHistory
                {
                    SignedIn = DateTime.Now,
                    UserId = userId
                };
                _context.UserAuthHistories.Add(newEntry);
                _context.SaveChanges();
            }
        }

        public void ManageUserAuthHistoryOnSignOut(int userId)
        {
            var userAuthHistory = _context.UserAuthHistories.Where(x => x.UserId == userId && x.Duration == null).FirstOrDefault();
            if (userAuthHistory != null)
            {
                double difrnc = DateTime.Now.Subtract(userAuthHistory.SignedIn).TotalHours;
                userAuthHistory.SignedOut = DateTime.Now;
                userAuthHistory.Duration = String.Format("{0:0.00}", difrnc) + "h";
                _context.UserAuthHistories.Update(userAuthHistory);
                _context.SaveChanges();

            }
        }
        #endregion

        #region Create
        public async Task<bool> CreateUsers(ApplicationUser applicationUser)
        {
            if (_context != null)
            {
                await _context.AddAsync(applicationUser);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region Update
        public async Task<bool> UpdateUsers(ApplicationUser applicationUser)
        {
            if (_context != null)
            {
                _context.Update(applicationUser);
               await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region Exists
        public async Task<bool> UserExist(string userEmail)
        {
            var UserCheck = await _usercontext.FindByEmailAsync(userEmail);
            if (UserCheck != null)
            {
                return true;
            }
            else
            {
                return false;

            }
        }
        #endregion

        
    }
}

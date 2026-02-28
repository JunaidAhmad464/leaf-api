using LPS_DataModels.Users;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LPS_Services.Users.Interfaces
{
    public interface IUserService
    {
        void Delete<T>(T entity) where T : class;
        Task<bool> SaveAll();
        Task<IEnumerable<ApplicationUser>> GetUsers();
        Task<ApplicationUser> GetUser(int Id, bool isCurrentUser);
        List<string> GetUserRole(int id);
        void ManageUserAuthHistory(int userId);
        void ManageUserAuthHistoryOnSignOut(int userId);

        #region Users
        IEnumerable<ApplicationUser> GetAllUsers();
        ApplicationUser GetUsersById(int Id);
        Task<bool> UpdateUsers(ApplicationUser applicationUser);
        Task<bool> CreateUsers(ApplicationUser applicationUser);
        Task<bool> UserExist(string userEmail);

        #endregion



    }
}

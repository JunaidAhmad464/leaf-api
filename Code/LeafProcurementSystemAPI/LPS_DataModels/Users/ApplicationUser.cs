using LPS_DataModels.UserPermissions;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Users
{
    public class ApplicationUser: IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public DateTime LastActive { get; set; }
        public int LocationId { get; set; }
        public bool IsSync { get; set; }
        public ICollection<ApplicationUserRole> ApplicationUserRoles { get; set; }
        public ICollection<UserPermission> UserPermissions { get; set; }
        public ICollection<UserAuthHistory> UserAuthHistory { get; set; }
    }
}

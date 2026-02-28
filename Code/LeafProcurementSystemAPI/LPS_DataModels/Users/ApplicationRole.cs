using LPS_DataModels.UserPermissions;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Users
{
    public class ApplicationRole: IdentityRole<int>
    {
        public bool IsSync { get; set; }
        public ICollection<ApplicationUserRole> ApplicationUserRoles { get; set; }
        public ICollection<RolePermission> RolePermissions { get; set; }
    }
}

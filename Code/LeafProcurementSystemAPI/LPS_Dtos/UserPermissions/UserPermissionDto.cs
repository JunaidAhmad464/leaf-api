using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.UserPermissions
{
    public class UserPermissionDto
    {
        public int UserId { get; set; }
        public List<UserMenuDto> UserPermissions { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.UserPermissions
{
    public class RolePermissionDto
    {
        public int RoleId { get; set; }
        public List<MenuDto> RolePermissions { get; set; }
    }
}

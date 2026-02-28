using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.UserPermissions
{
    public class MenuDto
    {
        public int MenuId { get; set; }
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Page { get; set; }
        public bool IsRead { get; set; }
        public bool IsWrite { get; set; }
        public bool IsPrint { get; set; }
        public int RoleId { get; set; }
        public string Parent { get; set; }
        public bool IsSelected { get; set; }

    }
}

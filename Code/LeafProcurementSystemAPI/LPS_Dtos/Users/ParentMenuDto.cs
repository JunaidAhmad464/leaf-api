using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Users
{
    public class ParentMenuDto
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Page { get; set; }
        public SubMenuDto Submenu { get; set; }
    }
}

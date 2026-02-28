using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.UserPermissions
{
    public class Menu: IBasic
    {
        public int MenuId { get; set;}
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Page { get; set; }
        public string ParentId { get; set; }
        public bool IsSync { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<RolePermission> RolePermissions { get; set; }
        public ICollection<UserPermission> UserPermissions { get; set; }
    }
}

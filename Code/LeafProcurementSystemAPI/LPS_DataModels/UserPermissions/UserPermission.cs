using LPS_DataModels.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.UserPermissions
{
    public class UserPermission: IBasic
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public int UserId { get; set; }

        public bool IsWrite { get; set; }
        public bool IsRead { get; set; }
        public bool IsPrint { get; set; }
        public bool IsSelected { get; set; }
        public bool IsSync { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public Menu Menu { get; set; }
        public ApplicationUser User { get; set; }
    }
}

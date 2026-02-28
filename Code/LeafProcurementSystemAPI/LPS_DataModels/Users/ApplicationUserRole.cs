using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Users
{
    public class ApplicationUserRole: IdentityUserRole<int>
    {
        public bool IsSync { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        public ApplicationRole ApplicationRole { get; set; }
    }
}

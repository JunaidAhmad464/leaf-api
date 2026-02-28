using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Users
{
   public class UserAuthHistory
    {
        public int Id { get; set; }
        public DateTime SignedIn { get; set; }
        public DateTime SignedOut { get; set; }
        public string Duration { get; set; }
        public int UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    }
}

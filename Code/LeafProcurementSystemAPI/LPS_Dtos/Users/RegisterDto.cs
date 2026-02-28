using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Users
{
    public class RegisterDto
    {
        public string email { get; set; }
        public string password { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string phone { get; set; }
    }
}

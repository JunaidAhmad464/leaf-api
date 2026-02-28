using System;
using System.Collections.Generic;
using System.Text;


namespace LPS_Dtos.Users
{
    public class UsersDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime LastActive { get; set; }
        public List<string> Roles { get; set; }
        public List<RoleDto> RolesList { get; set; }
        public int location { get; set; }
        public bool IsActive { get; set; }

    }
}

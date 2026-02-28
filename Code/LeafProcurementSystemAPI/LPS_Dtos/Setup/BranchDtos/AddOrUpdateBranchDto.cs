using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.BranchDtos
{
    public class AddOrUpdateBranchDto
    {
        public int BankID { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string ContactPerson { get; set; }
        public string BranchManager { get; set; }
    }
}

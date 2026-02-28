using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.AccountDtos
{
    public class AddOrUpdateAccountDto
    {

        public int AccountID { get; set; }
        public string AccountNumber { get; set; }
        public DateTime AccountStartDate { get; set; }
        public int BankID { get; set; }
        public int BranchID { get; set; }
    }
}

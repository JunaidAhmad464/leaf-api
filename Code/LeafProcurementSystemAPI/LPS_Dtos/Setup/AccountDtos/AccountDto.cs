using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.AccountDtos
{
   public class AccountDto
    {
        public int AccountID { get; set; }
        public string AccountNumber { get; set; }
        public DateTime AccountStartDate { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public int BranchID { get; set; }
        public int BankID { get; set; }
        

    }
}

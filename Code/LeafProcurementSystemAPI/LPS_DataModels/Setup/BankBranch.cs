using LPS_DataModels.Procurement;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class BankBranch :IBasic
    {
        public int BranchID { get; set; }
        public int BankID { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string ContactPerson { get; set; }
        public string BranchManager { get; set; }
        public bool IsSync { get; set; }
        public Bank Bank { get; set; }

        public ICollection<BankAccount> BankAccounts { get; set; }
        public ICollection<Location> Locations { get; set; }
        public ICollection<BaleRegisterationVoucher> BaleRegisterationVouchers { get; set; }


        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }


    }
}

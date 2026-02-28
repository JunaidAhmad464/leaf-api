using LPS_DataModels.Procurement;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class BankAccount : IBasic
    {
        public int AccountID { get; set; }
        
        public string AccountNumber { get; set; }
        public DateTime AccountStartDate { get; set; }

        public int BankID { get; set; }
        public int BranchID { get; set; }
        public bool IsSync { get; set; }

        public Bank Bank { get; set; }
        public BankBranch BankBranch { get; set; }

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

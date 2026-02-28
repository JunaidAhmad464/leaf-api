using LPS_DataModels.Procurement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Bank : IBasic
    {
        public int BankID { get; set; }
        public string BankName { get; set; }
        public string Description { get; set; }
        public bool IsSync { get; set; }
       

        public ICollection<BankBranch> BankBranches { get; set; }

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

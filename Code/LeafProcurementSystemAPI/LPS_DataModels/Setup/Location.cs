using LPS_DataModels.Procurement;
using LPS_DataModels.WareHouseMgt;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Location : IBasic
    {

        public int LocationId { get; set; }
        public string LocationCode { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string ContactPerson { get; set; }
        public string Village { get; set; }
        public DateTime ActivationDate { get; set; }
        public string Address { get; set; }
        public int CompanyId { get; set; }
        public int BankId { get; set; }
        public int BranchId { get; set; }
        public int BankAccountId { get; set; }
        public Company Company { get; set; }
        public Bank Bank { get; set; }
        public BankBranch BankBranch { get; set; }
        public BankAccount BankAccount { get; set; }
        public string Signature { get; set; }
        public int? Qoutient { get; set; }
        public decimal? Frieght { get; set; }

        public bool IsSync { get; set; }

        public ICollection<Shed> Sheds { get; set; }
        public ICollection<Grower> Growers { get; set; }
        public ICollection<Lot> Lots { get; set; }
        public ICollection<Quota> Quotas { get; set; }
        public ICollection<BaleRegistration> BaleRegistrations { get; set; }
        public ICollection<GTN> GTNs { get; set; }
        public ICollection<Grade> Grades { get; set; }
        public ICollection<Driver> Drivers { get; set; }


        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}

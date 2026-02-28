using LPS_DataModels.Setup;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Procurement
{
    public class BaleRegisterationVoucher: IBasic
    {
        public int Id { get; set; }
        public string VoucherCode { get; set; }
        public string GrowerCode { get; set; }
        public string GrowerName { get; set; }
        public string GrowerFather { get; set; }
        public string GrowerCnic { get; set; }
        public string CompanyName { get; set; }
        public string Village { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime DueDate { get; set; }
        public string PaymentMode { get; set; }
        public string PaymentScheme { get; set; }
        public string PurchaseCenter { get; set; }
        public string LotNo { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string CashierName { get; set; }
        public int CashierId { get; set; }
        public DateTime PaidDate { get; set; }
        public DateTime EncashmentDate { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Variance { get; set; }
        public string CancelReason { get; set; }
        public bool IsSync { get; set; }
        public string StationaryNo { get; set; }
        public int? BankId { get; set; }
        public Bank Bank { get; set; }
        public int? BranchId { get; set; }
        public BankBranch BankBranch { get; set; }
        public int? AccountId { get; set; }
        public decimal? TransportCharges { get; set; }
        public decimal? Freight { get; set; }
        public BankAccount BankAccount { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<BaleRegistrationVoucherDetail> BaleRegistrationVoucherDetails { get; set; }
        public ICollection<VoucherReprintReason> VoucherReprintReasons { get; set; }
    }
}

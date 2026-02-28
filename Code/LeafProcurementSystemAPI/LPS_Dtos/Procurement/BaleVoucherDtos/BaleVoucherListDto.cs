using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleVoucherDtos
{
    public class BaleVoucherListDto
    {
        public int Id { get; set; }
        public string GrowerName { get; set; }
        public string FatherName { get; set; }
        public string GrowerCnic { get; set; }
        public string VoucherCode { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string PurchaseCenter { get; set; }
        public string PaymentMode { get; set; }
        public DateTime DueDate { get; set; }
        public string LotCode { get; set; }
        public string CompanyName { get; set; }
        public string Village { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalBales { get; set; }
        public string LocationSignature { get; set; }
        public int LocationId { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public decimal? TransportCharges { get; set; }
        public List<BaleVoucherDetailDto> BaleVoucherDetails { get; set; }
    }
}

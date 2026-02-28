using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleVoucherDtos
{
    public class VoucherForPaymentDto
    {
        public int VoucherId { get; set; }
        public string VoucherCode { get; set; }
        public string GrowerCode { get; set; }
        public string GrowerName { get; set; }
        public string GrowerFather { get; set; }
        public string GrowerCnic { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime DueDate { get; set; }
        public string PaymentMode { get; set; }
        public string PurchaseCenter { get; set; }
        public string LotCode { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int TotalBales { get; set; }
        public float TotalWeight { get; set; }
    }
}

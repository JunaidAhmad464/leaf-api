using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleVoucherDtos
{
    public class VoucherPaymentListDto
    {
        public int VoucherId { get; set; }
        public string VoucherCode { get; set; }
        public string PurchaseCenter { get; set; }
        public decimal AmountDue { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal Varience { get; set;}
        public DateTime DueDate { get; set; }
        public DateTime EncashementDate { get; set; }
    }
}

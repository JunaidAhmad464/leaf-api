using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleVoucherDtos
{
    public class VoucherPaymentDto
    {
        public string VoucherIds { get; set; }
        public string CashierName { get; set; }
        public int CashierId { get; set; }
        public DateTime EncashmentDate { get; set; }
    }
}

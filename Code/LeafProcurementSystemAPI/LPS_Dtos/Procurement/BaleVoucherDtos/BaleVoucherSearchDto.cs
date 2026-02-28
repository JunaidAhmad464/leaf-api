using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleVoucherDtos
{
    public class BaleVoucherSearchDto
    {
        public DateTime PurchaseDate { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PurchaseCenter { get; set; }
        public string GrowerCnic { get; set; }
        public string GrowerCode { get; set; }
    }
}

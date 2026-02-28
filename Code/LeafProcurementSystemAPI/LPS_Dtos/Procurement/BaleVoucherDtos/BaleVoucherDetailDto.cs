using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleVoucherDtos
{
    public class BaleVoucherDetailDto
    {
        public string BarCode { get; set; }
        public string Grade { get; set; }
        public float GradeRate { get; set; }
        public float NetWeight { get; set; }
        public decimal Amount { get; set; }
    }
}

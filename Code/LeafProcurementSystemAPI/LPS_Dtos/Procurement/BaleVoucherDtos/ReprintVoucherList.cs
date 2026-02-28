using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleVoucherDtos
{
    public class ReprintVoucherList
    {
        public int Id { get; set; }
        public string Reason { get; set; }
        public DateTime RePrintedOn { get; set; }
        public string PrintedBy { get; set; }
        public bool IsSync { get; set; }
        public int VoucherId { get; set; }
    }
}

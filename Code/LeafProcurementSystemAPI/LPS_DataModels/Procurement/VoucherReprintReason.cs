using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Procurement
{
    public class VoucherReprintReason
    {
        public int Id { get; set; }
        public string Reason { get; set; }
        public DateTime RePrintedOn { get; set; }
        public int PrintedBy { get; set; }
        public bool IsSync { get; set; }
        public int VoucherId { get; set; }
        public BaleRegisterationVoucher BaleRegisterationVoucher { get; set; }
    }
}

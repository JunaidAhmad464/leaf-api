using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Procurement
{
    public class BaleRegistrationVoucherDetail
    {
        public int Id { get; set; }
        public string BaleBarCode { get; set; }
        public string Grade { get; set; }
        public float GradeRate { get; set; }
        public float NetWeight { get; set; }
        public decimal Amount { get; set; }
        public bool IsSync { get; set; }

        public int BaleRegistrationVoucherId { get; set; }
        public BaleRegisterationVoucher BaleRegisterationVoucher { get; set; }
    }
}

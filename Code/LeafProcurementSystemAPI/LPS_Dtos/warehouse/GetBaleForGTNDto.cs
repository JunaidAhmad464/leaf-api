using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GetBaleForGTNDto
    {
        public int BaleRegistrationId { get; set; }
        public int BaleBarCodeId { get; set; }
        public string BaleBarCode { get; set; }
        public string LotCode { get; set; }
        public string Grade { get; set; }
        public string ReclassifiedGrade { get; set; }
        public float Weight { get; set; }
    }
}

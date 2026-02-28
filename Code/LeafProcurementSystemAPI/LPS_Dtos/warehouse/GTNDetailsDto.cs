using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GTNDetailsDto
    {
        public int BaleBarCodeId { get; set; }
        public int BaleRegistarionId { get; set; }
        public string BarCode { get; set; }
        public string Grade { get; set; }
        public string LotCode { get; set; }
        public string ReclassifiedGrade { get; set; }
        public float weight { get; set; }
    }
}

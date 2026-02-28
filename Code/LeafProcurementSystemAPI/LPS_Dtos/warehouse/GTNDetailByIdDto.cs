using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GTNDetailByIdDto
    {
        public int Id { get; set; }
        public string BarCode { get; set; }
        public string Grade { get; set; }
        public string LotCode { get; set; }
        public string ReclassifiedGrade { get; set; }
        public float Weight { get; set; }
        public bool IsScanned { get; set; }
    }
}

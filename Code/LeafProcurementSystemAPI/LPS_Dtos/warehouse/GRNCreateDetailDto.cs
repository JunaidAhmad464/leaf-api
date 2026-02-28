using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GRNCreateDetailDto
    {
        public string BarCode { get; set; }
        public string Grade { get; set; }
        public float Weight { get; set; }
        public float Reweightment { get; set; }
    }
}

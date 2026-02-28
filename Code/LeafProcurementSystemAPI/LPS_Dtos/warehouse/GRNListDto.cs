using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GRNListDto
    {
        public int GrnId { get; set; }
        public string GrnCode { get; set; }
        public string DriverName { get; set; }
        public string DriverCnic { get; set; }
        public string TruckNumber { get; set; }
        public DateTime GrnDate { get; set; }
        public int TotalBales { get; set; }
        public string FromLocation { get; set; }
        public string ToLocation { get; set; }
        public decimal TotalWeight { get; set; }
    }
}

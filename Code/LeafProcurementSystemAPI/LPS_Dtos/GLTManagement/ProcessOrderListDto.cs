using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class ProcessOrderListDto
    {
        public int ProcessOrderId { get; set; }
        public string ProcessOrderCode { get; set; }
        public DateTime ProductionDate { get; set; }
        public decimal GreenInput { get; set; }
        public decimal LaminaOutPut { get; set; }
        public decimal StemOutPut { get; set; }
        public decimal ByProductOutPut { get; set; }
        public decimal MoistureRatio { get; set; }
        public string ProductionType { get; set; }
        public string Status { get; set; }
        public string Shift { get; set; }
        public string GLT { get; set; }
    }
}

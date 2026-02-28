using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class ProcessOrderCreateDto
    {
        public DateTime ProductionDate { get; set; }
        public string ProcessOrderCode { get; set; }
        public decimal GreenInput { get; set; }
        public decimal LaminaOutPut { get; set; }
        public decimal StemOutPut { get; set; }
        public decimal ByProductOutPut { get; set; }
        public string ProductionType { get; set; }

        public int ShiftId { get; set; }
        public int GltId { get; set; }
    }
}

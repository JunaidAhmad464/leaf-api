using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class ProcessOrderCloseDto
    {
        public int ProcessOrderId { get; set; }
        public decimal GreenLeafIssuedPlan { get; set; }
        public decimal LaminaPlan { get; set; }
        public decimal StemPlan { get; set; } 
        public decimal GreenLeafIssuedActual { get; set; }
        public decimal LaminaActual { get; set; }
        public decimal StemActual { get; set; }
        public decimal IssuedVariance { get; set;}
        public decimal LaminaVariance { get; set; }
        public decimal StemVariance { get; set; }
        public decimal IssuedPercentage { get; set; }
        public decimal LaminaPercentage { get; set; }
        public decimal StemPercetage { get; set; }

    }
}

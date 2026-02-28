using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos
{
    public class BarCodeRegisteredListDto
    {
        public string BarCode { get; set; }
        public float Weight { get; set; }
        public float GradeRate { get; set; }
        public string Grade { get; set; }
    }
}

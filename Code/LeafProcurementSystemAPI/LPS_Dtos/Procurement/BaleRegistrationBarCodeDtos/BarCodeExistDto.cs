using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos
{
    public class BarCodeExistDto
    {
        public string BarCode { get; set; }
        public int GrowerId { get; set; }
        public int BarCodeCount { get; set; }
        public int LocationId { get; set; }
        public int DayOpenId { get; set; }
        public string RegistrationCode { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos
{
    public class BarCodeCurrentStatusDto
    {
        public string BaleStatus { get; set;}
        public float BaleWeight { get; set; }
        public string BaleGrade { get; set; }
        public string Location { get; set; }
        public decimal BaleAmount { get; set; }
        public string CurrentLocation { get; set; }
        public string GrowerName { get; set; }
        public string FatherName { get; set; }
        public string CNIC { get; set; }
        public string Contact { get; set; }
        public string Address { get; set; }
        public string VoucherCode { get; set; }
    }
}

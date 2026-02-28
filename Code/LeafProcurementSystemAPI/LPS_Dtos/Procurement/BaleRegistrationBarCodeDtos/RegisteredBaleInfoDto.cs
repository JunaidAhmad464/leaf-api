using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos
{
    public class RegisteredBaleInfoDto
    {
        public int Id { get; set; }
        public DateTime BusinessDay { get; set; }
        public DateTime DueDate { get; set; }
        public int DayOpenId { get; set; }
        public string GrowerName { get; set; }
        public string GrowerFatherName { get; set; }
        public int GrowerId { get; set; }
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string RegistrationCode { get; set; }
        public int TotalBales { get; set; }
        public int BarCodeId { get; set; }
        public string BarCode { get; set; }
        public string NextGrowerName { get; set; }
    }
}

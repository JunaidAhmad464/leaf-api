using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BalePurchaseDtos
{
    public class BalePurchaseDto
    {
        public int Id { get; set; }
        public string BaleBarCode { get; set; }
        public string BaleRegistrationCode { get; set; }
        public string Status { get; set; }
        public int LocationId { get; set; }
        public int GrowerId { get; set; }
        public int SubGradeId { get; set; }
        public int DayOpenId { get; set; }
        public string SubGrade { get; set; }
        public string Location { get; set; }
        public string Grower { get; set; }
        public DateTime BusinessDay { get; set; }
        public float SubGradeRate { get; set; }
        public string GrowerFather { get; set; }
        public string ReClassifiedGrade { get; set; }
        public string BankAccount { get; set; }
    }
}

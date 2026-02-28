using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BalePurchaseDtos
{
    public class AddBalePurchaseDto
    {
       public string BaleBarCode { get; set; }
       public int  RegistrationId { get; set; }
       public int GradeId { get; set; }
       public string Grade { get; set; }
       public float GradeRate { get; set; }
       public int BarCodeId { get; set; }
       public string ReClassifiedGrade { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BalePurchaseDtos
{
    public class AddWeightDto
    {
        public string BarCode { get; set; }
        public int Id { get; set; }
        public string ReclassficationGrade { get; set; } 
        public string RegisterationCode { get; set; }
        public float Weight { get; set; }
        public int LocationHubId { get; set; }
    }
}

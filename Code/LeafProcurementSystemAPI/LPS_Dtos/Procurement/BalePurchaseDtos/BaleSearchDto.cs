using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BalePurchaseDtos
{
    public class BaleSearchDto
    {
        public string RegisterationCode { get; set; }
        public string GrowerCnic { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Status { get; set; }
        public int LocationId { get; set; }
    }
}

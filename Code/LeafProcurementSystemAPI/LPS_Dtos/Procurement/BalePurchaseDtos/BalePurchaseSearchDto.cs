using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BalePurchaseDtos
{
    public class BalePurchaseSearchDto
    {
        public int LocationId { get; set;}
        public int DayOpenId { get; set; }
        public string RegisterationCode { get; set; }
        public int LocationHubId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleRegistrationBarCodeDtos
{
    public class BaleBySearchListDto
    {
        public int Id { get; set; }
        public string RegistrationCode { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public string Grower { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement
{
  public  class BaleRegistrationDto
    {
        public int BaleRegistrationId { get; set; }
        public string RegistrationCode { get; set; }        
        public int BalesInLot { get; set; }
        public int LocationId { get; set; }
        public int GrowerId { get; set; }
        public DateTime CurrentDate { get; set; }
        public int DayOpenId { get; set; }
        public int LocationHubId { get; set; }
        public ICollection<BaleRegistrationBarCodeDto> BaleRegistrationBarCodes { get; set; }
        
    }
}

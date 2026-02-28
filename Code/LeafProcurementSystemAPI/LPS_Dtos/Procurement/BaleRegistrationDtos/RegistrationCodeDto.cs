using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Procurement.BaleRegistrationDtos
{
    public class RegistrationCodeDto
    {
        public int LocationId { get; set;}
        public DateTime CurrentDate { get; set; }
        public int LocationHubId { get; set; }
    }
}

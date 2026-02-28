using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.GrowerDtos
{
   public class GrowerSearchDto
    {
        public int GrowerId { get; set; }
        public string GrowerCode { get; set; }
        public string GrowerName { get; set; }
        public string GrowerFatherName { get; set; }
        public string GrowerCnic { get; set; }
        public string GrowerContact { get; set; }
        public int LocationId { get; set; }
    }
}

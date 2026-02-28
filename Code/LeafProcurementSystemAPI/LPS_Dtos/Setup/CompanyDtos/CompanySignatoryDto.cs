using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.CompanyDtos
{
    public class CompanySignatoryDto
    {
        public int SignatoryId { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string ImageUrl { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
    }
}

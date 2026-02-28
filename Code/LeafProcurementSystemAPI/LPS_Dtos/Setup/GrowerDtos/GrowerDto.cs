using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.GrowerDtos
{
    public class GrowerDto
    {
        public int GrowerID { get; set; }
        public string GrowerCode { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string CNIC { get; set; }
        public string Contact { get; set; }
        public float MaxWeight { get; set; }
        public string Address { get; set; }
        public int LocationId { get; set; }
        public string Location { get; set; }
        public string LocationCode { get; set; }
        public bool? DeActivate { get; set; }
        public int LocationHubId { get; set; }
    }
}

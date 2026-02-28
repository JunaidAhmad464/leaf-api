using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.GLTDtos
{
    public class GLTDto
    {
        public int Id { get; set; }
        public string GltCode { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public float? MaximumWeightLimit { get; set; }
    }
}

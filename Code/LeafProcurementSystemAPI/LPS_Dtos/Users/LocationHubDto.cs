using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Users
{
    public class LocationHubDto
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Label { get; set; }
        public int LocationId { get; set; }
    }
}

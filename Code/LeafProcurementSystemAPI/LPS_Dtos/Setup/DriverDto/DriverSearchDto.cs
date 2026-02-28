using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.DriverDto
{
   public class DriverSearchDto
    {
        public int DriverId { get; set; }
        public string DriverCode { get; set; }
        public string DriverName { get; set; }
        public string DriverCnic { get; set; }
        public string DriverContact { get; set; }
        public int LocationId { get; set; }
    }
}

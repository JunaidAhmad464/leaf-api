using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.DriverDto
{
   public class DriverDto
    {
        public int DriverId { get; set; }
        public string DriverCode { get; set; }
        public string Name { get; set; }
        public string CNIC { get; set; }
        public string Mobile { get; set; }
        public string VehicleType { get; set; }
        public string CarrierContractor { get; set; }
        public decimal FreightTobePaid { get; set; }
        public string TruckNumber { get; set; }
        public int LocationId { get; set; }
        public string Location { get; set; }
        public string LocationCode { get; set; }
    }
}

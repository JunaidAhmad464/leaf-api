using LPS_DataModels.WareHouseMgt;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
   public class Driver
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
        public bool IsSync { get; set; }

        public ICollection<GTN> GTNs { get; set; }
        public int LocationId { get; set; }
        public Location Location { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}

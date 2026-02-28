using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class UpdateGTNDto
    {
       public string GtnCode { get; set; }
      public string DispatchFrom { get; set; }
      public string DriverName { get; set; }
      public int DriverId { get; set; }
      public DateTime GtnDate { get; set; }
      public int ReceiveLocationId { get; set; }
      public string DriverCnic { get; set; }
      public string DriverMobile { get; set; }
      public string VehicleType { get; set; }
      public int TransportId { get; set; }
      public string CarrierContractor { get; set; }
      public decimal FreightTobePaid { get; set; }
      public string TruckNumber { get; set; }
    }
}

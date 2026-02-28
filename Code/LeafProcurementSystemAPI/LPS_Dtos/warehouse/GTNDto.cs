using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GTNDto
    {
        public int GTNId { get; set; }
        public string GTNCode { get; set; }
        public DateTime GTNDate { get; set; }
        public string DriverName { get; set; }
        public string DriverCnic { get; set; }
        public string DispatchFrom { get; set; }
        public string ReceiveIn { get; set; }
        public string DriverMobile { get; set; }
        public string VehicleType { get; set; }
        public decimal? FreightTobePaid { get; set; }
        public string TruckNumber { get; set; }

        public int LocationId { get; set; }
        public int WareHouseId { get; set; }
        public string Transport { get; set; }

        public List<GTNDetailByIdDto> GTNDetails { get; set; }

    }
}

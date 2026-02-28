using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GTNCreateDto
    {
        public string Carrier { get; set; }
        public string DispatchLocation { get; set; }
        public string Drivercnic { get; set; }
        public string Drivermobile { get; set; }
        public string Drivername { get; set; }
        public decimal Freight { get; set; }
        public string  GtnCode { get; set; }
        public int DriverId { get; set; }
        public DateTime Gtndate { get; set; }
        public int LocationId { get; set; }
        public string Receivermobile { get; set; }
        public int Receivinglocation { get; set; }
        public List<GTNDetailsDto> ScannedBarCodes { get; set; }
        public int TransportMode { get; set; }
        public string Trucknumber { get; set; }
        public string VehicleType { get; set; }
        public DateTime ReceivingTime { get; set; }
        public string TsaNumber { get; set; }
        public string ReverseConfirmationMobile { get; set; }
        public int LocationHubId { get; set; }
    }
}

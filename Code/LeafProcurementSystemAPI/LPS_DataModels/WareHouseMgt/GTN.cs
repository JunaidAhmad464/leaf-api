using LPS_DataModels.Administration;
using LPS_DataModels.AuditManagement;
using LPS_DataModels.Setup;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GTN: IBasic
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
        public string CarrierContractor { get; set; }
        public decimal? FreightTobePaid { get; set; }
        public string TruckNumber { get; set; }
        public string ReceiverMobile { get; set; }
        public bool IsGRNCreated { get; set; }
        public DateTime DispatchTime { get; set; }
        public DateTime ReceivingTime { get; set; }
        public string TSANumber { get; set; }
        public string ReverseConfirmationMobile { get; set; }
        public bool IsAudited { get; set; }
        public bool IsSync { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }
        public int WareHouseId { get; set; }
        public WareHouse WareHouse { get; set; }
        public int TransportId { get; set; }
        public Transport Transport { get; set; }
        public int? DriverId { get; set; }
        public Driver Driver { get; set; }
        public DateTime? BusinessDay { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GTNDetail> GTNDetails { get; set; }
        public ICollection<GRN> GRNs { get; set; }
        public ICollection<GoodsReceiveAudit> GoodsReceiveAudits { get; set; }
    }
}

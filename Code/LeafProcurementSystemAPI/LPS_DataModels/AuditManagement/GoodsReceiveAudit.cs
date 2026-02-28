using LPS_DataModels.WareHouseMgt;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.AuditManagement
{
    public class GoodsReceiveAudit: IBasic
    {
        public int GoodsReceiveAuditId { get; set; }
        public string GoodsReceiveAuditCode { get; set; }
        public DateTime GoodsReceiveAuditDate { get; set; }
        public string FromLocation { get; set; }
        public string CurrentLocation { get; set; }
        public int FromLocationId { get; set; }
        public int CurrentLocationId { get; set; }
        public int TotalPhysicalCount { get; set; }
        public int TotalBalesDispatch { get; set; }
        public bool IsSync { get; set; }
        public int GTNId { get; set; }
        public GTN GTN { get; set; }
        public bool IsReversed { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GoodsReceiveAuditDetail> GoodsReceiveAuditDetails { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class PrizedLeafDispatch: IBasic
    {
        public int PrizedLeafDispatchId { get; set; }
        public string PrizedLeafDispatchCode { get; set; }
        public int DispatchFromId { get; set; }
        public string DispatchFrom { get; set; }
        public int ReceiveInId { get; set; }
        public string ReceiveIn { get; set; }
        public DateTime DispatchDate { get; set; }
        public string TSANumber { get; set; }
        public string TruckNumber { get; set; }
        public string DriverCNIC { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public bool IsSync { get; set; }

        public ICollection<PrizedLeafDispatchDetail> PrizedLeafDispatchDetails { get; set; }
    }
}

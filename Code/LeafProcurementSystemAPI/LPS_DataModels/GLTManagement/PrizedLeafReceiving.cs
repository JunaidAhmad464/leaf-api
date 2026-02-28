using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class PrizedLeafReceiving: IBasic
    {
        public int PrizedLeafReceivingId { get; set; }
        public string PrizedLeafReceivingCode { get; set; }
        public int ReceivedById { get; set; }
        public string ReceivedBy { get; set; }
        public bool IsSync { get; set; }

        public int ProcessOrderId { get; set; }
        public ProcessOrder ProcessOrder { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<PrizedLeafReceivingDetail> PrizedLeafReceivingDetails { get; set; }
    }
}

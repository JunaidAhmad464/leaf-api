using LPS_DataModels.Setup;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class ProcessOrder: IBasic
    {
        public int ProcessOrderId { get; set; }
        public string ProcessOrderCode { get; set; }
        public DateTime ProductionDate { get; set; }
        public decimal GreenInput { get; set; }
        public decimal LaminaOutPut { get; set; }
        public decimal StemOutPut { get; set; }
        public decimal ByProductOutPut { get; set; }
        public string Status { get; set; }
        public bool IsIssued { get; set; }
        public bool IsReceived { get; set; }
        public string ProductionType { get; set; }
        public bool IsSync { get; set; }

        public int ShiftId { get; set; }
        public Shift Shift { get; set; }
        public int GLTId { get; set; }
        public GLT GLT { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GreenLeafIssue> GreenLeafIssues { get; set; }
        public ICollection<PrizedLeafReceiving> PrizedLeafReceivings { get; set; }
    }
}

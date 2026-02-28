using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class GreenLeafIssue: IBasic
    {
        public int GreenLeafIssueId { get; set; }
        public string GreenLeafIssueCode { get; set; }
        public int IssuedById { get; set; }
        public string IssuedBy { get; set; }
        public bool IsBaleWithoutCard { get; set; }
        public bool IsSync { get; set; }

        public int ProcessOrderId { get; set; }
        public ProcessOrder ProcessOrder { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GreenLeafIssueDetail> GreenLeafIssueDetails { get; set; }
    }
}

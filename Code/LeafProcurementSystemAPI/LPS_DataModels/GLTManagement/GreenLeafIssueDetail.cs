using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class GreenLeafIssueDetail
    {
        public int Id { get; set;}
        public string BarCode { get; set; }
        public decimal PurchaseWeight { get; set; }
        public string PurchaseGrade { get; set; }
        public decimal ReWeight { get; set; }
        public string ReGrade { get; set; }
        public decimal GainLoss { get; set; }
        public bool IsSync { get; set; }
        public bool IsBaleWithoutCard { get; set; }

        public int GreenLeafIssueId { get; set; }
        public GreenLeafIssue GreenLeafIssue { get; set; }

    }
}

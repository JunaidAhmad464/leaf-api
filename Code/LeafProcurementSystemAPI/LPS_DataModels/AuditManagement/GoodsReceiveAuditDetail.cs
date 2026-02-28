using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.AuditManagement
{
    public class GoodsReceiveAuditDetail
    {
        public int Id { get; set; }
        public string BarCode { get; set; }
        public float ReWeightment { get; set; }
        public float WeightDifference { get; set; }
        public string Comment { get; set; }
        public int GoodsReceiveAuditId { get; set; }
        public GoodsReceiveAudit GoodsReceiveAudit { get; set; }
    }
}

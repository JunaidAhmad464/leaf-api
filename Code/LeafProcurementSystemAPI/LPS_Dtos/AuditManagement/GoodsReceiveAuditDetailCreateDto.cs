using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.AuditManagement
{
    public class GoodsReceiveAuditDetailCreateDto
    {
        public string BaleBarCode { get; set; }
        public string BaleGrade { get; set; }
        public float BaleWeight { get; set; }
        public float BaleReweightment { get; set; }
        public float Difference { get; set; }
        public string Comment { get; set; }
    }
}

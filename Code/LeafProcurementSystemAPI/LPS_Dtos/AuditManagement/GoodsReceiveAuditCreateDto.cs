using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.AuditManagement
{
    public class GoodsReceiveAuditCreateDto
    {
        public string GraCode { get; set; }
        public DateTime GraDate { get; set; }
        public string FromLocation { get; set; }
        public int FromLocationId { get; set; }
        public string CurrentLocation { get; set; }
        public int CurrentLocationId { get; set; }
        public int GtnId { get; set; }
        public int TotalPhysicalCount { get; set; }
        public int TotalDisPatchBales { get; set; }
        public List<GoodsReceiveAuditDetailCreateDto> ScannedBarCodes { get; set; }
    }
}

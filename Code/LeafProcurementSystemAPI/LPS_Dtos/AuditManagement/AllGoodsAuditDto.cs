using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.AuditManagement
{
   public class AllGoodsAuditDto
    {
        public int auditId { get; set; }
        public string goodAuditCode { get; set; }
        public DateTime auditDate { get; set; }
        public string dispatchLocation { get; set; }
        public string recieveLocation { get; set; }
        public int physicalCount { get; set; }
        public int dispatchedBales { get; set; }
        public string gtnCode { get; set; }
    }
}

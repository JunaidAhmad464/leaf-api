using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.AuditManagement
{
    public class SearchAuditDto
    {
        public int LocationId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}

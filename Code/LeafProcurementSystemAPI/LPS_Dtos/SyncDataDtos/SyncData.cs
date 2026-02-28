using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.SyncDataDtos
{
    public class SyncData
    {
        public int UserId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}

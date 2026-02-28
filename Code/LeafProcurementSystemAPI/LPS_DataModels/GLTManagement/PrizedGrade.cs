using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class PrizedGrade
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsSync { get; set; }

        public ICollection<PrizedLeafReceivingDetail> PrizedLeafReceivingDetails { get; set; }
        public ICollection<PrizedLeafDispatchDetail> PrizedLeafDispatchDetails { get; set; }
    }
}

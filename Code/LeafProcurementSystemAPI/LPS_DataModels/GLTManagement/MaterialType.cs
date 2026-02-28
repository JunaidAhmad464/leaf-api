using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class MaterialType
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public bool IsSync { get; set; }

        public ICollection<PrizedLeafReceivingDetail> PrizedLeafReceivingDetails { get; set; }
        public ICollection<PrizedLeafDispatchDetail> PrizedLeafDispatchDetails { get; set; }
    }
}

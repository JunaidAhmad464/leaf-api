using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class PrizedLeafDispatchCreateDto
    {
        public string PrizedLeafDispatchCode { get; set; }
        public DateTime DispatchDate { get; set; }
        public string DispatchFrom { get; set; }
        public int DispatchFromId { get; set; }
        public int ReceiveInId { get; set; }
        public string ReceiveIn { get; set; }
        public string TsaNumber { get; set; }
        public string TruckNumber { get; set; }
        public string DriverCNIC { get; set; }
        public List<PrizedLeafCreateDetailDto> PrizedLeafs { get; set; }
    }
}

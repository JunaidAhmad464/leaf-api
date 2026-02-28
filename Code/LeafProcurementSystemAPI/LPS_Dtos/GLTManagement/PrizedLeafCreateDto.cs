using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class PrizedLeafCreateDto
    {
        public string PrizedLeafReceivingCode { get; set; }
        public int ReceivedById { get; set; }
        public string ReceivedBy { get; set; }
        public int ProcessOrderId { get; set; }
        public List<PrizedLeafCreateDetailDto> PrizedLeafs { get; set; }
    }
}

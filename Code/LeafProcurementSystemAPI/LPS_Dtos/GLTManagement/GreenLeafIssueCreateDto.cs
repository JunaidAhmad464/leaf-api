using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class GreenLeafIssueCreateDto
    {
        public string GreenLeafIssueCode { get; set; }
        public int IssuedById { get; set; }
        public string IssuedBy { get; set; }
        public int ProcessOrderId { get; set; }

        public List<GreenLeafIssueDetailDto> BarCodes { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class GreenLeafIssueDetailDto
    {
        public string BarCode { get; set; }
        public decimal Purchaseweight { get; set; }
        public string Purchasegrade { get; set; }
        public decimal Reweightment { get; set; }
        public string Regrade { get; set; }
        public decimal Gainloss { get; set; }
    }
}

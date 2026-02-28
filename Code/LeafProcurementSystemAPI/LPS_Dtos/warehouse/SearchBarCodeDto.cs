using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class SearchBarCodeDto
    {
        public string BarCode { get; set; }
        public int LocationId { get; set; }
        public int DayOpenId { get; set; }
    }
}

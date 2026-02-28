using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.GLTManagement
{
    public class CheckStockDto
    {
        public int LocationId { get; set; }
        public int MaterialTypeId { get; set; }
        public int Nos { get; set; }
        public int PackingId { get; set; }
        public int PrizedGradeId { get; set; }
        public decimal Weight{get;set;}
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GTNDetail
    {
        public int Id { get; set; }
        public string BaleBarCode { get; set; }
        public string LotCode { get; set; }
        public string Grade { get; set; }
        public string ReClassifiedGrade { get; set; }
        public float Weight { get; set; }
        public bool IsSync { get; set; }

        public int GTNId { get; set; }
        public GTN GTN { get; set; }
    }
}

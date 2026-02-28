using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GRNDetail
    {
        public int Id { get; set; }
        public string BarCode { get; set; }
        public float ReWeightment { get; set; }
        public bool IsIssued { get; set; }
        public bool IsSync { get; set; }
        public int GRNId { get; set; }
        public GRN GRN { get; set; }
    }
}

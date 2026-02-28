using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class PrizedLeafDispatchDetail
    {
        public int Id { get; set; }
        public int Nos { get; set; }
        public decimal Weight { get; set; }
        public int PrizedLeafDispatchId { get; set; }
        public int MaterialTypeId { get; set; }
        public int PrizedGradeId { get; set; }
        public int PackingId { get; set; }
        public bool IsSync { get; set; }

        public PrizedLeafDispatch PrizedLeafDispatch { get; set; }
        public MaterialType MaterialType { get; set; }
        public PrizedGrade PrizedGrade { get; set; }
        public Packing Packing { get; set; }
    }
}

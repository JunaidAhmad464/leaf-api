using LPS_DataModels.Setup;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Procurement
{
    public class BaleRegistrationBarCode
    {

        public int BaleBarCodeId { get; set; }
        public string BaleBarcode	 { get; set; }

        public float Weight { get; set; }
        public string ReClassifiedGrade { get; set; }
        public int BaleRegistrationId { get; set; }
        public BaleRegistration BaleRegistration { get; set; }
        public int GradeId { get; set; }
        public string Grade { get; set; }
        public float GradeRate { get; set; }
        public bool IsWeighted { get; set; }
        public string Status { get; set; }
        public bool IsSync { get; set; }
    }
}

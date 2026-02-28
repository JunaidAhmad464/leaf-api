using LPS_DataModels.Procurement;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class SubGrade: IBasic
    {

        public int SubGradeID { get; set; }
        public string SubGradeDescription { get; set; }
        public float SubGradeRate { get; set; }
        public bool IsSync { get; set; }

        public int GradeID { get; set; }
        public Grade Grade { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public ICollection<BaleRegistrationBarCode> BaleRegistrationBarCodes { get; set; }
    }
}

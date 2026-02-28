using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class GLTSubGrade
    {
        public int SubGradeId { get; set; }
        public string SubGradeDescription { get; set; }
        public float SubGradeRate { get; set; }
        public bool IsSync { get; set; }

        public int GradeId { get; set; }
        public GLTGrade GLTGrade { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}

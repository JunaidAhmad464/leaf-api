using LPS_DataModels.Setup;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class GLTGrade: IBasic
    {
        public int GradeId { get; set; }
        public string GradeDescription { get; set; }
        public bool IsSync { get; set; }

        public int GLTId { get; set; }
        public GLT GLT { get; set; }

        public ICollection<GLTSubGrade> GLTSubGrades { get; set; }


        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}

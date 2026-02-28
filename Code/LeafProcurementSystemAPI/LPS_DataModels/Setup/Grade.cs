using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Grade : IBasic
    {

        public int GradeID { get; set; }
        public string GradeDescription { get; set; }
        public bool IsSync { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }

        public ICollection<SubGrade> SubGrades { get; set; }


        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}

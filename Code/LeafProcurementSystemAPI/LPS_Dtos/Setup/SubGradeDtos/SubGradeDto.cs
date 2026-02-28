using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.SubGradeDtos
{
    public class SubGradeDto
    {
        public int SubGradeID { get; set; }
        public string SubGradeDescription { get; set; }
        public float SubGradeRate { get; set; }

        public int GradeID { get; set; }

    }
}

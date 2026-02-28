using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup
{
    public class GLTSubGradeDto
    {
        public int SubGradeId { get; set; }
        public string SubGradeDescription { get; set; }
        public float SubGradeRate { get; set; }

        public int GradeId { get; set; }
    }
}

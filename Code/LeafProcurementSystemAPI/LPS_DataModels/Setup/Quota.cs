using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Quota : IBasic
    {
        public int QuotaId { get; set; }

        public int LocationId { get; set; }

        public Location Location { get; set; }

        public float BaleMinimum { get; set; }

        public float BaleMaximum { get; set; }
        public bool IsSync { get; set; }


        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

    }
}

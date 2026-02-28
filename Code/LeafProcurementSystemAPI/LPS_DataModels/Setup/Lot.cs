using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Lot : IBasic
    {

        public int LotId { get; set; }

        public float LotSize { get; set; }

        public string BarcodeLength { get; set; }

        public float ActiveLotSize { get; set; }

        public int LocationId { get; set; }
        public bool IsSync { get; set; }

        public Location Location { get; set; }

        public string Description { get; set; }
        public DateTime LotDate { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

    }
}

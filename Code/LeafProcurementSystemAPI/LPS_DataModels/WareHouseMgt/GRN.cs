using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GRN: IBasic
    {
        public int GRNId { get; set; }
        public string GRNCode { get; set; }
        public DateTime GRNDate { get; set; }
        public string FromLocation { get; set; }
        public string CurrentLocation { get; set; }
        public int FromLocationId { get; set; }
        public int CurrentLocationId { get; set; }
        public int GTNId { get; set; }
        public GTN GTN { get; set; }
        public bool IsSync { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GRNDetail> GRNDetails { get; set; }
    }
}

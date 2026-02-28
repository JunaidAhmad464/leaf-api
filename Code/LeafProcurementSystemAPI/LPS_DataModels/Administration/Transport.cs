using LPS_DataModels.WareHouseMgt;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Administration
{
    public class Transport :IBasic
    {
        public int Id { get; set; }
        public string TransportMode { get; set; }
        public bool IsSync { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GTN> GTNs { get; set; }
    }
}

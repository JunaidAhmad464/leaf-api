using LPS_DataModels.WareHouseMgt;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class WareHouse
    {

        public int WareHouseId { get; set; }
        public string WareHouseCode { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool IsSync { get; set; }

        public int TypeId { get; set; }
        public int GLTId { get; set; }

        public Type Type { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GTN> GTNs { get; set; }


    }
}

using LPS_DataModels.Procurement;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Grower : IBasic
    {
        public int GrowerID { get; set; }
        public string GrowerCode { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string CNIC { get; set; }
        public string Contact { get; set; }
        public float MaxWeight { get; set; }
        public string Address { get; set; }
        public bool IsSync { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }


        public ICollection<BaleRegistration> BaleRegistrations { get; set; }


        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public bool? DeActivate { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Company: IBasic
    {
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        public string CompanyPhone { get; set; }
        public string CompnayAddress { get; set; }
        public bool IsSync { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public ICollection<CompanySignatory> CompanySignatories { get; set; }
        public ICollection<Location> Locations { get; set; }
    }
}

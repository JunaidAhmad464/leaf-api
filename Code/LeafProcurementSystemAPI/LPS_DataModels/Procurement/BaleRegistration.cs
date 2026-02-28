using LPS_DataModels.Administration;
using LPS_DataModels.Setup;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Procurement
{
    public class BaleRegistration : IBasic
    {
        public int BaleRegistrationId { get; set; }
        public string RegistrationCode { get; set; }
        public int BalesInLot { get; set; }
        public DateTime BusinessDay { get; set; }
        public string Status { get; set; }
        public bool IsSync { get; set; }
        public DateTime PurchaseDate { get; set; }

        public int DayOpenId { get; set; }
        public DayOpen DayOpen { get; set; }

        public int LocationId { get; set; }
        public Location Location { get; set; }

        public int GrowerID { get; set; }
        public Grower Grower { get; set; }

        
        public ICollection<BaleRegistrationBarCode> BaleRegistrationBarCodes { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
    }
}

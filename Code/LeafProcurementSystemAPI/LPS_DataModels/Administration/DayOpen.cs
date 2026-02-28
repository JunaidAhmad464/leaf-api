using LPS_DataModels.Procurement;
using LPS_DataModels.Setup;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Administration
{
    public class DayOpen
    {
        public int Id { get; set; }
        public DateTime CurrentDate { get; set; }
        public DateTime DueDate { get; set; }
        public int PaymentModeId { get; set; }
        public PaymentMode PaymentMode { get; set; }
        public int LocationHubId { get; set; }
        public LocationHub LocationHub { get; set; }
        public bool IsOpen { get; set; }
        public int OpenBy { get; set; }
        public int CloseBy { get; set; }
        public bool IsSync { get; set; }
        public int? BankId { get; set; }
        public int? BranchId { get; set; }
        public int? AccountId { get; set; }

        public ICollection<BaleRegistration> BaleRegistrations { get; set; }
    }
}

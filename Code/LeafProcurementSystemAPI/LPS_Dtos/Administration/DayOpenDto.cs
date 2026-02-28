using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Administration
{
    public class DayOpenDto
    {
        public int Id { get; set; }
        public DateTime CurrentDate { get; set; }
        public DateTime DueDate { get; set; }
        public int PaymentModeId { get; set; }
        public int LocationHubId { get; set; }
        public string LocationHubName { get; set; }
        public string PaymentMode { get; set; }
        public bool IsOpen { get; set; }
        public int OpenBy { get; set; }
        public int CloseBy { get; set; }
        public string LocationType { get; set; }
        public int? BankId { get; set; }
        public int? BranchId { get; set; }
        public int? AccountId { get; set; }
    }
}

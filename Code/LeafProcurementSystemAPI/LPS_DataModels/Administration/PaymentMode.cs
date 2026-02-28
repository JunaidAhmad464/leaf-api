using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Administration
{
    public class PaymentMode
    {
        public int Id { get; set; }
        public string Mode { get; set; }
        public bool IsSync { get; set; }
        public ICollection<DayOpen> DayOpens { get; set; }
    }
}

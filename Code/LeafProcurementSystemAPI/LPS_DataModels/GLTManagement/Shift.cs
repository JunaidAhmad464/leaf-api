using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.GLTManagement
{
    public class Shift
    {
        public int ShiftId { get; set; }
        public string ShiftLabel { get; set; }
        public bool IsSync { get; set; }

        public ICollection<ProcessOrder> ProcessOrders { get; set; }
    }
}

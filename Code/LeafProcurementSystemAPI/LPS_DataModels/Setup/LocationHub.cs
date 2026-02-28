using LPS_DataModels.Administration;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class LocationHub
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string Label { get; set; }
        public int LocationId { get; set; }
        public bool IsSync { get; set; }

        public ICollection<DayOpen> DayOpens { get; set; }
    }
}

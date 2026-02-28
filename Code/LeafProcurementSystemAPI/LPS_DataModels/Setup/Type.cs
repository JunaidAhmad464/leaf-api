using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class Type 
    {

        public int TypeId { get; set; }
        public string Name { get; set; }
        public bool IsSync { get; set; }

        public ICollection<WareHouse> WareHouses { get; set; }

    }
}

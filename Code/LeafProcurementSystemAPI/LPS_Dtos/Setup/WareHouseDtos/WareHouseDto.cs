using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.WareHouseDtos
{
    public class WareHouseDto
    {
        public int WareHouseId { get; set; }
        public string WareHouseCode { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public int GltId { get; set; }
    }
}

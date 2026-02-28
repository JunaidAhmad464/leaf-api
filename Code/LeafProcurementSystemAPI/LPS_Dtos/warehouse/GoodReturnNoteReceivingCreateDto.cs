using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GoodReturnNoteReceivingCreateDto
    {
        public string GoodReturnNoteReceivingCode { get; set; }
        public string DispatchLocation { get; set; }
        public string ReceiveLocation { get; set; }
        public string ReceiveDate { get; set; }
        public int DispatchLocationId { get; set; }
        public int ReceiveLocationId { get; set; }
        public int GoodReturnNoteId { get; set; }
        public List<GoodReturnNoteCreateDetailDto> BarCodeList { get; set; }
    }
}

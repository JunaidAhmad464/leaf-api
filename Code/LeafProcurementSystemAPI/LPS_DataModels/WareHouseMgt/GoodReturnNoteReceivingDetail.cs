using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GoodReturnNoteReceivingDetail
    {
        public int Id { get; set; }
        public string BarCode { get; set; }
        public bool IsSync { get; set; }
        public int GoodReturnNoteReceivingId { get; set; }
        public GoodReturnNoteReceiving GoodReturnNoteReceiving { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GoodReturnNoteDetail
    {
        public int Id { get; set; }
        public string BarCode { get; set; }
        public bool IsSync { get; set; }
        public int GoodReturnNoteId { get; set; }
        public GoodReturnNote GoodReturnNote { get; set; }
    }
}

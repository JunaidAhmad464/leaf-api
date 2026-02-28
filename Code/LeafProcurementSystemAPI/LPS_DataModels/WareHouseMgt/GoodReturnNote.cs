using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GoodReturnNote
    {
        public int GoodReturnNoteId { get; set; }
        public string GoodReturnNoteCode { get; set; }
        public string DispatchLocation { get; set; }
        public string ReceiveLocation { get; set; }
        public string DispatchDate { get; set; }
        public int DispatchLocationId { get; set; }
        public int ReceiveLocationId { get; set; }
        public bool IsReceived { get; set; }
        public bool IsSync { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GoodReturnNoteDetail> GoodReturnNoteDetails { get; set; }
        public ICollection<GoodReturnNoteReceiving> GoodReturnNoteReceivings { get; set; }
    }
}

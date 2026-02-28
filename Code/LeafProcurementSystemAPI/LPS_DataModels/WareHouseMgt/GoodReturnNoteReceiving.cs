using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.WareHouseMgt
{
    public class GoodReturnNoteReceiving: IBasic
    {
        public int GoodReturnNoteReceivingId { get; set; }
        public string GoodReturnNoteReceivingCode { get; set; }
        public string DispatchLocationFrom { get; set; }
        public string ReceiveLocationIn { get; set; }
        public string ReceivingDate { get; set; }
        public int DispatchLocationFromId { get; set; }
        public int ReceiveLocationInId { get; set; }
        public bool IsSync { get; set; }

        public int GoodReturnNoteId { get; set; }
        public GoodReturnNote GoodReturnNote { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<GoodReturnNoteReceivingDetail> GoodReturnNoteReceivingDetails { get; set; }
    }
}

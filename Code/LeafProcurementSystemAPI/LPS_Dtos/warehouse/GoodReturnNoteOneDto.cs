using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GoodReturnNoteOneDto
    {
        public int GoodReturnNoteId { get; set; }
        public string GoodReturnNoteCode { get; set; }
        public string DispatchLocation { get; set; }
        public string ReceiveLocation { get; set; }
        public string DispatchDate { get; set; }
        public int DispatchLocationId { get; set; }
        public int ReceiveLocationId { get; set; }
        public List<GoodReturnNoteDetailDto> Details { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GoodReturnNoteDetailDto
    {
        public int Id { get; set; }
        public string BarCode { get; set; }
        public bool IsScanned { get; set; }
    }
}

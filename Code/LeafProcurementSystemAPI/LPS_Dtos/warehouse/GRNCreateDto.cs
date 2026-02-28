using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.warehouse
{
    public class GRNCreateDto
    {
        public string GrnCode { get; set; }
        public DateTime GrnDate { get; set; }
        public string FromLocation { get; set; }
        public int  FromLocationId { get; set; }
        public string CurrentLocation { get; set; }
        public int  CurrentLocationId { get; set; }
        public int GtnId { get; set; }
        public List<GRNCreateDetailDto> ScannedBarCodes { get; set; }
    }
}

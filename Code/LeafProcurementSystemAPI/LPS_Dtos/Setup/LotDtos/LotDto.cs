using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.LotDtos
{
    public class LotDto
    {

        public int LotId { get; set; }

        public float LotSize { get; set; }

        public string BarcodeLength { get; set; }

        public float ActiveLotSize { get; set; }

        public string Description { get; set; }

        public int LocationId { get; set; }
        public DateTime LotDate { get; set; }

    }
}

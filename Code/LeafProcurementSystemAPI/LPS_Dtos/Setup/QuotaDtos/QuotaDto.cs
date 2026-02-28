using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.QuotaDtos
{
    public class QuotaDto
    {
        public int QuotaId { get; set; }

        public int LocationId { get; set; }

        public float BaleMinimum { get; set; }

        public float BaleMaximum { get; set; }
        public string LocationName { get; set; }

    }
}

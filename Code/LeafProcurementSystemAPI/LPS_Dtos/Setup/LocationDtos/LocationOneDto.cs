using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Dtos.Setup.LocationDtos
{
    public class LocationOneDto
    {
        public int LocationId { get; set; }
        public string LocationCode { get; set; }

        public string Name { get; set; }
        public string Phone { get; set; }
        public string ContactPerson { get; set; }
        public string Village { get; set; }
        public DateTime ActivationDate { get; set; }
        public string Address { get; set; }
        public string BaseUrl { get; set; }
        public string Signature { get; set; }
        public int? Qoutient { get; set; }
        public decimal? Frieght { get; set; }

        public int CompanyId { get; set; }
        public int BankId { get; set; }
        public int BranchId { get; set; }
        public int BankAccountId { get; set; }
    }
}

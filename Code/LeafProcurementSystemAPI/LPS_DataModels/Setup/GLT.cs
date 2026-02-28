using LPS_DataModels.GLTManagement;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels.Setup
{
    public class GLT: IBasic
    {
        public int Id { get; set; }
        public string GLTCode { get; set; }
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool IsSync { get; set; }
        public float? MaximumWeightLimit { get; set; }

        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }

        public ICollection<ProcessOrder> ProcessOrders { get; set; }
        public ICollection<GLTGrade> GLTGrades { get; set; }
    }
}

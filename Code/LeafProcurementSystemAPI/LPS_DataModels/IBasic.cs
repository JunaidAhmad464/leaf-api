using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_DataModels
{
    public interface IBasic 
    {
        int CreatedBy { get; set; }
        int? UpdatedBy { get; set; }
        DateTime CreatedOn { get; set; }
        DateTime? UpdatedOn { get; set; }
        bool IsDeleted { get; set; }
        bool IsActive { get; set; }
    }
}

using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class PrizedLeafDispatchMap : IEntityTypeConfiguration<PrizedLeafDispatch>
    {
        public void Configure(EntityTypeBuilder<PrizedLeafDispatch> builder)
        {
            builder.HasKey(x => x.PrizedLeafDispatchId);
            builder.Property(x => x.PrizedLeafDispatchId);
            builder.Property(x => x.PrizedLeafDispatchCode).HasColumnName("PrizedLeafDispatchCode").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.DispatchFrom).HasColumnName("DispatchFrom").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.DispatchFromId).HasColumnName("DispatchFromId").IsRequired(true); 
            builder.Property(x => x.ReceiveIn).HasColumnName("ReceiveIn").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ReceiveInId).HasColumnName("ReceiveInId").IsRequired(true);
            builder.Property(x => x.DispatchDate).HasColumnName("DispatchDate");
            builder.Property(x => x.TSANumber).HasColumnName("TSANumber").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.TruckNumber).HasColumnName("TruckNumber").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.DriverCNIC).HasColumnName("DriverCNIC").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");
        }
    }
}

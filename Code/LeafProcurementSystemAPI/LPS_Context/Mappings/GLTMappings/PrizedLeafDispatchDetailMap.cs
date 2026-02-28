using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class PrizedLeafDispatchDetailMap : IEntityTypeConfiguration<PrizedLeafDispatchDetail>
    {
        public void Configure(EntityTypeBuilder<PrizedLeafDispatchDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.Nos).HasColumnName("Nos").IsRequired(true);
            builder.Property(x => x.Weight).HasColumnName("Weight").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.HasOne(x => x.PrizedLeafDispatch).WithMany(x => x.PrizedLeafDispatchDetails).HasForeignKey(x => x.PrizedLeafDispatchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.MaterialType).WithMany(x => x.PrizedLeafDispatchDetails).HasForeignKey(x => x.MaterialTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.PrizedGrade).WithMany(x => x.PrizedLeafDispatchDetails).HasForeignKey(x => x.PrizedGradeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Packing).WithMany(x => x.PrizedLeafDispatchDetails).HasForeignKey(x => x.PackingId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

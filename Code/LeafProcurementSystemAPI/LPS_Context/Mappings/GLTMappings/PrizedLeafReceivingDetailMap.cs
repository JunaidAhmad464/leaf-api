using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class PrizedLeafReceivingDetailMap : IEntityTypeConfiguration<PrizedLeafReceivingDetail>
    {
        public void Configure(EntityTypeBuilder<PrizedLeafReceivingDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.Nos).HasColumnName("Nos").IsRequired(true);
            builder.Property(x => x.Weight).HasColumnName("Weight").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.HasOne(x => x.PrizedLeafReceiving).WithMany(x => x.PrizedLeafReceivingDetails).HasForeignKey(x => x.PrizedLeafReceivingId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.MaterialType).WithMany(x => x.PrizedLeafReceivingDetails).HasForeignKey(x => x.MaterialTypeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.PrizedGrade).WithMany(x => x.PrizedLeafReceivingDetails).HasForeignKey(x => x.PrizedGradeId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Packing).WithMany(x => x.PrizedLeafReceivingDetails).HasForeignKey(x => x.PackingId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

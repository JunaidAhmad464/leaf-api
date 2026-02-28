using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GTNDetailMap : IEntityTypeConfiguration<GTNDetail>
    {
        public void Configure(EntityTypeBuilder<GTNDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.BaleBarCode).HasColumnName("BaleBarCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.LotCode).HasColumnName("LotCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.Grade).HasColumnName("Grade").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.ReClassifiedGrade).HasColumnName("ReClassifiedGrade").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.Weight).HasColumnName("Weight").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.HasOne(x => x.GTN).WithMany(x => x.GTNDetails).HasForeignKey(x => x.GTNId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

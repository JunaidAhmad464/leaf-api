using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GRNDetailMap : IEntityTypeConfiguration<GRNDetail>
    {
        public void Configure(EntityTypeBuilder<GRNDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.BarCode).HasColumnName("BarCode").HasMaxLength(30).IsRequired(true);
            builder.Property(x => x.ReWeightment).HasColumnName("ReWeightment");
            builder.Property(x => x.IsIssued).HasColumnName("IsIssued");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.HasOne(x => x.GRN).WithMany(x => x.GRNDetails).HasForeignKey(x => x.GRNId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}

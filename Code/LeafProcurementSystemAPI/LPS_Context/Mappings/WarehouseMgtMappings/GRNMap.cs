using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GRNMap : IEntityTypeConfiguration<GRN>
    {
        public void Configure(EntityTypeBuilder<GRN> builder)
        {
            builder.HasKey(x => x.GRNId);
            builder.Property(x => x.GRNId);
            builder.Property(x => x.GRNCode).HasColumnName("GRNCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.GRNDate).HasColumnName("GRNDate").IsRequired(true);
            builder.Property(x => x.FromLocation).HasColumnName("FromLocation").HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.CurrentLocation).HasColumnName("CurrentLocation").HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.FromLocationId).HasColumnName("FromLocationId");
            builder.Property(x => x.CurrentLocationId).HasColumnName("CurrentLocationId");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.GTN).WithMany(x => x.GRNs).HasForeignKey(x => x.GTNId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

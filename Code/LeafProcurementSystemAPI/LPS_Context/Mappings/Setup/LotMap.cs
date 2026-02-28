using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class LotMap : IEntityTypeConfiguration<Lot>
    {
        public void Configure(EntityTypeBuilder<Lot> builder)
        {
            builder.HasKey(x => x.LotId);
            builder.Property(x => x.LotId);
            builder.Property(x => x.LotSize).HasColumnName("LotSize").IsRequired(true);
            builder.Property(x => x.BarcodeLength).HasColumnName("BarcodeLength").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.ActiveLotSize).HasColumnName("ActiveLotSize").IsRequired(true);
            builder.Property(x => x.Description).HasColumnName("Description").HasMaxLength(2000);
            builder.Property(x => x.LotDate).HasColumnName("LotDate").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Location).WithMany(x => x.Lots).HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class QuotaMap : IEntityTypeConfiguration<Quota>
    {
        public void Configure(EntityTypeBuilder<Quota> builder)
        {
            builder.HasKey(x => x.QuotaId);
            builder.Property(x => x.QuotaId);
            builder.Property(x => x.BaleMinimum).HasColumnName("BaleMinimum").IsRequired(true);
            builder.Property(x => x.BaleMaximum).HasColumnName("BaleMaximum").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Location).WithMany(x => x.Quotas).HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}

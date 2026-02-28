using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class ShedMap : IEntityTypeConfiguration<Shed>
    {
        public void Configure(EntityTypeBuilder<Shed> builder)
        {

            builder.HasKey(x => x.ShedId);
            builder.Property(x => x.ShedId);
            builder.Property(x => x.ShedCode).HasColumnName("ShedCode").HasMaxLength(5).IsRequired(true);
            builder.Property(x => x.ShedDescription).HasColumnName("ShedDescription").HasMaxLength(2000).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Location).WithMany(x => x.Sheds).HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

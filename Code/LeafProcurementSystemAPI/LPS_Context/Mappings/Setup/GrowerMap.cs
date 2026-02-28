using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    class GrowerMap : IEntityTypeConfiguration<Grower>
    {
        public void Configure(EntityTypeBuilder<Grower> builder)
        {

            builder.HasKey(x => x.GrowerID);
            builder.Property(x => x.GrowerID);

            builder.Property(x => x.GrowerCode).HasColumnName("GrowerCode").HasMaxLength(500).IsRequired(true);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.FatherName).HasColumnName("FatherName").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.CNIC).HasColumnName("CNIC").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.Contact).HasColumnName("Contact").HasMaxLength(20);
            builder.Property(x => x.MaxWeight).HasColumnName("MaxWeight").HasMaxLength(50);
            builder.Property(x => x.Address).HasColumnName("Address").HasMaxLength(2000);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Location).WithMany(x => x.Growers).HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

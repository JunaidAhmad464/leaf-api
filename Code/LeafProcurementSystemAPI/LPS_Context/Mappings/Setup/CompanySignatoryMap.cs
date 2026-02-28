using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class CompanySignatoryMap : IEntityTypeConfiguration<CompanySignatory>
    {
        public void Configure(EntityTypeBuilder<CompanySignatory> builder)
        {
            builder.HasKey(x => x.SignatoryId);
            builder.Property(x => x.SignatoryId);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.Designation).HasColumnName("Designation").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ImageUrl).HasColumnName("ImageUrl").HasMaxLength(2000).IsRequired(false);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Company).WithMany(x => x.CompanySignatories).HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

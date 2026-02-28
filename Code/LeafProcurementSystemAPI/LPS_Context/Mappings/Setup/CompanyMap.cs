using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class CompanyMap : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.HasKey(x => x.CompanyId);
            builder.Property(x => x.CompanyId);
            builder.Property(x => x.CompanyCode).HasColumnName("CompanyCode").HasMaxLength(10).IsRequired(true);
            builder.Property(x => x.CompanyName).HasColumnName("CompanyName").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.CompanyPhone).HasColumnName("CompanyPhone").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.CompnayAddress).HasColumnName("CompanyAddress").HasMaxLength(500).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");
        }
    }
}

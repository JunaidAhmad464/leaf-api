using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class GLTMap : IEntityTypeConfiguration<GLT>
    {
        public void Configure(EntityTypeBuilder<GLT> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.GLTCode).HasColumnName("GLTCode").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ContactPerson).HasColumnName("ContactPerson").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.PhoneNumber).HasColumnName("PhoneNumber").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.Address).HasColumnName("Address").HasMaxLength(2000);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.Property(x => x.MaximumWeightLimit).HasColumnName("MaximumWeightLimit").IsRequired(false);

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");
        }
    }
}

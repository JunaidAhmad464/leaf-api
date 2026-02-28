using LPS_DataModels.UserPermissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.UserPermissionMappings
{
    public class MenuMap : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            builder.HasKey(x => x.MenuId);
            builder.Property(x => x.MenuId);
            builder.Property(x => x.Title).HasColumnName("Title").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.Icon).HasColumnName("Icon").HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.Page).HasColumnName("Page").HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.ParentId).HasColumnName("ParentId").HasMaxLength(10).IsRequired(false);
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

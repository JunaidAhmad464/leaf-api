using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class WareHouseMap : IEntityTypeConfiguration<WareHouse>
    {
        public void Configure(EntityTypeBuilder<WareHouse> builder)
        {
            builder.HasKey(x => x.WareHouseId);
            builder.Property(x => x.WareHouseId);
            builder.Property(x => x.WareHouseCode).HasColumnName("WareHouseCode").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ContactPerson).HasColumnName("ContactPerson").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.PhoneNumber).HasColumnName("PhoneNumber").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.Address).HasColumnName("Address").HasMaxLength(2000);
            builder.Property(x => x.GLTId).HasColumnName("GLTId");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");


            builder.HasOne(x => x.Type).WithMany(x => x.WareHouses).HasForeignKey(x => x.TypeId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}

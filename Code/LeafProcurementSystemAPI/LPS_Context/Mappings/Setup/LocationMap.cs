using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class LocationMap : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {

            builder.HasKey(x => x.LocationId);
            builder.Property(x => x.LocationId);
            builder.Property(x => x.LocationCode).HasColumnName("LocationCode").IsRequired(true);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.Phone).HasColumnName("Phone").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.ContactPerson).HasColumnName("ContactPerson").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.Village).HasColumnName("Village").HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.ActivationDate).HasColumnName("ActivationDate").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.Property(x => x.Address).HasColumnName("Address").HasMaxLength(2000).IsRequired(false);
            builder.Property(x => x.Signature).HasColumnName("Signature").HasMaxLength(2000).IsRequired(false);
            builder.Property(x => x.Qoutient).HasColumnName("Qoutient").IsRequired(false);
            builder.Property(x => x.Frieght).HasColumnName("Frieght").HasColumnType("decimal(18,2)").IsRequired(false);
            
            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Bank).WithMany(x => x.Locations).HasForeignKey(x => x.BankId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.BankBranch).WithMany(x => x.Locations).HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Company).WithMany(x => x.Locations).HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.BankAccount).WithMany(x => x.Locations).HasForeignKey(x => x.BankAccountId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}

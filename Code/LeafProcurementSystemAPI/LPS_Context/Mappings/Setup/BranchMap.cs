using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    class BranchMap : IEntityTypeConfiguration<BankBranch>
    {
        public void Configure(EntityTypeBuilder<BankBranch> builder)
        {

            builder.HasKey(x => x.BranchID);
            builder.Property(x => x.BranchName).HasColumnName("BranchName").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.Address).HasColumnName("Address").HasMaxLength(1000).IsRequired(true);
            builder.Property(x => x.Phone).HasColumnName("Phone").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.ContactPerson).HasColumnName("ContactPerson").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.BranchManager).HasColumnName("BranchManager").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");


            builder.HasOne(x => x.Bank).WithMany(x => x.BankBranches).HasForeignKey(x => x.BankID).OnDelete(DeleteBehavior.Restrict);




        }
    }
}

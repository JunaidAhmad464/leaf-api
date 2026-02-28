using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    class AccountMap : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.HasKey(x => x.AccountID);
            builder.Property(x => x.AccountNumber).HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.AccountStartDate);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Bank).WithMany(x => x.BankAccounts).HasForeignKey(x => x.BankID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.BankBranch).WithMany(x => x.BankAccounts).HasForeignKey(x => x.BranchID).OnDelete(DeleteBehavior.Cascade);




        }
    }
}

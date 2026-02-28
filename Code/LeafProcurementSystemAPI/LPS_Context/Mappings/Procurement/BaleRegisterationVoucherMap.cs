using LPS_DataModels.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Procurement
{
    public class BaleRegisterationVoucherMap : IEntityTypeConfiguration<BaleRegisterationVoucher>
    {
        public void Configure(EntityTypeBuilder<BaleRegisterationVoucher> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.VoucherCode).HasColumnName("VoucherCode").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.GrowerCode).HasColumnName("GrowerCode").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.GrowerName).HasColumnName("GrowerName").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.GrowerFather).HasColumnName("GrowerFather").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.GrowerCnic).HasColumnName("GrowerCnic").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.CompanyName).HasColumnName("CompanyName").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.Village).HasColumnName("Village").HasMaxLength(1000).IsRequired(false);
            builder.Property(x => x.PurchaseDate).HasColumnName("PurchaseDate");
            builder.Property(x => x.DueDate).HasColumnName("DueDate");
            builder.Property(x => x.PaymentMode).HasColumnName("PaymentMode").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.PaymentScheme).HasColumnName("PaymentScheme").HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.PurchaseCenter).HasColumnName("PurchaseCenter").HasMaxLength(1000).IsRequired(true);
            builder.Property(x => x.LotNo).HasColumnName("LotNo").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.TotalAmount).HasColumnName("TotalAmount").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.Status).HasColumnName("Status").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.CashierName).HasColumnName("CashierName").HasMaxLength(200);
            builder.Property(x => x.CashierId).HasColumnName("CashierId");
            builder.Property(x => x.PaidDate).HasColumnName("PaidDate");
            builder.Property(x => x.EncashmentDate).HasColumnName("EncashmentDate");
            builder.Property(x => x.AmountPaid).HasColumnName("AmountPaid").HasColumnType("decimal(18,2)");
            builder.Property(x => x.Variance).HasColumnName("Variance").HasColumnType("decimal(18,2)");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.Property(x => x.CancelReason).HasColumnName("CancelReason");
            builder.Property(x => x.StationaryNo).HasColumnName("StationaryNo").IsRequired(false);
            builder.Property(x => x.TransportCharges).HasColumnType("decimal(18,2)").IsRequired(false);
            builder.Property(x => x.Freight).HasColumnType("decimal(18,2)").IsRequired(false);


            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Bank).WithMany(x => x.BaleRegisterationVouchers).HasForeignKey(x => x.BankId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.BankBranch).WithMany(x => x.BaleRegisterationVouchers).HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.BankAccount).WithMany(x => x.BaleRegisterationVouchers).HasForeignKey(x => x.AccountId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

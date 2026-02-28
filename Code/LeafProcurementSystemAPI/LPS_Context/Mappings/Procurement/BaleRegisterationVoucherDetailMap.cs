using LPS_DataModels.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Procurement
{
    public class BaleRegisterationVoucherDetailMap : IEntityTypeConfiguration<BaleRegistrationVoucherDetail>
    {
        public void Configure(EntityTypeBuilder<BaleRegistrationVoucherDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.BaleBarCode).HasColumnName("BaleBarCode").IsRequired(true);
            builder.Property(x => x.Grade).HasColumnName("Grade").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.GradeRate).HasColumnName("GradeRate");
            builder.Property(x => x.NetWeight).HasColumnName("NetWeight");
            builder.Property(x => x.Amount).HasColumnName("Amount").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.HasOne(x => x.BaleRegisterationVoucher).WithMany(x => x.BaleRegistrationVoucherDetails).HasForeignKey(x => x.BaleRegistrationVoucherId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}

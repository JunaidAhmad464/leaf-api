using LPS_DataModels.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Procurement
{
    public class VoucherReprintReasonMap : IEntityTypeConfiguration<VoucherReprintReason>
    {
        public void Configure(EntityTypeBuilder<VoucherReprintReason> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.Reason).HasColumnName("Reason").HasMaxLength(2000).IsRequired(true);
            builder.Property(x => x.RePrintedOn).HasColumnName("RePrintedOn").IsRequired(true);
            builder.Property(x => x.PrintedBy).HasColumnName("PrintedBy").IsRequired(true);

            builder.HasOne(x => x.BaleRegisterationVoucher).WithMany(x => x.VoucherReprintReasons).HasForeignKey(x => x.VoucherId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

using LPS_DataModels.AuditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.AuditMappings
{
    public class GoodsReceiveAuditDetailMap : IEntityTypeConfiguration<GoodsReceiveAuditDetail>
    {
        public void Configure(EntityTypeBuilder<GoodsReceiveAuditDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.BarCode).HasColumnName("BarCode").HasMaxLength(30).IsRequired(true);
            builder.Property(x => x.ReWeightment).HasColumnName("ReWeightment");
            builder.Property(x => x.WeightDifference).HasColumnName("WeightDifference");
            builder.Property(x => x.Comment).HasColumnName("Comment");

            builder.HasOne(x => x.GoodsReceiveAudit).WithMany(x => x.GoodsReceiveAuditDetails).HasForeignKey(x => x.GoodsReceiveAuditId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

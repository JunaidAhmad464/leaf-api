using LPS_DataModels.AuditManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.AuditMappings
{
    public class GoodsReceiveAuditMap : IEntityTypeConfiguration<GoodsReceiveAudit>
    {
        public void Configure(EntityTypeBuilder<GoodsReceiveAudit> builder)
        {
            builder.HasKey(x => x.GoodsReceiveAuditId);
            builder.Property(x => x.GoodsReceiveAuditId);
            builder.Property(x => x.GoodsReceiveAuditCode).HasColumnName("GoodsReceiveAuditCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.GoodsReceiveAuditDate).HasColumnName("GoodsReceiveAuditDate").IsRequired(true);
            builder.Property(x => x.FromLocation).HasColumnName("FromLocation").HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.CurrentLocation).HasColumnName("CurrentLocation").HasMaxLength(100).IsRequired(false);
            builder.Property(x => x.FromLocationId).HasColumnName("FromLocationId");
            builder.Property(x => x.CurrentLocationId).HasColumnName("CurrentLocationId");
            builder.Property(x => x.TotalPhysicalCount).HasColumnName("TotalPhysicalCount");
            builder.Property(x => x.TotalBalesDispatch).HasColumnName("TotalBalesDispatch");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.GTN).WithMany(x => x.GoodsReceiveAudits).HasForeignKey(x => x.GTNId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

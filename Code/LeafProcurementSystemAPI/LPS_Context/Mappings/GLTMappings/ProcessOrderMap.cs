using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class ProcessOrderMap : IEntityTypeConfiguration<ProcessOrder>
    {
        public void Configure(EntityTypeBuilder<ProcessOrder> builder)
        {
            builder.HasKey(x => x.ProcessOrderId);
            builder.Property(x => x.ProcessOrderId);
            builder.Property(x => x.ProcessOrderCode).HasColumnName("ProcessOrderCode").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ProductionDate).HasColumnName("ProductionDate").IsRequired(true);
            builder.Property(x => x.GreenInput).HasColumnName("GreenInput").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.LaminaOutPut).HasColumnName("LaminaOutPut").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.StemOutPut).HasColumnName("StemOutPut").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.ByProductOutPut).HasColumnName("ByProductOutPut").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.Status).HasColumnName("Status").IsRequired(true);
            builder.Property(x => x.IsIssued).HasColumnName("IsIssued");
            builder.Property(x => x.IsReceived).HasColumnName("IsReceived");
            builder.Property(x => x.ProductionType).HasColumnName("ProductionType");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Shift).WithMany(x => x.ProcessOrders).HasForeignKey(x => x.ShiftId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.GLT).WithMany(x => x.ProcessOrders).HasForeignKey(x => x.GLTId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}

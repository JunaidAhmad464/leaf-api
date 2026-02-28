using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class PrizedLeafReceivingMap : IEntityTypeConfiguration<PrizedLeafReceiving>
    {
        public void Configure(EntityTypeBuilder<PrizedLeafReceiving> builder)
        {
            builder.HasKey(x => x.PrizedLeafReceivingId);
            builder.Property(x => x.PrizedLeafReceivingId);
            builder.Property(x => x.PrizedLeafReceivingCode).HasColumnName("PrizedLeafReceivingCode").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ReceivedBy).HasColumnName("ReceivedBy").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ReceivedById).HasColumnName("ReceivedById").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.ProcessOrder).WithMany(x => x.PrizedLeafReceivings).HasForeignKey(x => x.ProcessOrderId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

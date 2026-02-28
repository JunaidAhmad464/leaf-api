using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GoodReturnNoteReceivingMap : IEntityTypeConfiguration<GoodReturnNoteReceiving>
    {
        public void Configure(EntityTypeBuilder<GoodReturnNoteReceiving> builder)
        {
            builder.HasKey(x => x.GoodReturnNoteReceivingId);
            builder.Property(x => x.GoodReturnNoteReceivingId);
            builder.Property(x => x.GoodReturnNoteReceivingCode).HasColumnName("GoodReturnNoteReceivingCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.DispatchLocationFrom).HasColumnName("DispatchLocationFrom").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ReceiveLocationIn).HasColumnName("ReceiveLocationIn").HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.DispatchLocationFromId).HasColumnName("DispatchLocationFromId");
            builder.Property(x => x.ReceiveLocationInId).HasColumnName("ReceiveLocationInId");
            builder.Property(x => x.ReceivingDate).HasColumnName("ReceivingDate");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.GoodReturnNote).WithMany(x => x.GoodReturnNoteReceivings).HasForeignKey(x => x.GoodReturnNoteId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

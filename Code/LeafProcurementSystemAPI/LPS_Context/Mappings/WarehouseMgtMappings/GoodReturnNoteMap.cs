using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GoodReturnNoteMap : IEntityTypeConfiguration<GoodReturnNote>
    {
        public void Configure(EntityTypeBuilder<GoodReturnNote> builder)
        {
            builder.HasKey(x => x.GoodReturnNoteId);
            builder.Property(x => x.GoodReturnNoteId);
            builder.Property(x => x.GoodReturnNoteCode).HasColumnName("GoodReturnNoteCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.DispatchLocation).HasColumnName("DispatchLocation").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ReceiveLocation).HasColumnName("ReceiveLocation").HasMaxLength(200).IsRequired(false);
            builder.Property(x => x.DispatchLocationId).HasColumnName("DispatchLocationId");
            builder.Property(x => x.ReceiveLocationId).HasColumnName("ReceiveLocationId");
            builder.Property(x => x.DispatchDate).HasColumnName("DispatchDate");
            builder.Property(x => x.IsReceived).HasColumnName("IsReceived");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");
        }
    }
}

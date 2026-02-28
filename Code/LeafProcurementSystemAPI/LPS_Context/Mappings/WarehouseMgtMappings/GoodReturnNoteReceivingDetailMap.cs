using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GoodReturnNoteReceivingDetailMap : IEntityTypeConfiguration<GoodReturnNoteReceivingDetail>
    {
        public void Configure(EntityTypeBuilder<GoodReturnNoteReceivingDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.BarCode).HasColumnName("BarCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.HasOne(x => x.GoodReturnNoteReceiving).WithMany(x => x.GoodReturnNoteReceivingDetails).HasForeignKey(x => x.GoodReturnNoteReceivingId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

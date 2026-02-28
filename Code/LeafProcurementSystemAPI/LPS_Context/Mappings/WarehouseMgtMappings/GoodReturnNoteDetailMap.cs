using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GoodReturnNoteDetailMap : IEntityTypeConfiguration<GoodReturnNoteDetail>
    {
        public void Configure(EntityTypeBuilder<GoodReturnNoteDetail> builder)
        {

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.BarCode).HasColumnName("BarCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.HasOne(x => x.GoodReturnNote).WithMany(x => x.GoodReturnNoteDetails).HasForeignKey(x => x.GoodReturnNoteId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

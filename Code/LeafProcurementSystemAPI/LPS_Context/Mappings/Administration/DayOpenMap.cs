using LPS_DataModels.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Administration
{
    public class DayOpenMap : IEntityTypeConfiguration<DayOpen>
    {
        public void Configure(EntityTypeBuilder<DayOpen> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.CurrentDate).HasColumnName("CurrentDate").IsRequired(true);
            builder.Property(x => x.DueDate).HasColumnName("DueDate").IsRequired(true);
            builder.Property(x => x.IsOpen).HasColumnName("IsOpen");
            builder.Property(x => x.OpenBy).HasColumnName("OpenBy");
            builder.Property(x => x.CloseBy).HasColumnName("CloseBy");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.HasOne(x => x.LocationHub).WithMany(x => x.DayOpens).HasForeignKey(x => x.LocationHubId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.PaymentMode).WithMany(x => x.DayOpens).HasForeignKey(x => x.PaymentModeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

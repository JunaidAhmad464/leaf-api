using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class LocationHubMap : IEntityTypeConfiguration<LocationHub>
    {
        public void Configure(EntityTypeBuilder<LocationHub> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.Type).HasColumnName("Type").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.Label).HasColumnName("Label").HasMaxLength(300).IsRequired(true);
            builder.Property(x => x.LocationId).HasColumnName("LocationId").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
        }
    }
}

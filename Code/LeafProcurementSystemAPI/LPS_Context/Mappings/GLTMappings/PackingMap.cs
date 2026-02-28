using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class PackingMap : IEntityTypeConfiguration<Packing>
    {
        public void Configure(EntityTypeBuilder<Packing> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.Label).HasColumnName("Label").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
        }
    }
}

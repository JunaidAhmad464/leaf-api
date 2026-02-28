using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class ShiftMap : IEntityTypeConfiguration<Shift>
    {
        public void Configure(EntityTypeBuilder<Shift> builder)
        {
            builder.HasKey(x => x.ShiftId);
            builder.Property(x => x.ShiftId);
            builder.Property(x => x.ShiftLabel).HasColumnName("ShiftLabel").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
        }
    }
}

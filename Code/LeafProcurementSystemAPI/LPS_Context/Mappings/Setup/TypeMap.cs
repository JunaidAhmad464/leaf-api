using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using WType = LPS_DataModels.Setup.Type;
namespace LPS_Context.Mappings.Setup
{
    public class TypeMap : IEntityTypeConfiguration<WType>
    {
        public void Configure(EntityTypeBuilder<WType> builder)
        {
            builder.HasKey(x => x.TypeId);
            builder.Property(x => x.TypeId);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
        }
    }
}

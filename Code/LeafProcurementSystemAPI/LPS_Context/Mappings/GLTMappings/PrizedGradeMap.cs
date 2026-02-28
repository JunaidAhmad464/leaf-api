using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class PrizedGradeMap: IEntityTypeConfiguration<PrizedGrade>
    {
        public void Configure(EntityTypeBuilder<PrizedGrade> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
        }
    }
}

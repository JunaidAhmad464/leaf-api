using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class GLTSubGradeMap : IEntityTypeConfiguration<GLTSubGrade>
    {
        public void Configure(EntityTypeBuilder<GLTSubGrade> builder)
        {
            builder.HasKey(x => x.SubGradeId);
            builder.Property(x => x.SubGradeId);
            builder.Property(x => x.SubGradeDescription).HasColumnName("SubGradeDescription").HasMaxLength(1000).IsRequired(true);
            builder.Property(x => x.SubGradeRate).HasColumnName("SubGradeRate").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.GLTGrade).WithMany(x => x.GLTSubGrades).HasForeignKey(x => x.GradeId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

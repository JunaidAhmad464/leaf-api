using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class GLTGradeMap : IEntityTypeConfiguration<GLTGrade>
    {
        public void Configure(EntityTypeBuilder<GLTGrade> builder)
        {
            builder.HasKey(x => x.GradeId);
            builder.Property(x => x.GradeId);
            builder.Property(x => x.GradeDescription).HasColumnName("GradeDescription").HasMaxLength(2000).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.GLT).WithMany(x => x.GLTGrades).HasForeignKey(x => x.GLTId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

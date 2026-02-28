using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
    public class SubGradeMap : IEntityTypeConfiguration<SubGrade>
    {
        public void Configure(EntityTypeBuilder<SubGrade> builder)
        {

            builder.HasKey(x => x.SubGradeID);
            builder.Property(x => x.SubGradeID);
            builder.Property(x => x.SubGradeDescription).HasColumnName("Sub Grade Description").HasMaxLength(1000).IsRequired(true);
            builder.Property(x => x.SubGradeRate).HasColumnName("Sub Grade Rate").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");


            builder.HasOne(x => x.Grade).WithMany(x => x.SubGrades).HasForeignKey(x => x.GradeID).OnDelete(DeleteBehavior.Restrict);



        }
    }
}

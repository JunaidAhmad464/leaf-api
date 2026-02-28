using LPS_DataModels.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Procurement
{
    class BaleRegistrationBarCodeMap : IEntityTypeConfiguration<BaleRegistrationBarCode>
    {
        public void Configure(EntityTypeBuilder<BaleRegistrationBarCode> builder)
        {
            builder.HasKey(x => x.BaleBarCodeId);
            builder.Property(x => x.BaleBarCodeId);
            builder.Property(x => x.BaleBarcode).HasColumnName("BaleBarcode").IsRequired(true);
            builder.Property(x => x.Weight).HasColumnName("Weight");
            builder.Property(x => x.ReClassifiedGrade).HasColumnName("ReClassifiedGrade").HasMaxLength(50);
            builder.Property(x => x.GradeId).HasColumnName("GradeId");
            builder.Property(x => x.Grade).HasColumnName("Grade").HasMaxLength(200);
            builder.Property(x => x.GradeRate).HasColumnName("GradeRate");
            builder.Property(x => x.IsWeighted).HasColumnName("IsWeighted");
            builder.Property(x => x.Status).HasColumnName("Status").HasMaxLength(100);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");


            builder.HasOne(x => x.BaleRegistration).WithMany(x => x.BaleRegistrationBarCodes).HasForeignKey(x => x.BaleRegistrationId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}

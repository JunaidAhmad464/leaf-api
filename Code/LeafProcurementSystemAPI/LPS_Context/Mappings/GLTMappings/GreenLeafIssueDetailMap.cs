using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class GreenLeafIssueDetailMap : IEntityTypeConfiguration<GreenLeafIssueDetail>
    {
        public void Configure(EntityTypeBuilder<GreenLeafIssueDetail> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.BarCode).HasColumnName("BarCode").HasMaxLength(25).IsRequired(true);
            builder.Property(x => x.PurchaseGrade).HasColumnName("PurchaseGrade").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.PurchaseWeight).HasColumnName("PurchaseWeight").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.ReGrade).HasColumnName("ReGrade").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ReWeight).HasColumnName("ReWeight").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.GainLoss).HasColumnName("GainLoss").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.Property(x => x.IsBaleWithoutCard).HasColumnName("IsBaleWithoutCard");

            builder.HasOne(x => x.GreenLeafIssue).WithMany(x => x.GreenLeafIssueDetails).HasForeignKey(x => x.GreenLeafIssueId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

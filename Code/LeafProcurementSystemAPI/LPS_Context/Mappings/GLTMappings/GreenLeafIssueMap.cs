using LPS_DataModels.GLTManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.GLTMappings
{
    public class GreenLeafIssueMap : IEntityTypeConfiguration<GreenLeafIssue>
    {
        public void Configure(EntityTypeBuilder<GreenLeafIssue> builder)
        {
            builder.HasKey(x => x.GreenLeafIssueId);
            builder.Property(x => x.GreenLeafIssueId);
            builder.Property(x => x.GreenLeafIssueCode).HasColumnName("GreenLeafIssueCode").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.IssuedById).HasColumnName("IssuedById").IsRequired(true);
            builder.Property(x => x.IssuedBy).HasColumnName("IssuedBy").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.IsBaleWithoutCard).HasColumnName("IsBaleWithoutCard");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.ProcessOrder).WithMany(x => x.GreenLeafIssues).HasForeignKey(x => x.ProcessOrderId).OnDelete(DeleteBehavior.Restrict);
           
        }
    }
}

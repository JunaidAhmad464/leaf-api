using LPS_DataModels.Administration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Administration
{
    public class PaymentModeMap : IEntityTypeConfiguration<PaymentMode>
    {
        public void Configure(EntityTypeBuilder<PaymentMode> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.Mode).HasColumnName("Mode").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
        }
    }
}

using LPS_DataModels.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Procurement
{
    class BaleRegistrationMap : IEntityTypeConfiguration<BaleRegistration>
    {
        public void Configure(EntityTypeBuilder<BaleRegistration> builder)
        {
            builder.HasKey(x => x.BaleRegistrationId);
            builder.Property(x => x.BaleRegistrationId);
            builder.Property(x => x.BalesInLot).HasColumnName("BalesInLot").IsRequired(true);
            builder.Property(x => x.RegistrationCode).HasColumnName("RegistrationCode").IsRequired(true);
            builder.Property(x => x.BusinessDay).HasColumnName("BusinessDay").IsRequired(true);
            builder.Property(x => x.Status).HasColumnName("Status").IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.Property(x => x.PurchaseDate).HasColumnName("PurchaseDate");

            builder.HasOne(x => x.Grower).WithMany(x => x.BaleRegistrations).HasForeignKey(x => x.GrowerID).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Location).WithMany(x => x.BaleRegistrations).HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.DayOpen).WithMany(x => x.BaleRegistrations).HasForeignKey(x => x.DayOpenId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}

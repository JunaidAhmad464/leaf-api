using LPS_DataModels.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.Setup
{
   public class DriverMap : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
            builder.HasKey(x => x.DriverId);
            builder.Property(x => x.DriverId);
            builder.Property(x => x.DriverCode).HasColumnName("DriverCode").HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.CNIC).HasColumnName("CNIC").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.Mobile).HasColumnName("Mobile").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.VehicleType).HasColumnName("VehicleType").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.CarrierContractor).HasColumnName("CarrierContractor").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.FreightTobePaid).HasColumnName("FreightTobePaid").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.TruckNumber).HasColumnName("TruckNumber").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.IsSync).HasColumnName("IsSync");

            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Location).WithMany(x => x.Drivers).HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

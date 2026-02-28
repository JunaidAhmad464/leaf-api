using LPS_DataModels.WareHouseMgt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.WarehouseMgtMappings
{
    public class GTNMap : IEntityTypeConfiguration<GTN>
    {
        public void Configure(EntityTypeBuilder<GTN> builder)
        {
            builder.HasKey(x => x.GTNId);
            builder.Property(x => x.GTNId);
            builder.Property(x => x.GTNCode).HasColumnName("GTNCode").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.GTNDate).HasColumnName("GTNDate").IsRequired(true);
            builder.Property(x => x.DriverName).HasColumnName("DriverName").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.DriverCnic).HasColumnName("DriverCnic").HasMaxLength(15).IsRequired(true);
            builder.Property(x => x.DispatchFrom).HasColumnName("DispatchFrom").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.ReceiveIn).HasColumnName("ReceiveIn").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.DriverMobile).HasColumnName("DriverMobile").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.VehicleType).HasColumnName("VehicleType").HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.CarrierContractor).HasColumnName("CarrierContractor").HasMaxLength(200).IsRequired(true);
            builder.Property(x => x.FreightTobePaid).HasColumnName("FreightTobePaid").HasColumnType("decimal(18,2)").IsRequired(true);
            builder.Property(x => x.TruckNumber).HasColumnName("TruckNumber").HasMaxLength(20).IsRequired(true);
            builder.Property(x => x.ReceiverMobile).HasColumnName("ReceiverMobile").HasMaxLength(20);
            builder.Property(x => x.IsGRNCreated).HasColumnName("IsGRNCreated");
            builder.Property(x => x.DispatchTime).HasColumnName("DispatchTime");
            builder.Property(x => x.ReceivingTime).HasColumnName("ReceivingTime");
            builder.Property(x => x.TSANumber).HasColumnName("TSANumber").HasMaxLength(20).IsRequired(false);
            builder.Property(x => x.ReverseConfirmationMobile).HasColumnName("ReverseConfirmationMobile").HasMaxLength(14).IsRequired(false);
            builder.Property(x => x.IsAudited).HasColumnName("IsAudited");
            builder.Property(x => x.IsSync).HasColumnName("IsSync");
            builder.Property(x => x.BusinessDay).IsRequired(false);


            builder.Property(c => c.CreatedBy).HasColumnName("CreatedBy").IsRequired(true);
            builder.Property(c => c.UpdatedBy).HasColumnName("UpdatedBy");
            builder.Property(c => c.CreatedOn).HasColumnName("CreatedOn").IsRequired(true);
            builder.Property(c => c.UpdatedOn).HasColumnName("UpdatedOn");
            builder.Property(c => c.IsDeleted).HasColumnName("IsDeleted");
            builder.Property(c => c.IsActive).HasColumnName("IsActive");

            builder.HasOne(x => x.Location).WithMany(x => x.GTNs).HasForeignKey(x => x.LocationId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.WareHouse).WithMany(x => x.GTNs).HasForeignKey(x => x.WareHouseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Transport).WithMany(x => x.GTNs).HasForeignKey(x => x.TransportId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Driver).WithMany(x => x.GTNs).HasForeignKey(x => x.DriverId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

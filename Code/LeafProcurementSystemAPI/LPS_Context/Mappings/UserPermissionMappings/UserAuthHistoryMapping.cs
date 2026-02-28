using LPS_DataModels.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LPS_Context.Mappings.UserPermissionMappings
{
    public class UserAuthHistoryMapping : IEntityTypeConfiguration<UserAuthHistory>
    {
        public void Configure(EntityTypeBuilder<UserAuthHistory> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id);
            builder.Property(x => x.SignedIn).IsRequired(true);
            builder.Property(x => x.SignedIn).IsRequired(true);
            builder.Property(x => x.Duration).IsRequired(false);

            builder.HasOne(x => x.ApplicationUser).WithMany(x => x.UserAuthHistory).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}

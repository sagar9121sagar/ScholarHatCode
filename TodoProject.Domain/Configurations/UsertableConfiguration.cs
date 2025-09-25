using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.IdentityModel.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoProject.Domain.Configurations
{
    internal class UsertableConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x=>x.UserName).IsRequired().HasMaxLength(256);
            builder.Property(x=>x.Fullname).IsRequired().HasMaxLength(256);
           
            builder.Property(x=>x.Password).IsRequired();

            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        }
    }
}

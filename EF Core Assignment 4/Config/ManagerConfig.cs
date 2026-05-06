using EF_Core_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4.Config
{
    public class ManagerConfig : IEntityTypeConfiguration<Manager>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Manager> builder)
        {
            builder.HasData(
                new Manager() { Id = 1, FullName = "John Doe", Email = "john.doe@example.com"  ,PhoneNumber="123-456-7890" },
                new Manager() { Id = 2, FullName = "Jane Smith", Email = "jane.smith@example.com", PhoneNumber="234-567-8901" },
                new Manager() { Id = 3, FullName = "Michael Johnson", Email = "michael.johnson@example.com", PhoneNumber="345-678-9012" }
            );
        }
    }
}
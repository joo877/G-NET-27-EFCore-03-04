using EF_Core_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4.Config
{
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);

            builder.HasOne(b => b.manager)
                   .WithOne(m => m.branch)
                   .HasForeignKey<Branch>(b => b.BranchManager);

            builder.HasMany(b => b.accounts)
                   .WithOne(a => a.branch)
                   .HasForeignKey(a => a.BranchAccount);

            builder.HasData
                (
                   new Branch() {Code = "B001", Name = "Main Branch", Address = "123 Main St", PhoneNumber = "123-456-7890", BranchManager = 1 },

                   new Branch() {Code = "B002", Name = "Second Branch", Address = "456 Second St", PhoneNumber = "987-654-3210", BranchManager = 2 },


                   new Branch() {Code = "B003", Name = "Third Branch", Address = "789 Third St", PhoneNumber = "555-555-5555", BranchManager = 3 }


                );
        }
    }
}

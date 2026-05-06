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
    public class TransactionConfig : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
          builder.HasKey(t => t.TransactionNumber);

            builder.HasOne(t => t.account)
                    .WithMany(a => a.transactions)
                    .HasForeignKey(t => t.AccountTrans);
        }
    }
}

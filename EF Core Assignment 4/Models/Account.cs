
using EF_Core_Assignment_4.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4.Models
{
    public class Account 
    {

        public int AccountNumber { get; set; }

        public decimal  CurrentBalance{ get; set; }

        public AccountType AccountType { get; set; }

        public DateTime OpenDate{ get; set; }

        public Branch  branch{ get; set; }

        public string BranchAccount{ get; set; }


        public ICollection<Transaction>?  transactions{ get; set; }

        public ICollection<CustomerAccount>? CustomerAccounts { get; set; }

  
    }
}

using EF_Core_Assignment_4.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4.Models
{
    public class Transaction
    {


        public int TransactionNumber { get; set; }

        public decimal Amount { get; set; }

        public DateTime TransactionDate{ get; set; }


        public string  Note{ get; set; }
    
      public TransactionType TransactionType { get; set; }


        public Account  account{ get; set; }

        public int  AccountTrans{ get; set; }

    }
}

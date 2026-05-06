using EF_Core_Assignment_4.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public int AccountId { get; set; }
        public AccountStatus AccountStatus{ get; set; }

        public OwnershipType  OwnershipType{ get; set; }

        public DateTime OwnershipStartDate { get; set; }


        public Account Account { get; set; }

        public Customer  Customer{ get; set; }

    

    }
}

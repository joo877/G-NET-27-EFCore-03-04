using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4.Models
{
    public class Branch
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        public Manager manager { get; set; }

        public int BranchManager { get; set; }


        public ICollection<Account>? accounts { get; set; }
    }
}

using EF_Core_Assignment_4.Services;

namespace EF_Core_Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            while (true)
            {
              

            Console.WriteLine(@" 
================================
   National Bank - Management   
=================================  ");

            Console.WriteLine(@"

 1) Add New Customer
 2) Open New Account From Customer
 3) Update Account Status (Active / Closed)
 4) Remove Account
 5) List of Customers (with  accounts)
 0) Exit
---------------------------------------------------
                ");

            Console.Write("Enter choice:");
            int choice = int.Parse(Console.ReadLine());

                if (choice == 0)
                { 
                  break;

                }
                using var dbContext = new EfCoreDbContext();


                BankServices bankServices = new BankServices(dbContext);

                switch (choice) { 
                    case 1:
                    bankServices.AddCustomer();
                    break;
                case 2:
                    bankServices.OpenAccount();
                    break;
                case 3:
                    bankServices.UpdateAccountStatus();
                    break;
                case 4:
                    bankServices.DeleteAccount();
                    break;
                case 5:
                    bankServices.ShowAllCustomers();
                    break;
                default:
                        break;
                }


                Console.WriteLine("press any key to return to the menu ...");
                Console.ReadKey();
                Console.Clear();

                }


        }
    }
}

using EF_Core_Assignment_4.Enums;
using EF_Core_Assignment_4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignment_4.Services
{
    public class BankServices
    {

        private readonly EfCoreDbContext _dbContext;

        public BankServices(EfCoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        
       public void AddCustomer()
        {
            Console.WriteLine("--- Add New Customer ---");
            Console.Write("Full Name  :");
            string fullName = Console.ReadLine();

            Console.Write("National ID  :");
            int nationalId = int.Parse(Console.ReadLine());

            Console.Write("Date of Birth  : (yyyy-MM-dd)");
            DateTime dateOfBirth = DateTime.Parse(Console.ReadLine());


            Console.Write("Email :");
            string email= Console.ReadLine();

            Console.Write("Phone  :");
            string phoneNumber = Console.ReadLine();

            Console.Write("Address :");
            string address = Console.ReadLine();

            Console.Write(@"Customer Type :
                                 1) Individual
                                 2) Business
                              choice: ");
            int customerTypeChoice = int.Parse(Console.ReadLine());

            var custumers= new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dateOfBirth,
                Email = email,
                PhoneNumber = phoneNumber,
                Address = address,
                CustomerType = (CustomerType)customerTypeChoice
            };
            _dbContext.Customers.Add(custumers);

            _dbContext.SaveChanges();
                Console.WriteLine($"Customer added successfully. CustomerId={custumers.Id}");


        }



        public void OpenAccount()
        {

            Console.WriteLine("--- Open new Account ---");

            Console.Write(" Account Number :");
            int accountNumber = int.Parse(Console.ReadLine());


            Console.Write(@"Account Type
                                1) Savigs
                                2) Current  
                                3) Business
                              choice : ");
            int accountTypeChoice = int.Parse(Console.ReadLine());

            Console.Write("Branch Code  : ");
            string branchCode = Console.ReadLine();

            Console.Write("Customer Id  :");
            int customerId = int.Parse(Console.ReadLine());


            Console.Write(@"Ownership Role  : 
                        1) Primary
                        2) CoHolder
                        choice : ");
            int ownershipTypeChoice = int.Parse(Console.ReadLine());

            if (_dbContext.Accounts.Any(a => a.AccountNumber == accountNumber))
            {
                Console.WriteLine("Account number already exists. Please choose a different number.");
                return;
            }

            if (!_dbContext.Customers.Any(c => c.Id == customerId)) 
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            if(!_dbContext.Branches.Any(b => b.Code == branchCode))
            {
                Console.WriteLine("Branch not found.");
                return;
            }

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = (AccountType)accountTypeChoice,
                OpenDate = DateTime.Now,
                BranchAccount = branchCode
            };

         _dbContext.Accounts.Add(account);

           

                var customerAccount = new CustomerAccount
                {
                    CustomerId = customerId,
                    Account=account,
                    OwnershipType = (OwnershipType)ownershipTypeChoice
                };

                _dbContext.CustomerAccounts.Add(customerAccount);
                _dbContext.SaveChanges();
            Console.WriteLine($"Account '{account.AccountNumber}' Created and Linked to custumer {customerId} as {(OwnershipType)ownershipTypeChoice} owner");
        }


        public void UpdateAccountStatus()

        {

            Console.WriteLine("--- Update Account Status --- ");
            Console.Write("Account Number  :");
            int acccountnumber = int.Parse(Console.ReadLine());

            Console.Write("Customer Id   :");
            int customerid= int.Parse(Console.ReadLine());

            Console.Write(@"new Status :
                        1) Active
                        2) Close
                        choice : ");
            int accountStatusChoice = int.Parse(Console.ReadLine());

            var customeraccount = _dbContext.CustomerAccounts.FirstOrDefault(a => a.AccountId == acccountnumber && a.CustomerId == customerid);

            customeraccount.AccountStatus = (AccountStatus)accountStatusChoice;

            _dbContext.SaveChanges();
            Console.WriteLine($"Status update to {(AccountStatus)accountStatusChoice}"); 

        }

        public void DeleteAccount()
        {
            Console.WriteLine("--- Remove Account  From Custumer ");

            Console.Write("Account Number  :");
            int acccountnumber = int.Parse(Console.ReadLine());

            Console.Write("Customer Id   :");
            int customerid = int.Parse(Console.ReadLine());

            var customeraccount = _dbContext.CustomerAccounts.FirstOrDefault(a => a.AccountId == acccountnumber && a.CustomerId == customerid);
            bool HasOtherOwner = _dbContext.CustomerAccounts.Any(a => a.AccountId == acccountnumber && a.CustomerId != customerid);

            _dbContext.CustomerAccounts.Remove(customeraccount);

            if (!HasOtherOwner)
            {
                var account = _dbContext.Accounts.FirstOrDefault(a => a.AccountNumber == acccountnumber);
                if (account != null)
                {
                    _dbContext.Accounts.Remove(account);
                }
            }
            
          _dbContext.SaveChanges();
            Console.WriteLine("ownership link deleted");

        }


        public void ShowAllCustomers()
        {

            var customers = _dbContext.Customers.Include(c => c.CustomerAccounts)

                                                .ThenInclude(ca => ca.Account)
                                                .ThenInclude(a => a.branch)
                                                .ToList();


            foreach (var item in _dbContext.Customers)
            {
                Console.WriteLine($"  #{item.Id} {item.FullName} ({item.CustomerType})");







                if ( item.CustomerAccounts == null || item.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("(no accounts)");

                }
                else
                {

                    foreach (var account in item.CustomerAccounts)
                    {
                        Console.WriteLine($"        {account.Account.branch.Code}  Current Balance : {account.Account.CurrentBalance}  {account.OwnershipType}  {account.AccountStatus} @{account.Account.branch.Address} Main Branch ");




                    }

                 

                }
            }


        }

    }
}

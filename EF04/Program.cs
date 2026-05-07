using EF04.Models;
using Microsoft.EntityFrameworkCore;

namespace EF04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new AppDBContext();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("======================================");
                Console.WriteLine("\n----------------National Bank Management---------------");
                Console.WriteLine("======================================");
                Console.WriteLine("1) Add a new Customer\n2) Open a new Account\n3) Update Status\n4) Remove Account\n5) List Customers\n0) Exit");

                Console.Write("Choice: ");
                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;
                switch (choice)
                {
                    case 1: AddCustomer(db); break;
                    case 2: OpenAccount(db); break;
                    case 3: UpdateAccountStatus(db); break;
                    case 4: RemoveAccount(db); break;
                    case 5: ListCustomers(db); break;
                    case 0: return;
                }
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }
        static void AddCustomer(AppDBContext db)
        {
            Console.WriteLine("\n---------Add New Customer---------");

            Console.Write("Full Name: ");
            string name = Console.ReadLine();

            Console.Write("National ID: ");
            string nationalId = Console.ReadLine();

            Console.Write("Date of Birth (yyyy-MM-dd): ");
            DateTime dob = DateTime.Parse(Console.ReadLine());

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            Console.Write("Address: ");
            string address = Console.ReadLine();

            Console.WriteLine("Customer Type:");
            Console.WriteLine("1) Individual\n2) Business");
            Console.Write("Choice: ");
            int choice = int.Parse(Console.ReadLine());
            CustomerType type = (CustomerType)choice;

            var customer = new Customer
            {
                FullName = name,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = type
            };

            db.Customers.Add(customer);
            db.SaveChanges();

            Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
        }
        static void OpenAccount(AppDBContext db)
        {
            Console.WriteLine("/n-----Open New Account-------");

            Console.Write("Account Number: ");
            int accNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Account Type:\n1) Savings\n2) Current\n3) Business");
            Console.Write("Choice: ");
            AccountType type = (AccountType)int.Parse(Console.ReadLine());

            Console.Write("Branch Code: ");
            int branchCode = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            Console.WriteLine("Ownership Role:\n1) Primary\n2) CoHolder");
            Console.Write("Choice: ");
            OwnershipRole role = (OwnershipRole)int.Parse(Console.ReadLine());

            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");
            var branchExists = db.Branches.Any(b => b.Code == branchCode);
            var customerExists = db.Customers.Any(c => c.Id == customerId);

            if (branchExists && customerExists)
            {
                var newAccount = new Account
                {
                    AccountNumber = accNumber,
                    AccountType = type,
                    BranchCode = branchCode,
                    OpiningDate = DateTime.Now,
                    AccountStatus = AccountStatus.Active,
                    CurrentBalance = 0
                };

                var link = new CustomerAccount
                {
                    AccountNumber = accNumber,
                    CustomerId = customerId,
                    OwnershipType = role,
                    OwnershipStartDate = DateTime.Now
                };

                db.Accounts.Add(newAccount);
                db.CustomerAccounts.Add(link);
                db.SaveChanges();

                Console.WriteLine($"Account '{accNumber}' created and linked to customer {customerId} as {role} owner.");
            }
            else
            {
                Console.WriteLine("Error: Branch or Customer does not exist. Operation cancelled.");
            }
        }

        static void UpdateAccountStatus(AppDBContext db)
        {
            Console.WriteLine("/n---Update Account Status----");

            Console.Write("Account Number: ");
            int accNumber = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            Console.WriteLine("New Status:\n1) Active\n2) Closed");
            Console.Write("Choice: ");
            AccountStatus newStatus = (AccountStatus)int.Parse(Console.ReadLine());

            var accountLink = db.CustomerAccounts
                                .FirstOrDefault(ca => ca.AccountNumber == accNumber && ca.CustomerId == customerId);

            if (accountLink != null)
            {
                var account = db.Accounts.Find(accNumber);

                if (account != null)
                {
                    account.AccountStatus = newStatus;
                    db.SaveChanges();

                    Console.WriteLine($"Status updated to {newStatus}.");
                }
            }
            else
            {
                Console.WriteLine("Error: Account not found for this Customer.");
            }
        }

        static void RemoveAccount(AppDBContext db)
        {
            Console.WriteLine("/----Remove Account From Customer---------");

            Console.Write("Account Number: ");
            int accNumber = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var accountLink = db.CustomerAccounts
                                .FirstOrDefault(ca => ca.AccountNumber == accNumber && ca.CustomerId == customerId);

            if (accountLink != null)
            {
                db.CustomerAccounts.Remove(accountLink);
                db.SaveChanges();
                Console.WriteLine("Ownership link deleted.");

                bool hasOwners = db.CustomerAccounts.Any(ca => ca.AccountNumber == accNumber);

                if (!hasOwners)
                {
                    var account = db.Accounts.Find(accNumber);
                    if (account != null)
                    {
                        db.Accounts.Remove(account);
                        db.SaveChanges();
                        Console.WriteLine($"That was the last owner; account '{accNumber}' was also removed.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Error: Relationship not found.");
            }
        }

        static void ListCustomers(AppDBContext db)
        {
            var customers = db.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ThenInclude(a => a.Branch)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})");
                if (!c.CustomerAccounts.Any()) Console.WriteLine(" (no accounts)");
                foreach (var ca in c.CustomerAccounts)
                {
                    Console.WriteLine($" {ca.AccountNumber} {ca.Account.AccountType} Balance: {ca.Account.CurrentBalance:N2} {ca.OwnershipType} {ca.Account.AccountStatus} @{ca.Account.Branch.Name}");
                }
            }
        }
    }
}
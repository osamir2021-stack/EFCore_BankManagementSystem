using BankManagementSystem.Domain.BankSystemContext;
using BankManagementSystem.Infrastructure.Entities;
using BankManagementSystem.Infrastructure.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.ConsoleIDE.Services;

public class CustomerService
{
    private readonly BankSystemContext _context;

    public CustomerService(BankSystemContext context)
    {
        _context = context;
    }

    public async Task ViewAllCustomersAsync()
    {
        ConsoleHelper.PrintHeader("ALL CUSTOMERS");

        var customers = await _context.Customers
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ToListAsync();

        if (!customers.Any())
        {
            Console.WriteLine("No customers found.");
        }
        else
        {
            Console.WriteLine($"{"ID",-12} {"Name",-25} {"Email",-30} {"Phone",-15} {"Accounts"}");
            Console.WriteLine(new string('-', 140));

            foreach (var customer in customers)
            {
                var accountCount = customer.CustomerAccounts?.Count ?? 0;
                var shortId = ConsoleHelper.Truncate(customer.CustomerId.ToString(), 8);
                Console.WriteLine($"{shortId,-12} {customer.FullName,-25} {customer.Email ?? "N/A",-30} {customer.Phone,-15} {accountCount}");
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task SearchCustomerAsync()
    {
        ConsoleHelper.PrintHeader("SEARCH CUSTOMER");
        var searchTerm = ConsoleHelper.ReadInput("Enter search term (name, email, phone, or national ID): ")?.ToLower() ?? "";

        var customers = await _context.Customers
            .AsNoTracking()
            .AsSplitQuery()
            .Where(c => c.FullName.ToLower().Contains(searchTerm) ||
                        (c.Email != null && c.Email.ToLower().Contains(searchTerm)) ||
                        c.Phone.ToLower().Contains(searchTerm) ||
                        c.NationalIdentificationNumber.ToLower().Contains(searchTerm))
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ToListAsync();

        if (!customers.Any())
        {
            Console.WriteLine("No customers found matching your search.");
        }
        else
        {
            Console.WriteLine($"\nFound {customers.Count} customer(s):\n");
            foreach (var customer in customers)
            {
                DisplayCustomerDetails(customer);
                Console.WriteLine();
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task AddCustomerAsync()
    {
        ConsoleHelper.PrintHeader("ADD NEW CUSTOMER");

        try
        {
            var fullName = ConsoleHelper.ReadInput("Full Name: ") ?? "";
            if (string.IsNullOrWhiteSpace(fullName)) throw new Exception("Full name is required!");

            var email = ConsoleHelper.ReadInput("Email: ");
            var phone = ConsoleHelper.ReadInput("Phone: ") ?? "";
            if (string.IsNullOrWhiteSpace(phone)) throw new Exception("Phone is required!");

            var address = ConsoleHelper.ReadInput("Address: ") ?? "";
            var birthDate = ConsoleHelper.ReadDate("Birth Date (yyyy-MM-dd): ");
            var nationalId = ConsoleHelper.ReadInput("National ID: ") ?? "";
            if (string.IsNullOrWhiteSpace(nationalId)) throw new Exception("National ID is required!");

            var genderInput = ConsoleHelper.ReadInput("Gender (1=Male, 2=Female): ");
            var gender = genderInput == "2" ? Gender.Female : Gender.Male;

            var customer = new Customer
            {
                CustomerId = Guid.NewGuid(),
                FullName = fullName,
                Email = email,
                Phone = phone,
                Address = address,
                BirthDate = birthDate,
                Gender = gender,
                NationalIdentificationNumber = nationalId
            };

            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();

            ConsoleHelper.ShowSuccess("Customer added successfully!");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError(ex.Message);
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task UpdateCustomerAsync()
    {
        ConsoleHelper.PrintHeader("UPDATE CUSTOMER");
        var customerId = ConsoleHelper.ReadGuid("Enter Customer ID: ");

        if (customerId == null)
        {
            ConsoleHelper.ShowError("Invalid Customer ID format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        {
            ConsoleHelper.ShowError("Customer not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nEditing customer: {customer.FullName}\n");
        Console.WriteLine("(Press Enter to keep current value)\n");

        var fullName = ConsoleHelper.ReadInput($"Full Name [{customer.FullName}]: ");
        if (!string.IsNullOrWhiteSpace(fullName)) customer.FullName = fullName;

        var email = ConsoleHelper.ReadInput($"Email [{customer.Email}]: ");
        if (!string.IsNullOrWhiteSpace(email)) customer.Email = email;

        var phone = ConsoleHelper.ReadInput($"Phone [{customer.Phone}]: ");
        if (!string.IsNullOrWhiteSpace(phone)) customer.Phone = phone;

        var address = ConsoleHelper.ReadInput($"Address [{customer.Address}]: ");
        if (!string.IsNullOrWhiteSpace(address)) customer.Address = address;

        try
        {
            await _context.SaveChangesAsync();
            ConsoleHelper.ShowSuccess("Customer updated successfully!");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Error updating customer: {ex.Message}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task DeleteCustomerAsync()
    {
        ConsoleHelper.PrintHeader("DELETE CUSTOMER");
        var customerId = ConsoleHelper.ReadGuid("Enter Customer ID: ");

        if (customerId == null)
        {
            ConsoleHelper.ShowError("Invalid Customer ID format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var customer = await _context.Customers
            .Include(c => c.CustomerAccounts)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (customer == null)
        {
            ConsoleHelper.ShowError("Customer not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nCustomer to delete: {customer.FullName}");
        if (customer.CustomerAccounts?.Any() == true)
        {
            ConsoleHelper.ShowWarning($"This customer has {customer.CustomerAccounts.Count} linked account(s)!");
        }

        if (ConsoleHelper.Confirm("Are you sure you want to delete?"))
        {
            try
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
                ConsoleHelper.ShowSuccess("Customer deleted successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError($"Error deleting customer: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task ViewCustomerDetailsAsync()
    {
        ConsoleHelper.PrintHeader("CUSTOMER DETAILS");
        var customerId = ConsoleHelper.ReadGuid("Enter Customer ID: ");

        if (customerId == null)
        {
            ConsoleHelper.ShowError("Invalid Customer ID format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var customer = await _context.Customers
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ThenInclude(a => a!.Branch)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (customer == null)
        {
            ConsoleHelper.ShowError("Customer not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        DisplayCustomerDetails(customer, detailed: true);

        if (customer.CustomerAccounts?.Any() == true)
        {
            Console.WriteLine("\n--- Linked Accounts ---");
            foreach (var ca in customer.CustomerAccounts)
            {
                var accNum = ConsoleHelper.Truncate(ca.Account?.AccountNumber.ToString() ?? "N/A", 8);
                Console.WriteLine($"  Account: {accNum} | Balance: ${ca.Account?.Balance:N2} | Status: {ca.AccountStatus} | Type: {ca.OwnerShipType}");
            }
        }

        ConsoleHelper.WaitForKey();
    }

    private static void DisplayCustomerDetails(Customer customer, bool detailed = false)
    {
        Console.WriteLine($"ID:                  {customer.CustomerId}");
        Console.WriteLine($"Full Name:           {customer.FullName}");
        
        if (detailed)
        {
            Console.WriteLine($"Email:               {customer.Email ?? "N/A"}");
            Console.WriteLine($"Phone:               {customer.Phone}");
            Console.WriteLine($"Address:             {customer.Address}");
            Console.WriteLine($"Birth Date:          {customer.BirthDate?.ToString("yyyy-MM-dd") ?? "N/A"}");
            Console.WriteLine($"Gender:              {customer.Gender}");
            Console.WriteLine($"National ID:         {customer.NationalIdentificationNumber}");
            Console.WriteLine($"Created At:          {customer.CreatedAt}");
            Console.WriteLine($"Created By:          {customer.CreatedBy}");
            if (customer.UpdatedAt.HasValue)
            {
                Console.WriteLine($"Updated At:          {customer.UpdatedAt}");
                Console.WriteLine($"Updated By:          {customer.UpdatedBy}");
            }
        }
    }
}
using BankManagementSystem.Domain.BankSystemContext;
using BankManagementSystem.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.ConsoleIDE.Services;

public class BranchService
{
    private readonly BankSystemContext _context;

    public BranchService(BankSystemContext context)
    {
        _context = context;
    }

    public async Task ViewAllBranchesAsync()
    {
        ConsoleHelper.PrintHeader("ALL BRANCHES");

        var branches = await _context.Branches
            .AsNoTracking()
            .Include(b => b.Manager)
            .Include(b => b.Accounts)
            .ToListAsync();

        if (!branches.Any())
        {
            Console.WriteLine("No branches found.");
        }
        else
        {
            Console.WriteLine($"{"ID",-12} {"Name",-25} {"Manager",-25} {"Accounts"}");
            Console.WriteLine(new string('-', 100));

            foreach (var branch in branches)
            {
                var shortId = ConsoleHelper.Truncate(branch.Id.ToString(), 8);
                var accountCount = branch.Accounts?.Count ?? 0;
                Console.WriteLine($"{shortId,-12} {branch.Name,-25} {branch.Manager?.FullName ?? "N/A",-25} {accountCount}");
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task SearchBranchAsync()
    {
        ConsoleHelper.PrintHeader("SEARCH BRANCH");
        var searchTerm = ConsoleHelper.ReadInput("Enter search term (name or address): ")?.ToLower() ?? "";

        var branches = await _context.Branches
            .Include(b => b.Manager)
            .Where(b => b.Name.ToLower().Contains(searchTerm) ||
                        b.Address.ToLower().Contains(searchTerm))
            .ToListAsync();

        if (!branches.Any())
        {
            Console.WriteLine("No branches found matching your search.");
        }
        else
        {
            Console.WriteLine($"\nFound {branches.Count} branch(es):\n");
            foreach (var branch in branches)
            {
                Console.WriteLine($"{branch.Name} - {branch.Address}");
                Console.WriteLine($"  Manager: {branch.Manager?.FullName ?? "N/A"}");
                Console.WriteLine($"  Phone: {branch.PhoneNumber}");
                Console.WriteLine();
            }
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task AddBranchAsync()
    {
        ConsoleHelper.PrintHeader("ADD NEW BRANCH");

        try
        {
            var name = ConsoleHelper.ReadInput("Branch Name: ") ?? "";
            if (string.IsNullOrWhiteSpace(name)) throw new Exception("Branch name is required!");

            var address = ConsoleHelper.ReadInput("Address: ") ?? "";
            if (string.IsNullOrWhiteSpace(address)) throw new Exception("Address is required!");

            var phone = ConsoleHelper.ReadInput("Phone Number: ") ?? "";

            Console.WriteLine("\n--- Manager Information ---");
            var managerName = ConsoleHelper.ReadInput("Manager Full Name: ") ?? "";
            if (string.IsNullOrWhiteSpace(managerName)) throw new Exception("Manager name is required!");

            var managerEmail = ConsoleHelper.ReadInput("Manager Email: ") ?? "";
            var managerPhone = ConsoleHelper.ReadInput("Manager Phone: ") ?? "";

            var branchId = Guid.NewGuid();
            var branch = new Branch
            {
                Id = branchId,
                Name = name,
                Address = address,
                PhoneNumber = phone
            };

            var manager = new Manager
            {
                Id = Guid.NewGuid(),
                FullName = managerName,
                Email = managerEmail,
                PhoneNumber = managerPhone,
                HireDate = DateTime.Now,
                BranchId = branchId
            };

            branch.Manager = manager;

            await _context.Branches.AddAsync(branch);
            await _context.Managers.AddAsync(manager);
            await _context.SaveChangesAsync();

            ConsoleHelper.ShowSuccess("Branch and manager added successfully!");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Error adding branch: {ex.Message}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task UpdateBranchAsync()
    {
        ConsoleHelper.PrintHeader("UPDATE BRANCH");
        var branchId = ConsoleHelper.ReadGuid("Enter Branch ID: ");

        if (branchId == null)
        {
            ConsoleHelper.ShowError("Invalid Branch ID format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var branch = await _context.Branches.FindAsync(branchId);
        if (branch == null)
        {
            ConsoleHelper.ShowError("Branch not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nEditing branch: {branch.Name}\n");
        Console.WriteLine("(Press Enter to keep current value)\n");

        var name = ConsoleHelper.ReadInput($"Name [{branch.Name}]: ");
        if (!string.IsNullOrWhiteSpace(name)) branch.Name = name;

        var address = ConsoleHelper.ReadInput($"Address [{branch.Address}]: ");
        if (!string.IsNullOrWhiteSpace(address)) branch.Address = address;

        var phone = ConsoleHelper.ReadInput($"Phone [{branch.PhoneNumber}]: ");
        if (!string.IsNullOrWhiteSpace(phone)) branch.PhoneNumber = phone;

        try
        {
            await _context.SaveChangesAsync();
            ConsoleHelper.ShowSuccess("Branch updated successfully!");
        }
        catch (Exception ex)
        {
            ConsoleHelper.ShowError($"Error updating branch: {ex.Message}");
        }

        ConsoleHelper.WaitForKey();
    }

    public async Task DeleteBranchAsync()
    {
        ConsoleHelper.PrintHeader("DELETE BRANCH");
        var branchId = ConsoleHelper.ReadGuid("Enter Branch ID: ");

        if (branchId == null)
        {
            ConsoleHelper.ShowError("Invalid Branch ID format!");
            ConsoleHelper.WaitForKey();
            return;
        }

        var branch = await _context.Branches
            .Include(b => b.Accounts)
            .Include(b => b.Manager)
            .FirstOrDefaultAsync(b => b.Id == branchId);

        if (branch == null)
        {
            ConsoleHelper.ShowError("Branch not found!");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"\nBranch to delete: {branch.Name}");
        if (branch.Accounts?.Any() == true)
        {
            ConsoleHelper.ShowWarning($"This branch has {branch.Accounts.Count} account(s)!");
        }

        if (ConsoleHelper.Confirm("Are you sure you want to delete?"))
        {
            try
            {
                _context.Branches.Remove(branch);
                await _context.SaveChangesAsync();
                ConsoleHelper.ShowSuccess("Branch deleted successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.ShowError($"Error deleting branch: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Delete cancelled.");
        }

        ConsoleHelper.WaitForKey();
    }
}
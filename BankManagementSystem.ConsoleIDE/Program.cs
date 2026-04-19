using BankManagementSystem.Domain.BankSystemContext;

namespace BankManagementSystem.ConsoleIDE;

class Program
{
    static void Main(string[] args)
    {
        BankSystemContext context = new BankSystemContext();
        context.Database.EnsureCreated();
    }
}
namespace BankManagementSystem.Domain.Interceptors;

public interface IAuditContext
{
    string CurrentUser { get; set; }
}
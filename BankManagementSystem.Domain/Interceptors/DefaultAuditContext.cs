namespace BankManagementSystem.Domain.Interceptors;

public sealed class DefaultAuditContext : IAuditContext
{
    public string CurrentUser { get; set; } = "system";
}
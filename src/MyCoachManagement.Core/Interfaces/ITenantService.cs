namespace MyCoachManagement.Core.Interfaces;

public interface ITenantService
{
    int? GetCurrentTenantId();
    void SetCurrentTenantId(int? tenantId);
}

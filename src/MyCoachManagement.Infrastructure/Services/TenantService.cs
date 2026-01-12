using MyCoachManagement.Core.Interfaces;

namespace MyCoachManagement.Infrastructure.Services;

public class TenantService : ITenantService
{
    private int? _currentTenantId;

    public int? GetCurrentTenantId()
    {
        return _currentTenantId;
    }

    public void SetCurrentTenantId(int? tenantId)
    {
        _currentTenantId = tenantId;
    }
}

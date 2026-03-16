using Abp.MultiTenancy;
using TOEICWED.Authorization.Users;

namespace TOEICWED.MultiTenancy;

public class Tenant : AbpTenant<User>
{
    public Tenant()
    {
    }

    public Tenant(string tenancyName, string name)
        : base(tenancyName, name)
    {
    }
}

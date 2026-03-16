using Abp.Application.Services;
using TOEICWED.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace TOEICWED.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}

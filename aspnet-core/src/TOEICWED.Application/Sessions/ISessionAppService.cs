using Abp.Application.Services;
using TOEICWED.Sessions.Dto;
using System.Threading.Tasks;

namespace TOEICWED.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}

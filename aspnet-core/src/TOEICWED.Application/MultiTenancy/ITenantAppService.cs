using Abp.Application.Services;
using TOEICWED.MultiTenancy.Dto;

namespace TOEICWED.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}


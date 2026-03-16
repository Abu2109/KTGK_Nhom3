using Abp.AutoMapper;
using TOEICWED.Sessions.Dto;

namespace TOEICWED.Web.Views.Shared.Components.TenantChange;

[AutoMapFrom(typeof(GetCurrentLoginInformationsOutput))]
public class TenantChangeViewModel
{
    public TenantLoginInfoDto Tenant { get; set; }
}

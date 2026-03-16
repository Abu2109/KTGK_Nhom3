using Abp.Authorization;
using Abp.Runtime.Session;
using TOEICWED.Configuration.Dto;
using System.Threading.Tasks;

namespace TOEICWED.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : TOEICWEDAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}

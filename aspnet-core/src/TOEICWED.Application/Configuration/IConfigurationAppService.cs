using TOEICWED.Configuration.Dto;
using System.Threading.Tasks;

namespace TOEICWED.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}

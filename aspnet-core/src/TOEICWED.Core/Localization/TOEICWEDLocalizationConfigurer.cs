using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace TOEICWED.Localization;

public static class TOEICWEDLocalizationConfigurer
{
    public static void Configure(ILocalizationConfiguration localizationConfiguration)
    {
        localizationConfiguration.Sources.Add(
            new DictionaryBasedLocalizationSource(TOEICWEDConsts.LocalizationSourceName,
                new XmlEmbeddedFileLocalizationDictionaryProvider(
                    typeof(TOEICWEDLocalizationConfigurer).GetAssembly(),
                    "TOEICWED.Localization.SourceFiles"
                )
            )
        );
    }
}

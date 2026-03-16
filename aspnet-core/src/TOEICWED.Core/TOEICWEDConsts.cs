using TOEICWED.Debugging;

namespace TOEICWED;

public class TOEICWEDConsts
{
    public const string LocalizationSourceName = "TOEICWED";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "677cc5052cd44811b6915be399cab869";
}

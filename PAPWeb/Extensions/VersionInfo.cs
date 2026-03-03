using System.Reflection;

namespace PAP.Web.Extensions
{
    public static class VersionInfo
    {
        public static string GetAssemblyVersion(this Assembly assembly)
        {
            return assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion
                ?? "unknown";
        }
    }
}

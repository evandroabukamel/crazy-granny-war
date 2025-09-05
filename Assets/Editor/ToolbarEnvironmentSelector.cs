#if UNITY_EDITOR
using Client.Environment;
using UnityEditor;

namespace Editor
{
    public static class ToolbarEnvironmentSelector
    {
        const string EnvLocalToolPath = "Tools/Environment/Local";
        const string EnvStagToolPath = "Tools/Environment/Stag";
        const string EnvProdToolPath = "Tools/Environment/Prod";

        [MenuItem(EnvLocalToolPath, true)]
        static bool UseLocalEnvValidate()
        {
            return CheckEnvs();
        }

        [MenuItem(EnvLocalToolPath)]
        static void UseLocalEnv()
        {
            Environments.SetEnv(Environments.Local);
        }

        [MenuItem(EnvStagToolPath, true)]
        static bool UseStagEnvValidate()
        {
            return CheckEnvs();
        }

        [MenuItem(EnvStagToolPath)]
        static void UseStagEnv()
        {
            Environments.SetEnv(Environments.Stag);
        }

        [MenuItem(EnvProdToolPath, true)]
        static bool UseProdEnvValidate()
        {
            return CheckEnvs();
        }

        [MenuItem(EnvProdToolPath)]
        static void UseProdEnv()
        {
            Environments.SetEnv(Environments.Prod);
        }

        static bool CheckEnvs()
        {
            Menu.SetChecked(EnvLocalToolPath, Environments.CurrentEnvironmentData.MetagameUrl == Environments.Local.MetagameUrl);
            Menu.SetChecked(EnvStagToolPath, Environments.CurrentEnvironmentData.MetagameUrl == Environments.Stag.MetagameUrl);
            Menu.SetChecked(EnvProdToolPath, Environments.CurrentEnvironmentData.MetagameUrl == Environments.Prod.MetagameUrl
                                             && Environments.CurrentEnvironmentData.MetagameUrl != "your.prod.url.here");
            return true;
        }
    }
}
#endif

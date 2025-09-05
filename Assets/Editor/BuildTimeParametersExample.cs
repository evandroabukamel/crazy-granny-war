using System;
using UnityEditor;

/// <summary>
///     This class shows an example to how to process custom build-time parameters.
/// </summary>
/// <remarks>
/// <para>
///     Custom build time parameters can be passed through Unity Jenkins job by using 
///     the <b>EXTRA_UNITY_PARAMETERS</b> field that allows you to pass arguments for your builds.
/// </para>
/// <para>
///     NOTES:
///     <li> To be able to use the build time parameters you should configure your assembly references (.asmdef file)
///     with the "TFG.Core" and "TFG.Core.Builder.Editor"</li>
///     <li>Your script must be under Editor folder</li>
///     <li>Your parser function must be annotated with <see cref="TFG.Core.ParseBuildCommandLineAttribute">ParseBuildCommandLine</see>.</li>
/// </para>
/// </remarks>
public class BuildTimeParametersExample
{
    /// <summary>
    /// Callback is called in build-time to process command-line parameters.
    /// Don't forget to add the ParseBuildCommandLine annotation to your function
    /// </summary>
    /// <param name="buildParams">Common parameters</param>
    /// <param name="paramName">Current parameter being processed</param>
    /// <param name="paramValue">Current parameter value being processed</param>
    [ParseBuildCommandLine]
    static void OnParseBuildCommandLine(Builder.Params buildParams, string paramName, string paramValue)
    {
        switch (paramName) {
            // Example 1:
            // Defining symbols for specific environments
            case "stackflag_example":
            {
                // Console block creates a section into Jenkins UI.
                var consoleBlock = new BuildUtils.ConsoleBlock("Processing +stackflag param");
                Console.WriteLine($"[OnParseBuildCommandLine] stackFlag is {paramValue}");

                // The function below adds the value of paramValue as symbol to all platforms.
                // Suppose paramValue is "dev", it'll add dev as preprocessor to your C# scripts.
                // This enables the "#if DEV /* ... */ #endif" macros.
                Builder.AddFlag(paramValue.ToUpper());

                // Or you can use Unity PlayerSettings to define symbols per platform.
                // See: https://docs.unity3d.com/ScriptReference/PlayerSettings.SetScriptingDefineSymbolsForGroup.html
                // PlayerSettings.SetScriptingDefineSymbolsForGroup(BuildTargetGroup.Android, paramValue.ToUpper());

                consoleBlock.Dispose();
                return;
            }
            // Example 2:
            // Stop the building early just for fast checking (ie. testing Jenkins integration)
            case "exitearly_example":
            {
                var consoleBlock = new BuildUtils.ConsoleBlock("Processing +exitearly param");
                Console.WriteLine("[OnParseBuildCommandLine] Early Exit is Requested");
                consoleBlock.Dispose();
                
                EditorApplication.Exit(0);
                break;
            }
        }

    }
}

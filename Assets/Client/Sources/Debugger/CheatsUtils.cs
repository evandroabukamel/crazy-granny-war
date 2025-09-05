using System.ComponentModel;
using System.IO;
using Client.Environment;
using Client.Pitaya;
using Pitaya;
using SRDebugger;
using UnityEngine;
using UnityEngine.Scripting;

namespace Client.Debugger
{
    /// <summary>
    /// This class helps to interact with the Cheats provider (SRDebugger) by enabling functions that are not exposed 
    /// during the metagame and gameplay, or that requires multiple steps to reproduce.
    /// </summary>
    public class CheatUtils
    {
        public static readonly CheatUtils Instance = new CheatUtils();

        /// <summary>
        /// Deletes the Player Profile. Commonly used when you need to test a fresh install on device/editor, or if you needed to destroy and recreate
        /// the metagame server and now the Account data on the device doesn't exists in the metagame database anymore.
        /// </summary>
        [Preserve, Category("Account"), Sort(0), DisplayName("Clear")]
        public void ClearPlayerProfile()
        {
            PlayerPrefs.DeleteAll();
            foreach(var filePath in Directory.GetFiles(Application.persistentDataPath))
            {
                File.Delete(filePath);
            }
            
            Environments.SetEnv(Environments.CurrentEnvironmentData);
        }

        /// <summary>
        /// Change the PitayaLogLevel at runtime. Used commonly if you need to check pitaya logs during the execution of the app both in editor or device.
        /// </summary>
        [Preserve, Category("Pitaya"), Sort(0), DisplayName("LogLevel")]
        public PitayaLogLevel PitayaLogLevel
        {
            get => PitayaInitializer.PitayaLogLevel;
            set => PitayaInitializer.PitayaLogLevel = value;
        }
    }
}

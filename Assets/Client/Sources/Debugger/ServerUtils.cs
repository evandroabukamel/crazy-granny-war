using System.ComponentModel;
using Client.Environment;
using SRDebugger;
using UnityEngine;
using UnityEngine.Scripting;

namespace Client.Debugger
{
    /// <summary>
    /// This class holds the properties that can be changed during the runtime on editor or devices using the cheats provider (SRDebugger).
    /// For instance, change the metagame connection url when building the game for devices from the editor.
    /// </summary>
    public class ServerUtils
    {
        public static readonly ServerUtils Instance = new ServerUtils();

        /// <summary>
        /// Enables the metagame connection url to be changed during the game runtime.
        /// </summary>
        [Preserve, Category("Servers"), Sort(0), DisplayName("Metagame URL")]
        public string MetagameServer
        {
            get => PlayerPrefs.GetString(Environments.PlayerPrefsKeys.MetagameURL);
            set
            {
                Environments.CurrentEnvironmentData.MetagameUrl = value;
                PlayerPrefs.SetString(Environments.PlayerPrefsKeys.MetagameURL, value);
            }
        }

        /// <summary>
        /// Enables the metagame connection port to be changed during the game runtime.
        /// </summary>
        [Preserve, Category("Servers"), Sort(0), DisplayName("Metagame Port")]
        public int MetagamePort
        {
            get => PlayerPrefs.GetInt(Environments.PlayerPrefsKeys.MetagamePort);
            set
            {
                Environments.CurrentEnvironmentData.MetagamePort = value;
                PlayerPrefs.SetInt(Environments.PlayerPrefsKeys.MetagamePort, value);
            }
        }

        /// <summary>
        /// Enables the metagame stack to be changed during the game runtime.
        /// </summary>
        [Preserve, Category("Servers"), Sort(0), DisplayName("Metagame Stack")]
        public string MetagameStack
        {
            get => PlayerPrefs.GetString(Environments.PlayerPrefsKeys.MetagameStack);
            set
            {
                Environments.CurrentEnvironmentData.MetagameStack = value;
                PlayerPrefs.SetString(Environments.PlayerPrefsKeys.MetagameStack, value);
            }
        }

        [Category("Servers"), DisplayName("Local")]
        public void UseLocalServer()
        {
            Environments.SetEnv(Environments.Local);
            SRDebug.Instance.HideDebugPanel();
            SRDebug.Instance.ShowDebugPanel();
        }
        
        [Category("Servers"), DisplayName("Stag")]
        public void UseStagServer()
        {
            Environments.SetEnv(Environments.Stag);
            SRDebug.Instance.HideDebugPanel();
            SRDebug.Instance.ShowDebugPanel();
        }
        
        [Category("Servers"), DisplayName("Prod")]
        public void UseProdServer()
        {
            Environments.SetEnv(Environments.Prod);
            SRDebug.Instance.HideDebugPanel();
            SRDebug.Instance.ShowDebugPanel();
        }
    }
}

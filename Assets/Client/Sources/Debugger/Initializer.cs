using UnityEngine;

namespace Client.Debugger
{
    public static class Initializer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Init()
        {
            SRDebug.Init();
            SRDebug.Instance.AddOptionContainer(CheatUtils.Instance);
            SRDebug.Instance.AddOptionContainer(ServerUtils.Instance);
        }
    }
}
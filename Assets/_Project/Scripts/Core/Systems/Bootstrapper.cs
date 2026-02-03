using UnityEngine;

namespace TS._Project.Scripts.Core.Systems
{
    public static class Bootstrapper
    {
        // TODO: This might benefit from a path builder :D
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Execute() => Object.DontDestroyOnLoad(Object.Instantiate(Resources.Load("Systems")));
    }
}
using System;

namespace TS._Project.Scripts.Core.GameMatchLogic.GlobalModifiers
{
    [Serializable]
    public struct GID  //no problem if later we change from string to int or to an enum...
    {
        public string id;

        public override string ToString()
        {
            return id;
        }
    }
}

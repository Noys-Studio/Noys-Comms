using Pathfinding.RVO;
using UnityEngine;

namespace Noys.Comms
{
    public class NoysSaveDefaultValues: ScriptableObject { }

    public abstract class NoysSaveModule
    {
        private NoysSaveDefaultValues _defaultValues;

        public NoysSaveModule(NoysSaveDefaultValues defaultValues)
        {
            _defaultValues = defaultValues;
        }

        public abstract void Initialize();
        public abstract void Save();
        public abstract void Load();
        public abstract void ResetValues();
    }
}

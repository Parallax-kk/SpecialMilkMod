using BepInEx.Logging;

namespace SpecialMilk.Config
{
    /// <summary>
    /// Info messages are written to LogOutput.log only when EnableLog is true in SpecialMilk.cfg.
    /// Warnings and errors are always written.
    /// </summary>
    public class ModLogger
    {
        private readonly ManualLogSource _source;

        public ModLogger(ManualLogSource source) => _source = source;

        private static bool Enabled => ModConfig.Instance.IsInitialized && ModConfig.Instance.EnableLog.Value;

        public void LogInfo(object data)
        {
            if (Enabled) _source.LogInfo(data);
        }

        public void LogWarning(object data) => _source.LogWarning(data);

        public void LogError(object data) => _source.LogError(data);
    }
}

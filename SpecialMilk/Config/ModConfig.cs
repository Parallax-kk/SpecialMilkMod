using BepInEx.Configuration;

namespace SpecialMilk.Config
{
    public class ModConfig
    {
        private static ModConfig? _instance;
        public static ModConfig Instance => _instance ??= new ModConfig();

        private ConfigEntry<string>? _giftTriggerKey;

        public ConfigEntry<string> GiftTriggerKey
        {
            get => _giftTriggerKey ?? throw new System.InvalidOperationException("ModConfig has not been initialized.");
            set => _giftTriggerKey = value;
        }

        private ConfigEntry<bool>? _enableLog;

        public bool IsInitialized => _enableLog != null;

        public ConfigEntry<bool> EnableLog
        {
            get => _enableLog ?? throw new System.InvalidOperationException("ModConfig has not been initialized.");
            private set => _enableLog = value;
        }

        private ModConfig() { }

        public void Initialize(ConfigFile config)
        {
            GiftTriggerKey = config.Bind(
                "General",
                "TriggerKey",
                "Q",
                "Key to ask an NPC for special milk (default: Q)"
            );

            EnableLog = config.Bind(
                "General",
                "EnableLog",
                false,
                "Write SpecialMilk info log messages to LogOutput.log (default: false)"
            );
        }
    }
}

using BepInEx;
using BepInEx.Unity.IL2CPP;
using NivalisModKit;
using SpecialMilk.Config;
using SpecialMilk.Features;
using SpecialMilk.Effects;
using SpecialMilk.UI;
using SpecialMilk.Patches;
using UnityEngine;

namespace SpecialMilk
{
    [BepInPlugin("com.nivalisnights.specialmilk", "SpecialMilk", "1.0.0")]
    [BepInDependency(ModKit.Guid, ">=0.6.2")]
    public class Plugin : BasePlugin
    {
        private static Plugin? _instance;
        public static Plugin Instance => _instance ?? throw new System.InvalidOperationException("Plugin has not been loaded.");

        public new ModLogger Log { get; private set; } = null!;

        public override void Load()
        {
            _instance = this;
            Log = new ModLogger(base.Log);

            // Use SpecialMilk.cfg instead of the GUID-based default file name
            var configFile = new BepInEx.Configuration.ConfigFile(
                Path.Combine(Paths.ConfigPath, "SpecialMilk.cfg"), true);
            ModConfig.Instance.Initialize(configFile);

            Log.LogInfo("=== Special Milk MOD loaded successfully! ===");
            Log.LogInfo("　　┌─┐");
            Log.LogInfo("　　/ヽ￣ヽ");
            Log.LogInfo("　 |￣| ￣|");
            Log.LogInfo("　 | (ﾟДﾟ)");
            Log.LogInfo("　 |(ﾉMilk|つ");
            Log.LogInfo("　 |　| ￣|");
            Log.LogInfo("（(|　| 　|");

            SpecialMilkItem.Register();
            var rewardHandler = ItemRewardHandler.Instance;
            GameEvents.GameReady += SpecialMilkItem.Apply;
            GameEvents.GameReady += rewardHandler.CacheRewardItems;
            // アイテム一覧のログ出力
            //GameEvents.GameReady += rewardHandler.LogItems;
            GameEvents.GameEnded += rewardHandler.ClearRewardItems;
            GameEvents.NewGameStarted += rewardHandler.ClearRewardItems;
            GameEvents.GameLoaded += _ => rewardHandler.ClearRewardItems();
            GameEvents.GameEnded += NPCInteractionPatch.ResetSession;
            GameEvents.NewGameStarted += NPCInteractionPatch.ResetSession;
            GameEvents.GameLoaded += _ => NPCInteractionPatch.ResetSession();
            GameEvents.PanelHidden += GiftRewardUI.OnPanelHidden;

            // 各システムの初期化
            InitializeSystems();

            AddComponent<NPCInputBehaviour>();
            Log.LogInfo("All initialization completed!");
        }

        /// <summary>
        /// 各システムの初期化
        /// </summary>
        private void InitializeSystems()
        {
            try
            {
                // ギフトシステムの初期化
                Log.LogInfo("GiftSystem initialized");

                // データマネージャーの初期化
                Log.LogInfo("GiftDataManager initialized");

                // NPC情報プロバイダーの初期化
                Log.LogInfo("NPCInfoProvider ready");

                // アイテム配布ハンドラーの初期化
                Log.LogInfo("ItemRewardHandler ready");
            }
            catch (System.Exception ex)
            {
                Log.LogError($"System initialization error: {ex}");
            }
        }
    }
}

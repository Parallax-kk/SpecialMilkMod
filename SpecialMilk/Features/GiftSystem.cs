using System;

namespace SpecialMilk.Features
{
    /// <summary>
    /// ギフトシステムの主要ロジック
    /// </summary>
    public class GiftSystem
    {
        private static GiftSystem? _instance;
        public static GiftSystem Instance => _instance ??= new GiftSystem();

        private GiftSystem() { }

        /// <summary>
        /// ギフト配布可能かチェック
        /// </summary>
        public bool CanGiveGift(Nivalis.GhostSystem.Ai.Person person)
        {
            if (person == null) return false;

            string npcId = person.Guid;
            if (string.IsNullOrEmpty(npcId))
            {
                Plugin.Instance.Log.LogError("Cannot get NPC identifier");
                return false;
            }

            return GiftDataManager.Instance.CanGiveGiftToday(npcId);
        }

        /// <summary>
        /// ギフトを配布
        /// </summary>
        public bool GiveGift(Nivalis.GhostSystem.Ai.Person person, Nivalis.Character.GenderType? rewardCategory)
        {
            if (person == null) return false;

            string npcName = NPCInfoProvider.Instance.GetNPCName(person);
            string npcId = person.Guid;
            if (string.IsNullOrEmpty(npcId))
            {
                Plugin.Instance.Log.LogError($"Cannot get identifier for {npcName}");
                return false;
            }

            if (rewardCategory == null)
            {
                Plugin.Instance.Log.LogWarning($"Cannot get character info for {npcName}; reward not given");
                return false;
            }

            // ギフトを配布
            if (!ItemRewardHandler.Instance.GiveGiftByCategory(rewardCategory.Value, 1))
            {
                Plugin.Instance.Log.LogError($"Failed to give gift to {npcName}");
                return false;
            }

            // データを記録
            GiftDataManager.Instance.RecordGiftGiven(npcId);
            return true;
        }
    }
}

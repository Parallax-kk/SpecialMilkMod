using System;
using Nivalis;
using Nivalis.InventorySystem;
using NivalisModKit;

namespace SpecialMilk.Features
{
    /// <summary>
    /// アイテム配布ハンドラー
    /// </summary>
    public class ItemRewardHandler
    {
        private static ItemRewardHandler? _instance;
        public static ItemRewardHandler Instance => _instance ??= new ItemRewardHandler();

        private ItemType? _maleRewardItem;
        private ItemType? _femaleRewardItem;

        private ItemRewardHandler() { }

        public void CacheRewardItems()
        {
            ClearRewardItems();

            _maleRewardItem = SpecialMilkItem.Item;
            _femaleRewardItem = SpecialMilkItem.Item;

            if (_maleRewardItem == null)
            {
                Plugin.Instance.Log.LogError("Reward item 'Special Milk' not found");
            }
            if (_femaleRewardItem == null)
            {
                Plugin.Instance.Log.LogError("Reward item 'Special Milk' not found");
            }
        }

        public ItemType? GetRewardItem(Character.GenderType category)
        {
            return category switch
            {
                Character.GenderType.Male => _maleRewardItem,
                Character.GenderType.Female => _femaleRewardItem,
                _ => null
            };
        }

        public void ClearRewardItems()
        {
            _maleRewardItem = null;
            _femaleRewardItem = null;
        }

        public void LogItems()
        {
            var items = Items.All;
            Plugin.Instance.Log.LogInfo($"Item list: {items.Count} items");
            if (items.Count == 0)
            {
                Plugin.Instance.Log.LogWarning("Failed to get item list");
            }

            foreach (var item in items)
            {
                try
                {
                    string assetName = item.name;
                    string guid = item.Guid;
                    string displayName;
                    try
                    {
                        displayName = item.Name;
                    }
                    catch (Exception ex)
                    {
                        Plugin.Instance.Log.LogWarning($"Cannot get display name of item '{assetName}': {ex.Message}");
                        displayName = "";
                    }
                    Plugin.Instance.Log.LogInfo($"Item: asset name='{assetName}', display name='{displayName}', GUID='{guid}'");
                }
                catch (Exception ex)
                {
                    Plugin.Instance.Log.LogError($"Cannot get item info: {ex}");
                }
            }
        }

        /// <summary>
        /// プレイヤーのインベントリを取得
        /// </summary>
        public PlayerInventory? GetPlayerInventory()
        {
            try
            {
                var inventory = Singleton<PlayerManager>.InstanceExist(out var playerManager)
                    ? playerManager.LocalPlayer?.Inventory
                    : null;
                if (inventory == null)
                {
                    Plugin.Instance.Log.LogError("PlayerInventory not found");
                    return null;
                }
                return inventory;
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError($"Error getting inventory: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// キャラクター区分に応じてギフトを配布
        /// </summary>
        public bool GiveGiftByCategory(Character.GenderType category, int amount = 1)
        {
            try
            {
                if (!GameEvents.IsInGame)
                {
                    Plugin.Instance.Log.LogError("Cannot give reward: game is not ready");
                    return false;
                }

                var inventory = GetPlayerInventory();
                if (inventory == null)
                {
                    Plugin.Instance.Log.LogError("Inventory not found");
                    return false;
                }

                ItemType? rewardItem;
                string itemName;
                switch (category)
                {
                    case Character.GenderType.Male:
                        rewardItem = _maleRewardItem;
                        itemName = "SpecialMilk";
                        break;
                    case Character.GenderType.Female:
                        rewardItem = _femaleRewardItem;
                        itemName = "SpecialMilk";
                        break;
                    case Character.GenderType.Bot:
                        Plugin.Instance.Log.LogWarning("Cannot receive rewards from robots");
                        return false;
                    default:
                        Plugin.Instance.Log.LogError($"Unknown character category: {category}");
                        return false;
                }
                if (rewardItem == null)
                {
                    Plugin.Instance.Log.LogError($"Reward item '{itemName}' is not cached");
                    return false;
                }

                // アイテムを追加
                inventory.AddItem(rewardItem, amount);

                return true;
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError($"Gift delivery error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 報酬アイテムを設定
        /// </summary>
        public void SetRewardItems(ItemType maleItem, ItemType femaleItem)
        {
            _maleRewardItem = maleItem;
            _femaleRewardItem = femaleItem;
        }

        /// <summary>
        /// アイテムを追加できるかチェック
        /// </summary>
        public bool CanAddItem(int amount = 1)
        {
            try
            {
                var inventory = GetPlayerInventory();
                if (inventory == null) return false;

                // ★ FIXME: インベントリ容量をチェックする必要があります
                // 実装: inventory.CanAddItem(amount) または同等のメソッド
                return true;
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError($"Capacity check error: {ex.Message}");
                return false;
            }
        }
    }
}

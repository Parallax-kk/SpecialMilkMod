using System.Collections.Generic;
using System.IO;
using Nivalis.InventorySystem;
using Nivalis.Localization;
using Nivalis.Utility;
using NivalisModKit;

namespace SpecialMilk.Features
{
    /// <summary>
    /// 報酬用の独自アイテム「特別なミルク」(通常のミルクを複製して作る)
    /// </summary>
    public static class SpecialMilkItem
    {
        private const string Owner = "com.nivalisnights.specialmilk";
        private const string TemplateName = "Milk";
        private const float Rarity = 5f;
        private const int Calories = 2;

        private static readonly Dictionary<Language, (string Name, string Description)> Texts = new()
        {
            [Language.Japanese] = ("特別なミルク", "あなただけの特別なミルク"),
            [Language.English] = ("Special Milk", "Special milk made just for you.")
        };

        private static readonly Dictionary<Language, (string Name, string Description)> MilkshakeTexts = new()
        {
            [Language.Japanese] = ("特別なミルクセーキ", "特別なミルクで作った、甘くてぶっ濃いミルクセーキ"),
            [Language.English] = ("Special Milkshake", "A sweet, rich milkshake made with spermial milk.")
        };

        private static Content.CustomItem? _item;
        private static Content.CustomItem? _milkshake;
        private static Language? _appliedLanguage;

        public static ItemType? Item => _item?.Item;

        // ゲームがアイテムを作る前(Load中)に呼ぶ必要がある
        public static void Register()
        {
            string directory = Path.GetDirectoryName(typeof(Plugin).Assembly.Location) ?? string.Empty;
            var japanese = Texts[Language.Japanese];
            _item = Content.AddItem(Owner, "special-milk", TemplateName, item =>
            {
                item.Name = japanese.Name;
                item.Description = japanese.Description;
                item.MinStock = 0;
                item.MaxStock = 0;
                item.IconPath = Path.Combine(directory, "Icons", "SpecialMilk.png");
            });

            var milkshake = MilkshakeTexts[Language.Japanese];
            _milkshake = Content.AddItem(Owner, "milkshake", "Boba Tea", item =>
            {
                item.Name = milkshake.Name;
                item.Description = milkshake.Description;
                item.IconPath = Path.Combine(directory, "Icons", "MilkShake.png");
            });
            // 追加アイテムの作成後に、同じ名前で材料を指定する
            Content.AddRecipe(Owner, "milkshake", "Boba Tea", recipe =>
            {
                recipe.Output = milkshake.Name;
                recipe.ReplaceIngredient["Milk"] = japanese.Name;
                recipe.ReplaceIngredient["Boba"] = "Cherries";
                recipe.ReplaceIngredient["Tea Leafs"] = "Eggs";
                recipe.KnownFromStart = true;
            });
        }

        public static void Apply()
        {
            var item = Item;
            if (item == null)
            {
                Plugin.Instance.Log.LogError("Special Milk has not been added to the game");
                return;
            }

            item.exclusivity = Rarity;
            item.calories = Calories;
            _appliedLanguage = null;
            UpdateLanguage();
        }

        public static void UpdateLanguage()
        {
            var language = LocObjectsDB.CurrentLanguage;
            if (_appliedLanguage == language) return;

            bool special = ApplyTexts(_item?.Item, Texts, language);
            bool milkshake = ApplyTexts(_milkshake?.Item, MilkshakeTexts, language);
            if (special && milkshake) _appliedLanguage = language;
        }

        private static bool ApplyTexts(ItemType? item, Dictionary<Language, (string Name, string Description)> texts, Language language)
        {
            if (item == null) return false;

            var pairs = ScriptableObjectSingleton<LocObjectsDB>.Instance?.locObjGuidPairs;
            string? guid = item.locObjRef?.locObjGuid;
            if (pairs == null || string.IsNullOrEmpty(guid) || !pairs.ContainsKey(guid)) return false;

            var plain = pairs[guid].Value?.TryCast<LocItemPlain>();
            if (plain == null) return false;

            var (name, description) = texts.TryGetValue(language, out var found) ? found : texts[Language.English];
            plain.displayName = name;
            plain.shortDisplayName = name;
            plain.description = description;
            if (plain.myStruct != null)
            {
                plain.myStruct.name = name;
                plain.myStruct.shortName = name;
                plain.myStruct.description = description;
            }
            return true;
        }
    }
}

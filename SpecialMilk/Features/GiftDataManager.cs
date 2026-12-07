using System;
using System.Collections.Generic;
using UnityEngine;
using NivalisModKit;

namespace SpecialMilk.Features
{
    /// <summary>
    /// ギフトデータ管理（日付管理）
    /// </summary>
    public class GiftDataManager
    {
        private static GiftDataManager? _instance;
        public static GiftDataManager Instance => _instance ??= new GiftDataManager();

        // 日付ごとのギフト配布記録
        // Key: "GameDay|NPC GUID", Value: true
        private Dictionary<string, bool> _giftRecords = new Dictionary<string, bool>();
        private int _lastGameDay = -1;

        private GiftDataManager() { }

        /// <summary>
        /// 本日ギフトを配布できるかチェック
        /// </summary>
        public bool CanGiveGiftToday(string npcName)
        {
            UpdateDateIfNeeded();

            string key = GetRecordKey(npcName);
            return !_giftRecords.ContainsKey(key) || !_giftRecords[key];
        }

        /// <summary>
        /// ギフト配布を記録
        /// </summary>
        public void RecordGiftGiven(string npcName)
        {
            UpdateDateIfNeeded();

            string key = GetRecordKey(npcName);
            _giftRecords[key] = true;
        }

        /// <summary>
        /// 日付が変わったかチェックして記録をリセット
        /// </summary>
        private void UpdateDateIfNeeded()
        {
            int currentGameDay = GameTime.Day;

            if (_lastGameDay != currentGameDay)
            {
                // 日付が変わったので記録をクリア
                _giftRecords.Clear();
                _lastGameDay = currentGameDay;
            }
        }

        /// <summary>
        /// レコードキーを生成
        /// </summary>
        private string GetRecordKey(string npcName)
        {
            return $"{_lastGameDay}|{npcName}";
        }
    }
}


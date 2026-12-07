using System;
using UnityEngine;

namespace SpecialMilk.Features
{
    /// <summary>
    /// ギフト アイテム定義
    /// </summary>
    [System.Serializable]
    public class GiftItem
    {
        public string ItemName { get; set; }
        public string MaleVariant { get; set; }
        public string FemaleVariant { get; set; }

        public GiftItem(string itemName, string maleVariant, string femaleVariant)
        {
            ItemName = itemName;
            MaleVariant = maleVariant;
            FemaleVariant = femaleVariant;
        }

        public override string ToString()
        {
            return $"{ItemName} (M: {MaleVariant}, F: {FemaleVariant})";
        }
    }
}

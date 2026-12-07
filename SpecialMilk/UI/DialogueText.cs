using System.Collections.Generic;
using Nivalis.Localization;

namespace SpecialMilk.UI
{
    internal sealed class DialogueText
    {
        private static readonly DialogueText Japanese = new DialogueText(
            "特別なミルクを恵んでもらいますか？", "はい", "いいえ",
            "今日はこれ以上特別なミルクは出ません",
            "この相手からは絞り出せません", "演出を再生できなかったため、受け取れませんでした");

        private static readonly DialogueText English = new DialogueText(
            "Would you like some special milk?", "Yes", "No",
            "No more special milk today.",
            "Nothing can be milked out of this one.", "The sound effect could not be played, so you didn't receive it.");

        private static readonly Dictionary<Language, DialogueText> Translations = new Dictionary<Language, DialogueText>
        {
            [Language.Japanese] = Japanese,
            [Language.English] = English
        };

        public string Question { get; }
        public string Yes { get; }
        public string No { get; }
        public string AlreadyReceived { get; }
        public string Unavailable { get; }
        public string SoundError { get; }

        private DialogueText(string question, string yes, string no, string alreadyReceived, string unavailable, string soundError)
        {
            Question = question;
            Yes = yes;
            No = no;
            AlreadyReceived = alreadyReceived;
            Unavailable = unavailable;
            SoundError = soundError;
        }

        public static DialogueText ForLanguage(Language language) =>
            Translations.TryGetValue(language, out var text) ? text : English;
    }
}

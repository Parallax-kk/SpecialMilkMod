using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Nivalis;
using Nivalis.GhostSystem.Ai;
using Nivalis.InventorySystem;
using Nivalis.Localization;
using NivalisModKit;
using SpecialMilk.Features;
using UnityEngine;

namespace SpecialMilk.UI
{
    public static class GiftRewardUI
    {
        private static Il2CppSystem.Action? _acceptAction;
        private static Il2CppSystem.Action? _declineAction;
        private static IDisposable? _clockPause;
        private static PopupDialog? _pausedDialog;
        private static bool _simulationPaused;
        private static float _previousTimeScale;

        public static void NotifyAlreadyReceived()
        {
            Notify(DialogueText.ForLanguage(LocObjectsDB.CurrentLanguage).AlreadyReceived);
        }

        public static void NotifyReceived(ItemType? item)
        {
            try
            {
                if (item != null &&
                    Singleton<NotificationManager>.InstanceExist(out var manager) && manager != null &&
                    manager.HasMessage("Item_found"))
                {
                    manager.ShowMessage("Item_found", item, item.Name);
                    return;
                }
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogWarning($"Failed to show item-found notification: {ex.Message}");
            }
        }

        public static void NotifyUnavailable()
        {
            Notify(DialogueText.ForLanguage(LocObjectsDB.CurrentLanguage).Unavailable);
        }

        public static void NotifySoundError()
        {
            Notify(DialogueText.ForLanguage(LocObjectsDB.CurrentLanguage).SoundError);
        }

        private static void Notify(string message)
        {
            if (!Ui.Notify("SpecialMilk", message))
            {
                Plugin.Instance.Log.LogWarning($"Failed to show gift notification: {message}");
            }
        }

        public static void ShowGiftRewardDialog(Person person, Action<bool> onDecision)
        {
            var dialog = PopupDialog._instance;
            if (dialog == null || PopupDialog.IsPopupVisible || _clockPause != null)
            {
                Plugin.Instance.Log.LogWarning("Cannot show gift dialog: dialog is not ready or already visible");
                return;
            }

            _clockPause = GameClock.Pause("com.nivalisnights.specialmilk");
            if (_clockPause == null)
            {
                Plugin.Instance.Log.LogError("Cannot show gift dialog: failed to pause game time");
                return;
            }

            _pausedDialog = dialog;
            try
            {
                var text = DialogueText.ForLanguage(LocObjectsDB.CurrentLanguage);
                _acceptAction = (Action)(() => CompleteDecision(onDecision, true));
                _declineAction = (Action)(() => CompleteDecision(onDecision, false));
                var labels = new Il2CppStringArray(2);
                labels[0] = text.Yes;
                labels[1] = text.No;
                var actions = new Il2CppReferenceArray<Il2CppSystem.Action>(2);
                actions[0] = _acceptAction;
                actions[1] = _declineAction;
                PopupDialog.Display(
                    NPCInfoProvider.Instance.GetNPCName(person),
                    text.Question,
                    labels,
                    actions,
                    true);
                dialog.SetVisibleImmediate();
                if (!dialog.IsVisible || _clockPause == null)
                {
                    throw new InvalidOperationException("Failed to show gift dialog");
                }
                _previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
                _simulationPaused = true;
            }
            catch
            {
                ResumeGame();
                throw;
            }
        }

        public static void UpdatePause()
        {
            if (!_simulationPaused) return;
            try
            {
                if (!GameEvents.IsInGame || _pausedDialog == null || !_pausedDialog.IsVisible)
                {
                    ResumeGame();
                    return;
                }

                if (Time.timeScale != 0f)
                {
                    _previousTimeScale = Time.timeScale;
                    Time.timeScale = 0f;
                }
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError($"Pause error during gift dialog: {ex}");
                ResumeGame();
            }
        }

        public static void OnPanelHidden(PanelArgs args)
        {
            if (_pausedDialog != null && args.Panel != null && args.Panel.Pointer == _pausedDialog.Pointer)
            {
                ResumeGame();
            }
        }

        public static void ResumeGame()
        {
            if (_simulationPaused)
            {
                if (Time.timeScale == 0f) Time.timeScale = _previousTimeScale;
                _simulationPaused = false;
            }
            _pausedDialog = null;
            _clockPause?.Dispose();
            _clockPause = null;
        }

        private static void CompleteDecision(Action<bool> onDecision, bool accepted)
        {
            try
            {
                var dialog = PopupDialog._instance;
                if (dialog == null)
                {
                    Plugin.Instance.Log.LogError("Cannot close gift dialog: dialog not found");
                    ResumeGame();
                    return;
                }

                try
                {
                    dialog.Hide();
                }
                finally
                {
                    ResumeGame();
                }
                onDecision(accepted);
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError($"Gift selection error: {ex}");
            }
        }
    }
}

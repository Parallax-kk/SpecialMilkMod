using System;
using Nivalis;
using Nivalis.GhostSystem.Ai;
using NivalisModKit;
using SpecialMilk.Config;
using SpecialMilk.Effects;
using SpecialMilk.Features;
using SpecialMilk.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using StartDialogueInteraction = Nivalis.Dialogue.StartDialogueInteraction;

namespace SpecialMilk.Patches
{
    public class NPCInputBehaviour : MonoBehaviour
    {
        public NPCInputBehaviour(IntPtr pointer) : base(pointer) { }

        public void Update()
        {
            GiftRewardUI.UpdatePause();
            SpecialMilkItem.UpdateLanguage();
            NPCInteractionPatch.PollInput();
        }
    }

    public static class NPCInteractionPatch
    {
        private static string? _configuredKey;
        private static Key _triggerKey;
        private static bool _validKey;
        private static bool _keyboardMissing;
        private static bool _rewardInProgress;
        private static int _gameGeneration;

        public static void PollInput()
        {
            try
            {
                string keyName = ModConfig.Instance.GiftTriggerKey.Value;
                if (_configuredKey != keyName)
                {
                    _configuredKey = keyName;
                    _validKey = Enum.TryParse(keyName, true, out _triggerKey) &&
                        Enum.IsDefined(typeof(Key), _triggerKey) && _triggerKey != Key.None;
                    if (!_validKey)
                    {
                        Plugin.Instance.Log.LogError($"Gift key '{keyName}' is invalid. Specify a Unity Input System key name.");
                    }
                    else
                    {
                        Plugin.Instance.Log.LogInfo($"Gift action key: {_triggerKey}");
                    }
                }

                var keyboard = Keyboard.current;
                if (keyboard == null)
                {
                    if (!_keyboardMissing)
                    {
                        Plugin.Instance.Log.LogWarning("Gift action: no keyboard detected");
                        _keyboardMissing = true;
                    }
                    return;
                }
                _keyboardMissing = false;

                if (!_validKey || !keyboard[_triggerKey].wasPressedThisFrame)
                {
                    return;
                }

                if (!GameEvents.IsInGame)
                {
                    Plugin.Instance.Log.LogInfo("Gift action ignored: game is not ready");
                    return;
                }

                if (_rewardInProgress || Ui.IsMenuOpen || Ui.IsDialogOpen || Ui.IsMenuModeRequested)
                {
                    Plugin.Instance.Log.LogInfo("Gift action ignored: reward in progress, or a menu/dialog is open");
                    return;
                }

                if (!Singleton<PlayerManager>.InstanceExist(out var playerManager))
                {
                    Plugin.Instance.Log.LogWarning("Gift action: player manager not found");
                    return;
                }

                var interaction = playerManager.LocalPlayer?.Character?.Interaction;
                if (interaction == null)
                {
                    Plugin.Instance.Log.LogWarning("Gift action: player interaction not found");
                    return;
                }

                if (!interaction.CanInteract)
                {
                    Plugin.Instance.Log.LogInfo("Gift action ignored: cannot interact right now");
                    return;
                }

                var dialogue = interaction.CurrentFocus?.TryCast<StartDialogueInteraction>();
                var person = dialogue != null
                    ? NPCInfoProvider.Instance.GetPersonFromInteraction(dialogue)
                    : null;
                var character = person != null && dialogue != null
                    ? dialogue.MyAgent?.Character ?? dialogue.GetComponentInParent<Character>()
                    : null;
                var raycaster = interaction.Raycaster;
                var agent = person == null ? raycaster?.FindAgent() : null;
                person ??= agent?.Person;
                if (person != null && agent != null)
                {
                    character = agent.Character;
                }
                bool characterWithoutPerson = false;
                if (person == null && raycaster != null)
                {
                    person = NPCInfoProvider.Instance.GetPersonInView(
                        raycaster, playerManager.LocalPlayer?.PlayerGameObject?.transform,
                        out character, out characterWithoutPerson);
                }
                if (person == null)
                {
                    Plugin.Instance.Log.LogInfo(
                        $"Gift action: cannot get NPC info " +
                                                $"(dialogue: {dialogue != null}, raycaster: {raycaster != null}, agent: {agent != null})");
                    if (dialogue != null || agent != null || characterWithoutPerson)
                    {
                        GiftRewardUI.NotifyUnavailable();
                    }
                    return;
                }

                var rewardCategory = NPCInfoProvider.Instance.GetRewardCategory(character);
                if (rewardCategory == Character.GenderType.Bot)
                {
                    Plugin.Instance.Log.LogInfo("Gift action: cannot receive from robots");
                    GiftRewardUI.NotifyUnavailable();
                    return;
                }

                if (!GiftSystem.Instance.CanGiveGift(person))
                {
                    Plugin.Instance.Log.LogInfo("Gift action: cannot receive from this NPC right now");
                    if (!string.IsNullOrEmpty(person.Guid))
                    {
                        GiftRewardUI.NotifyAlreadyReceived();
                    }
                    else
                    {
                        GiftRewardUI.NotifyUnavailable();
                    }
                    return;
                }

                Plugin.Instance.Log.LogInfo("Gift action: showing selection dialog");
                int generation = _gameGeneration;
                GiftRewardUI.ShowGiftRewardDialog(person, accepted =>
                {
                    if (accepted && generation == _gameGeneration && GameEvents.IsInGame)
                    {
                        GiveReward(person, rewardCategory, generation);
                    }
                });
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError($"NPC gift action error: {ex}");
            }
        }

        private static void GiveReward(Person person, Character.GenderType? rewardCategory, int generation)
        {
            if (_rewardInProgress || !GiftSystem.Instance.CanGiveGift(person))
            {
                return;
            }
            if (rewardCategory == null)
            {
                Plugin.Instance.Log.LogWarning("Gift action: cannot get character info");
                GiftRewardUI.NotifyUnavailable();
                return;
            }

            _rewardInProgress = true;
            try
            {
                EffectManager.Instance.PlayGiftRewardSequence(
                    rewardCategory,
                    () => generation == _gameGeneration && GameEvents.IsInGame,
                    () =>
                    {
                        if (generation == _gameGeneration && GameEvents.IsInGame)
                        {
                            if (GiftSystem.Instance.GiveGift(person, rewardCategory))
                            {
                                GiftRewardUI.NotifyReceived(
                                    ItemRewardHandler.Instance.GetRewardItem(rewardCategory.Value));
                            }
                            else
                            {
                                GiftRewardUI.NotifyUnavailable();
                            }
                        }
                    },
                    () => GiftRewardUI.NotifySoundError(),
                    () =>
                    {
                        if (generation == _gameGeneration)
                        {
                            _rewardInProgress = false;
                        }
                    });
            }
            catch (Exception ex)
            {
                _rewardInProgress = false;
                Plugin.Instance.Log.LogError($"Cannot start gift effect sequence: {ex}");
                GiftRewardUI.NotifySoundError();
            }
        }

        public static void ResetSession()
        {
            GiftRewardUI.ResumeGame();
            _gameGeneration++;
            _rewardInProgress = false;
        }
    }
}

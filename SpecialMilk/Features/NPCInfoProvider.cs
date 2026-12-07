using System;
using UnityEngine;
using Nivalis;
using Nivalis.GhostSystem.Ai;
using NivalisModKit;
using StartDialogueInteraction = Nivalis.Dialogue.StartDialogueInteraction;

namespace SpecialMilk.Features
{
    /// <summary>
    /// NPC情報の抽出と管理
    /// </summary>
    public class NPCInfoProvider
    {
        private static NPCInfoProvider? _instance;
        public static NPCInfoProvider Instance => _instance ??= new NPCInfoProvider();

        private NPCInfoProvider() { }

        /// <summary>
        /// NPC の名前を取得
        /// </summary>
        public string GetNPCName(Person person)
        {
            if (person == null)
            {
                Plugin.Instance.Log.LogWarning("Person is null");
                return "Unknown";
            }

            try
            {
                return person.Name ?? "Unknown";
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError($"Error getting NPC name: {ex.Message}");
                return "Unknown";
            }
        }

        public Character.GenderType? GetRewardCategory(Character? character)
        {
            if (character == null)
            {
                return null;
            }
            if (character.bot) return Character.GenderType.Bot;
            return character.Female ? Character.GenderType.Female : Character.GenderType.Male;
        }

        /// <summary>
        /// GameObjectがNPCかどうかを判定
        /// </summary>
        public bool IsNPC(GameObject gameObject)
        {
            if (gameObject == null) return false;
            return gameObject.GetComponent<StartDialogueInteraction>() != null;
        }

        /// <summary>
        /// StartDialogueInteraction から Person を取得
        /// </summary>
        public Person? GetPersonFromInteraction(StartDialogueInteraction interaction)
        {
            if (interaction == null)
            {
                Plugin.Instance.Log.LogWarning("StartDialogueInteraction is null");
                return null;
            }

            return interaction.MyAgent?.Person ?? interaction._character;
        }

        public Person? GetPersonInView(FocusRaycaster raycaster, Transform? player, out Character? targetCharacter, out bool characterWithoutPerson)
        {
            targetCharacter = null;
            characterWithoutPerson = false;
            var camera = raycaster.raycastCamera;
            if (camera == null)
            {
                Plugin.Instance.Log.LogWarning("Gift action: camera for line-of-sight check not found");
                return null;
            }

            float distance = raycaster.focusDistance;
            if (distance <= 0f || float.IsNaN(distance) || float.IsInfinity(distance))
            {
                Plugin.Instance.Log.LogWarning($"Gift action: invalid line-of-sight distance ({distance})");
                return null;
            }

            int layers = Layers.AllExcept(Layers.Player, Layers.UI, Layers.WorldUI);
            var hits = Physics.RaycastAll(camera.transform.position, camera.transform.forward,
                distance, layers, QueryTriggerInteraction.Collide);
            float nearest = float.PositiveInfinity;
            Person? person = null;
            foreach (var hit in hits)
            {
                var collider = hit.collider;
                if (collider == null || hit.distance >= nearest ||
                    (player != null && collider.transform.IsChildOf(player)))
                {
                    continue;
                }

                var character = collider.GetComponentInParent<Character>();
                var agent = character?.Agent ?? collider.GetComponentInParent<Agent>();
                if (character == null && agent == null && collider.isTrigger)
                {
                    continue;
                }

                nearest = hit.distance;
                person = agent?.Person;
                targetCharacter = person != null ? character ?? agent?.Character : null;
                characterWithoutPerson = (character != null || agent != null) && person == null;
            }

            if (characterWithoutPerson)
            {
                Plugin.Instance.Log.LogWarning("Gift action: character in line of sight has no NPC info");
            }
            return person;
        }
    }
}

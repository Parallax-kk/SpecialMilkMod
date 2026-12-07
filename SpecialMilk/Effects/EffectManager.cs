using System;
using System.Collections;
using System.IO;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using Nivalis;
using UnityEngine;
using Nivalis.UI;
using SpecialMilk.Config;

namespace SpecialMilk.Effects
{
    /// <summary>
    /// エフェクト管理（フェード・サウンド）
    /// </summary>
    public class EffectManager : MonoBehaviour
    {
        private static EffectManager? _instance;
        public static EffectManager Instance => _instance ??= Plugin.Instance.AddComponent<EffectManager>();

        private FadeScreenUI? _fadeScreenUI;
        private AudioSource? _audioSource;
        private const float _fadeDuration = 1.0f;

        public EffectManager(IntPtr pointer) : base(pointer) { }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(this);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        /// <summary>
        /// 初期化
        /// </summary>
        private void Initialize()
        {
            try
            {
                _fadeScreenUI = FindObjectOfType<FadeScreenUI>();
                if (_fadeScreenUI == null)
                {
                    Plugin.Instance.Log.LogWarning("FadeScreenUI not found");
                }

                _audioSource = gameObject.GetComponent<AudioSource>();
                if (_audioSource == null)
                {
                    _audioSource = gameObject.AddComponent<AudioSource>();
                }
            }
            catch (Exception ex)
            {
                Plugin.Instance.Log.LogError("EffectManager initialization error: " + ex.Message);
            }
        }

        /// <summary>
        /// ギフト報酬シーケンスを再生
        /// フェードアウト → 効果音 → フェードイン
        /// </summary>
        public void PlayGiftRewardSequence(
            Character.GenderType? category, Func<bool> isCurrent,
            Action onComplete, Action onFailed, Action onFinished)
        {
            string fileName = category switch
            {
                Character.GenderType.Male => "male.wav",
                Character.GenderType.Female => "female.wav",
                _ => throw new InvalidOperationException($"Cannot determine character category for sound: {category}")
            };
            string pluginDirectory = Path.GetDirectoryName(typeof(Plugin).Assembly.Location)
                ?? throw new InvalidOperationException("Cannot get MOD folder");
            string soundPath = Path.Combine(pluginDirectory, "Sounds", fileName);
            if (!File.Exists(soundPath))
            {
                throw new FileNotFoundException("Gift sound file not found", soundPath);
            }

            _fadeScreenUI = FindObjectOfType<FadeScreenUI>();
            if (_fadeScreenUI == null)
            {
                throw new InvalidOperationException("FadeScreenUI not found");
            }
            if (_audioSource == null)
            {
                throw new InvalidOperationException("AudioSource for gift sound not found");
            }

            var clip = WavAudioLoader.Load(soundPath);
            try
            {
                StartCoroutine(PlayGiftRewardSequenceCoroutine(
                    soundPath, clip, _fadeScreenUI, _audioSource, isCurrent, onComplete, onFailed, onFinished).WrapToIl2Cpp());
            }
            catch
            {
                Destroy(clip);
                throw;
            }
        }

        private IEnumerator PlayGiftRewardSequenceCoroutine(
            string soundPath, AudioClip clip, FadeScreenUI fadeScreen, AudioSource audioSource,
            Func<bool> isCurrent, Action onComplete, Action onFailed, Action onFinished)
        {
            bool faded = false;
            bool completed = false;
            try
            {
                if (!isCurrent()) yield break;
                fadeScreen.FadeOut(_fadeDuration);
                faded = true;
                float fadeEnd = Time.time + _fadeDuration;
                while (Time.time < fadeEnd)
                {
                    if (!isCurrent()) yield break;
                    yield return null;
                }

                if (!isCurrent()) yield break;
                audioSource.spatialBlend = 0f;
                audioSource.clip = clip;
                audioSource.Play();
                if (!audioSource.isPlaying)
                {
                    Plugin.Instance.Log.LogError($"Cannot play gift sound: {soundPath}");
                    yield break;
                }
                while (audioSource.isPlaying)
                {
                    if (!isCurrent()) yield break;
                    yield return null;
                }

                if (!isCurrent()) yield break;
                fadeScreen.FadeIn(_fadeDuration);
                fadeEnd = Time.time + _fadeDuration;
                while (Time.time < fadeEnd)
                {
                    if (!isCurrent()) yield break;
                    yield return null;
                }
                faded = false;

                if (!isCurrent()) yield break;
                onComplete();
                completed = true;
            }
            finally
            {
                try
                {
                    if (audioSource != null && clip != null && audioSource.clip == clip)
                    {
                        audioSource.Stop();
                        audioSource.clip = null;
                    }
                    if (clip != null) Destroy(clip);
                    if (faded && fadeScreen != null) fadeScreen.FadeIn(0f);
                    if (!completed && isCurrent())
                    {
                        Plugin.Instance.Log.LogError("Failed to complete gift effect sequence");
                        onFailed();
                    }
                }
                finally
                {
                    onFinished();
                }
            }
        }

        /// <summary>
        /// フェードアウト
        /// </summary>
        public IEnumerator FadeOutCoroutine(float duration)
        {
            if (_fadeScreenUI == null)
            {
                yield break;
            }

            _fadeScreenUI.FadeOut(duration);
            yield return new WaitForSeconds(duration);
        }

        /// <summary>
        /// フェードイン
        /// </summary>
        public IEnumerator FadeInCoroutine(float duration)
        {
            if (_fadeScreenUI == null)
            {
                yield break;
            }

            _fadeScreenUI.FadeIn(duration);
            yield return new WaitForSeconds(duration);
        }
    }
}

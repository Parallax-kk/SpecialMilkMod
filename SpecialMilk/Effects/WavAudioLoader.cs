using System;
using System.IO;
using System.Text;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace SpecialMilk.Effects
{
    internal static class WavAudioLoader
    {
        public static AudioClip Load(string path)
        {
            using var stream = File.OpenRead(path);
            using var reader = new BinaryReader(stream, Encoding.ASCII);
            if (stream.Length < 12 || ReadId(reader) != "RIFF")
            {
                throw new InvalidDataException($"Invalid WAV header: {path}");
            }

            long end = 8L + reader.ReadUInt32();
            if (end < 12 || end > stream.Length || ReadId(reader) != "WAVE")
            {
                throw new InvalidDataException($"Invalid WAV format: {path}");
            }

            int channels = 0;
            int sampleRate = 0;
            int blockAlign = 0;
            bool validFormat = false;
            long dataOffset = -1;
            uint dataSize = 0;
            while (stream.Position + 8 <= end)
            {
                string chunk = ReadId(reader);
                uint size = reader.ReadUInt32();
                long next = stream.Position + size + (size & 1);
                if (next > end)
                {
                    throw new InvalidDataException($"Invalid WAV chunk size: {path}");
                }

                if (chunk == "fmt ")
                {
                    if (size < 16) throw new InvalidDataException($"Incomplete WAV fmt chunk: {path}");
                    int format = reader.ReadUInt16();
                    channels = reader.ReadUInt16();
                    uint rate = reader.ReadUInt32();
                    reader.ReadUInt32();
                    blockAlign = reader.ReadUInt16();
                    int bits = reader.ReadUInt16();
                    validFormat = format == 1 && bits == 16 && channels > 0 && channels <= 8 &&
                        rate > 0 && rate <= int.MaxValue && blockAlign == channels * 2;
                    sampleRate = validFormat ? (int)rate : 0;
                }
                else if (chunk == "data" && dataOffset < 0)
                {
                    dataOffset = stream.Position;
                    dataSize = size;
                }
                stream.Position = next;
            }

            if (!validFormat || dataOffset < 0 || dataSize == 0 || dataSize > int.MaxValue ||
                dataSize % blockAlign != 0)
            {
                throw new InvalidDataException($"Only 16-bit PCM WAV is supported: {path}");
            }

            int count = (int)dataSize / 2;
            var samples = new float[count];
            stream.Position = dataOffset;
            for (int i = 0; i < count; i++)
            {
                samples[i] = reader.ReadInt16() / 32768f;
            }

            var clip = AudioClip.Create(Path.GetFileNameWithoutExtension(path), count / channels, channels, sampleRate, false);
            if (clip == null) throw new InvalidOperationException($"Cannot create AudioClip for sound: {path}");
            try
            {
                if (!clip.SetData(new Il2CppStructArray<float>(samples), 0))
                {
                    throw new InvalidOperationException($"Cannot set sound data: {path}");
                }
                return clip;
            }
            catch
            {
                UnityEngine.Object.Destroy(clip);
                throw;
            }
        }

        private static string ReadId(BinaryReader reader) => Encoding.ASCII.GetString(reader.ReadBytes(4));
    }
}

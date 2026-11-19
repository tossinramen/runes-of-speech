using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace LLG
{
    /// <summary>
    /// Speaks any text with the voices built into Windows, for lines that have no recorded clip.
    /// A hidden PowerShell helper (StreamingAssets/speak_live.ps1) turns each line into a WAV in the
    /// player's cache folder; the game loads it as an AudioClip and plays it. Clips are kept on disk, so a
    /// line is only ever synthesised once. Works offline; Windows only (elsewhere it quietly does nothing).
    /// </summary>
    public static class LiveVoice
    {
        static Process helper;
        static bool failed;
        static readonly ConcurrentQueue<string> replies = new ConcurrentQueue<string>();
        static readonly Dictionary<string, List<Action<AudioClip>>> waiting = new Dictionary<string, List<Action<AudioClip>>>();
        static readonly Dictionary<string, AudioClip> loaded = new Dictionary<string, AudioClip>();

        public static bool Available => Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor;

        static string CachePath(string text, string language) =>
            Path.Combine(Application.persistentDataPath, "speech", language, Speech.Key(text) + ".wav");

        /// <summary>Gets a clip for the text: from memory, from the disk cache, or by asking the helper (then calls back later).</summary>
        public static void Request(string text, string language, Action<AudioClip> ready)
        {
            if (!Available || failed || string.IsNullOrWhiteSpace(text)) { ready(null); return; }
            string path = CachePath(text.Trim(), language);
            if (loaded.TryGetValue(path, out var clip) && clip != null) { ready(clip); return; }
            if (File.Exists(path))
            {
                clip = Load(path);
                if (clip != null) { loaded[path] = clip; ready(clip); return; }
            }
            if (waiting.TryGetValue(path, out var list)) { list.Add(ready); return; }
            if (!EnsureHelper()) { ready(null); return; }
            waiting[path] = new List<Action<AudioClip>> { ready };
            try
            {
                helper.StandardInput.WriteLine(path + "\t" + language + "\t" + text.Trim().Replace("\t", " ").Replace("\n", " "));
                helper.StandardInput.Flush();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("Live voice stopped: " + e.Message);
                failed = true;
                Finish(path, null);
            }
        }

        static bool EnsureHelper()
        {
            if (helper != null && !helper.HasExited) return true;
            string script = Path.Combine(Application.streamingAssetsPath, "speak_live.ps1");
            if (!File.Exists(script)) { failed = true; return false; }
            try
            {
                helper = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "powershell",
                        Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\"",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        StandardOutputEncoding = System.Text.Encoding.UTF8,
                    },
                };
                helper.OutputDataReceived += (_, e) => { if (e.Data != null) replies.Enqueue(e.Data); };
                helper.Start();
                helper.StandardInput.AutoFlush = true;
                helper.BeginOutputReadLine();
                Pump.Ensure();
                return true;
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("Could not start the live voice: " + e.Message);
                failed = true;
                return false;
            }
        }

        static void Finish(string path, AudioClip clip)
        {
            if (!waiting.TryGetValue(path, out var list)) return;
            waiting.Remove(path);
            if (clip != null) loaded[path] = clip;
            foreach (var cb in list) cb(clip);
        }

        /// <summary>Called every frame (on the main thread) to hand finished clips to whoever asked.</summary>
        static void Poll()
        {
            while (replies.TryDequeue(out var line))
            {
                if (line.StartsWith("done ")) { string p = line.Substring(5); Finish(p, Load(p)); }
                else if (line.StartsWith("fail ")) Finish(line.Substring(5), null);
            }
        }

        /// <summary>Reads a PCM WAV file into an AudioClip (Windows speech writes 16-bit PCM).</summary>
        public static AudioClip Load(string path)
        {
            try
            {
                var bytes = File.ReadAllBytes(path);
                int channels = 1, rate = 16000, bits = 16, pos = 12;
                int dataStart = -1, dataLen = 0;
                while (pos + 8 <= bytes.Length)
                {
                    string id = System.Text.Encoding.ASCII.GetString(bytes, pos, 4);
                    int size = BitConverter.ToInt32(bytes, pos + 4);
                    if (id == "fmt ")
                    {
                        channels = BitConverter.ToInt16(bytes, pos + 10);
                        rate = BitConverter.ToInt32(bytes, pos + 12);
                        bits = BitConverter.ToInt16(bytes, pos + 22);
                    }
                    else if (id == "data") { dataStart = pos + 8; dataLen = Math.Min(size, bytes.Length - dataStart); break; }
                    pos += 8 + size + (size & 1);
                }
                if (dataStart < 0 || bits != 16) return null;
                int samples = dataLen / 2;
                var data = new float[samples];
                for (int i = 0; i < samples; i++) data[i] = BitConverter.ToInt16(bytes, dataStart + i * 2) / 32768f;
                var clip = AudioClip.Create(Path.GetFileNameWithoutExtension(path), samples / channels, channels, rate, false);
                clip.SetData(data, 0);
                return clip;
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("Could not read " + path + ": " + e.Message);
                return null;
            }
        }

        public static void Shutdown()
        {
            try { if (helper != null && !helper.HasExited) { helper.StandardInput.Close(); helper.Kill(); } } catch { }
            helper = null;
        }

        class Pump : MonoBehaviour
        {
            static Pump instance;

            public static void Ensure()
            {
                if (instance != null) return;
                var go = new GameObject("LiveVoice");
                UnityEngine.Object.DontDestroyOnLoad(go);
                instance = go.AddComponent<Pump>();
            }

            void Update() => Poll();
            void OnApplicationQuit() => Shutdown();
        }
    }
}

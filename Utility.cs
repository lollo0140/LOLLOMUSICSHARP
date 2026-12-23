using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace LOLLOMUSICX
{
    class Utility
    {
        // Usa .ToJsonString() anziché JsonSerializer.Serialize per evitare totalmente la Reflection
        public static void WriteJsonFile(string path, JsonNode content)
        {
            if (content != null)
                File.WriteAllText(path, content.ToJsonString());
        }

        public static void WriteJsonFile(string path, JsonObject content)
        {
            if (content != null)
                File.WriteAllText(path, content.ToJsonString());
        }

        public static void WriteJsonFile(string path, JsonArray content)
        {
            if (content != null)
                File.WriteAllText(path, content.ToJsonString());
        }

        public static JsonArray ReadJsonArray(string path)
        {
            if (File.Exists(path))
            {
                var content = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(content))
                {
                    var node = JsonNode.Parse(content);
                    if (node is JsonArray array)
                        return array;
                }
            }

            return new JsonArray();
        }

        public static JsonObject ReadJsonObject(string path)
        {
            if (File.Exists(path))
            {
                var content = File.ReadAllText(path);
                if (!string.IsNullOrWhiteSpace(content))
                {
                    var node = JsonNode.Parse(content);
                    if (node is JsonObject obj)
                        return obj;
                }
            }

            // Ritorna un JsonObject vuoto anziché [] (che rappresenta un array)
            return new JsonObject();
        }

        // Database canzoni locali
        public static void ValidateDownloaded()
        {
            var P = Program.JSONDownloadsPath;

            JsonObject database = ReadJsonObject(P);

            // Trova le chiavi dei file non esistenti prima di rimuoverle
            // per evitare di modificare la collezione durante l'enumerazione (foreach)
            var keysToRemove = new List<string>();

            foreach (var item in database)
            {
                var pathNode = item.Value?["path"];
                if (pathNode == null || !File.Exists(pathNode.GetValue<string>()))
                {
                    keysToRemove.Add(item.Key);
                }
            }

            // Rimuove i record orfani
            foreach (var key in keysToRemove)
            {
                database.Remove(key);
            }

            WriteJsonFile(P, database);
        }

        public static bool IsVideoLocal(string id)
        {
            var P = Program.JSONDownloadsPath;
            return ReadJsonObject(P).ContainsKey(id);
        }

        public static string GetLocalStreamingPath(string id)
        {
            var P = Program.JSONDownloadsPath;
            JsonObject DB = ReadJsonObject(P);
            return DB[id]?["path"]?.GetValue<string>() ?? string.Empty;
        }

        public static void CleanDir(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
            Directory.CreateDirectory(path);
        }

        /// <summary>
        /// Non cancella tutta la cache a ogni chiusura: mantiene i file più recenti
        /// fino a maxBytes ed elimina i più vecchi solo quando supera la soglia.
        /// </summary>
        public static void TrimCacheDir(string path, long maxBytes = 512L * 1024 * 1024)
        {
            if (!Directory.Exists(path)) return;

            try
            {
                var files = Directory.GetFiles(path)
                    .Select(f => new FileInfo(f))
                    .Where(f => !f.Name.StartsWith("."))
                    .OrderByDescending(f => f.LastWriteTimeUtc)
                    .ToList();

                long total = 0;
                foreach (var f in files)
                {
                    try { total += f.Length; } catch { }
                }

                foreach (var f in files)
                {
                    if (total <= maxBytes) break;
                    try
                    {
                        long len = f.Length;
                        f.Delete();
                        total -= len;
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[TrimCacheDir] {ex.Message}");
            }
        }

        private static readonly ConcurrentDictionary<string, SemaphoreSlim> audioDownloadLocks = new();

        private static bool IsValidAudioFile(string path)
        {
            return File.Exists(path) && new FileInfo(path).Length > 0;
        }

        /// <summary>
        /// Assicura che l'audio sia presente in cache. Scarica con yt-dlp una sola volta
        /// per id (lock), pulisce file parziali/corrotti e fallisce se il risultato è vuoto.
        /// </summary>
        public static async Task EnsureAudioCached(string id, string path)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("id/path audio non valido.");

            if (IsValidAudioFile(path))
                return;

            var sem = audioDownloadLocks.GetOrAdd(id, _ => new SemaphoreSlim(1, 1));
            await sem.WaitAsync();
            try
            {
                if (IsValidAudioFile(path))
                    return;

                if (File.Exists(path))
                    File.Delete(path); // file parziale/corrotto da un tentativo precedente

                await Program.yTMusicClient.DownloadVideoById(id, path);

                if (!IsValidAudioFile(path))
                {
                    if (File.Exists(path))
                        File.Delete(path);
                    throw new IOException($"Download audio fallito o file vuoto (id: {id}).");
                }
            }
            catch
            {
                // Non lasciare in cache un file rotto, altrimenti i prossimi tentativi
                // lo "servono" come valido e la canzone non parte mai.
                try { if (File.Exists(path) && new FileInfo(path).Length == 0) File.Delete(path); } catch { }
                throw;
            }
            finally
            {
                sem.Release();
            }
        }

        public static async Task CacheSongs(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return;

            if (ReadJsonObject(Program.JSONDownloadsPath).ContainsKey(id))
                return;

            string P = Path.Combine(Program.cachedVideosPath, $"{id}.webm");

            try
            {
                await EnsureAudioCached(id, P);
            }
            catch (Exception ex)
            {
                // Prefetch best-effort: non deve far esplodere l'IPC.
                Console.WriteLine($"[CacheSongs] Prefetch fallito per {id}: {ex.Message}");
            }
        }



    }
}

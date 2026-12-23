using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace LOLLOMUSICX
{
    /// <summary>
    /// Client per le API di Genius lato backend.
    /// Il token NON viene mai inviato al frontend: il JavaScript chiama
    /// esclusivamente gli handler IPC "genius*" registrati in IpcMain.
    /// </summary>
    public class GeniusApi
    {
        private const string BaseUrl = "https://api.genius.com";

        private static readonly HttpClient http = new();
        private static string accessToken;

        /// <summary>
        /// File locale (fuori dal repository) con il token:
        /// { "accessToken": "..." }
        /// </summary>
        public static string TokenFilePath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "lollomusicx",
            "genius.json");

        /// <summary>
        /// Ordine di ricerca del token:
        /// 1. variabile d'ambiente GENIUS_ACCESS_TOKEN
        /// 2. %AppData%\lollomusicx\genius.json
        /// 3. genius.json accanto all'eseguibile
        /// 4. chiave compilata in GeniusKey.Local.cs (escluso da git)
        /// </summary>
        private static string GetAccessToken()
        {
            if (!string.IsNullOrWhiteSpace(accessToken))
                return accessToken;

            accessToken = Environment.GetEnvironmentVariable("GENIUS_ACCESS_TOKEN");

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                string[] candidates =
                [
                    TokenFilePath,
                    Path.Combine(AppContext.BaseDirectory, "genius.json")
                ];

                foreach (string path in candidates)
                {
                    if (!File.Exists(path))
                        continue;

                    accessToken = Utility.ReadJsonObject(path)["accessToken"]?.GetValue<string>();

                    if (!string.IsNullOrWhiteSpace(accessToken))
                        break;
                }
            }

            if (string.IsNullOrWhiteSpace(accessToken))
                accessToken = GeniusKey.AccessToken;

            return accessToken;
        }

        private static async Task<JsonObject> Request(string path, string query = null)
        {
            string token = GetAccessToken();

            if (string.IsNullOrWhiteSpace(token))
            {
                return new JsonObject
                {
                    ["error"] = "missing_token",
                    ["message"] = $"Token Genius non configurato. Crea \"{TokenFilePath}\" con {{ \"accessToken\": \"...\" }} oppure imposta la variabile d'ambiente GENIUS_ACCESS_TOKEN."
                };
            }

            try
            {
                string url = BaseUrl + path + (string.IsNullOrEmpty(query) ? "" : "?" + query);

                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);

                using HttpResponseMessage response = await http.SendAsync(request);
                string body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new JsonObject
                    {
                        ["error"] = "http_" + (int)response.StatusCode,
                        ["message"] = body
                    };
                }

                JsonObject root = JsonNode.Parse(body) as JsonObject;

                return root?["response"] as JsonObject ?? new JsonObject();
            }
            catch (Exception ex)
            {
                return new JsonObject
                {
                    ["error"] = "request_failed",
                    ["message"] = ex.Message
                };
            }
        }

        /// <summary>
        /// Cerca canzoni su Genius. Restituisce il nodo "response" (con "hits").
        /// </summary>
        public static Task<JsonObject> Search(string query)
        {
            return Request("/search", "q=" + Uri.EscapeDataString(query ?? string.Empty));
        }

        /// <summary>
        /// Dettagli di una canzone. Restituisce il nodo "response" (con "song").
        /// </summary>
        public static Task<JsonObject> GetSong(string id)
        {
            return Request("/songs/" + Uri.EscapeDataString(id ?? string.Empty), "text_format=plain");
        }

        /// <summary>
        /// Dettagli di un artista. Restituisce il nodo "response" (con "artist").
        /// </summary>
        public static Task<JsonObject> GetArtist(string id)
        {
            return Request("/artists/" + Uri.EscapeDataString(id ?? string.Empty), "text_format=plain");
        }

        /// <summary>
        /// Canzoni di un artista. Restituisce il nodo "response" (con "songs" e "next_page").
        /// sort: "title" oppure "popularity" (default).
        /// </summary>
        public static Task<JsonObject> GetArtistSongs(string id, string sort = "popularity", int perPage = 20, int page = 1)
        {
            string query = $"sort={Uri.EscapeDataString(sort ?? "popularity")}&per_page={perPage}&page={page}";
            return Request("/artists/" + Uri.EscapeDataString(id ?? string.Empty) + "/songs", query);
        }

        /// <summary>
        /// Cerca "titolo artista", prende il primo risultato e ne restituisce i dettagli.
        /// </summary>
        public static async Task<JsonObject> FindSong(string title, string artist)
        {
            string query = string.Join(" ", new[] { title, artist }
                .Where(value => !string.IsNullOrWhiteSpace(value)));

            JsonObject search = await Search(query);

            if (search["error"] != null)
                return search;

            JsonNode firstResult = (search["hits"] as JsonArray)?
                .Select(hit => hit?["result"])
                .FirstOrDefault(result => result != null);

            string id = firstResult?["id"]?.ToString();

            if (string.IsNullOrEmpty(id))
            {
                return new JsonObject
                {
                    ["error"] = "not_found",
                    ["message"] = $"Nessun risultato Genius per \"{query}\"."
                };
            }

            return await GetSong(id);
        }
    }
}

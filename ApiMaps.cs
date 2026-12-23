using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace LOLLOMUSICX
{
    public class ApiMaps
    {
        private static readonly HttpClient c = new(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli
        })
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        public static void MapApiPorts(WebApplication app)
        {
            app.MapGet("/api/audio/{id}", async (string id) =>
            {
                try
                {
                    if (Utility.IsVideoLocal(id))
                    {
                        string localPath = Utility.GetLocalStreamingPath(id);
                        if (File.Exists(localPath) && new FileInfo(localPath).Length > 0)
                            return Results.File(localPath, contentType: "audio/webm", enableRangeProcessing: true);
                    }

                    string P = Path.Combine(Program.cachedVideosPath, $"{id}.webm");

                    // Scarica una sola volta per id e non serve file parziali/corrotti.
                    await Utility.EnsureAudioCached(id, P);

                    return Results.File(P, contentType: "audio/webm", enableRangeProcessing: true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[audio] Errore per {id}: {ex.Message}");
                    return Results.Problem($"Error while loading video: {id}");
                }
            });

            app.MapGet("/api/img/{x}/{**url}", async (int x, string url, bool save) =>
            {
                return await GetImage(x, url, "https://yt3.googleusercontent.com/", save);
            });

            app.MapGet("/api/videoimg/{x}/{**url}", async (int x, string url, bool save) =>
            {
                return await GetImage(x, url, "https://i.ytimg.com/vi/", save);
            });

            app.MapGet("/api/canva", async (string title, string artist) =>
            {
                try
                {
                    // 1. Rimuove caratteri non validi per i nomi di file su Windows/Linux
                    string safeTitle = string.Concat(title.Split(Path.GetInvalidFileNameChars()));
                    string safeArtist = string.Concat(artist.Split(Path.GetInvalidFileNameChars()));

                    string fileName = $"can-{safeTitle}-{safeArtist}.mp4";
                    string finalPath = Path.Combine(Program.CanvasPath, fileName);

                    // Assicura che la cartella esista
                    Directory.CreateDirectory(Program.CanvasPath);

                    // 2. Se il file esiste già, lo invia subito
                    if (File.Exists(finalPath))
                    {
                        return Results.File(finalPath, contentType: "video/mp4", enableRangeProcessing: true);
                    }

                    // 3. Esegue il download e la conversione
                    await Program.yTMusicClient.Miscellaneous.TryDownloadTrackVisualizer(finalPath, title, artist);

                    // 4. Verifica che il file sia stato effettivamente creato da FFmpeg
                    if (!File.Exists(finalPath))
                    {
                        return Results.Problem(detail: "Impossibile generare il video con FFmpeg.", statusCode: 500);
                    }

                    // 5. Restituisce il file creato
                    return Results.File(finalPath, contentType: "video/mp4", enableRangeProcessing: true);
                }
                catch (Exception ex)
                {
                    // Ritorna l'eccezione formattata invece di far crashare l'endpoint
                    return Results.Problem(detail: ex.Message, statusCode: 500);
                }
            });

        }

        // Scarica/cachea un'immagine e la restituisce con il Content-Type reale.
        // Con save=true scrive direttamente su file in streaming (niente doppio buffer).
        private static async Task<IResult> GetImage(int x, string url, string baseUrl, bool save)
        {
            string decodedUrl = Uri.UnescapeDataString(url);
            string safeFileName = $"{x}_" + string.Join("_", decodedUrl.Split(Path.GetInvalidFileNameChars())) + ".png";
            string P = Path.Combine(Program.cachedImmagesPath, safeFileName);

            if (save)
            {
                Directory.CreateDirectory(Program.cachedImmagesPath);

                if (File.Exists(P))
                {
                    return Results.File(P, contentType: "image/png", enableRangeProcessing: true);
                }
            }

            string targetUrl = decodedUrl.StartsWith("http") ? decodedUrl : baseUrl + decodedUrl;

            using HttpResponseMessage response = await c.GetAsync(targetUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            string contentType = response.Content.Headers.ContentType?.MediaType ?? "image/png";

            if (save)
            {
                await using (FileStream file = File.Create(P))
                {
                    await response.Content.CopyToAsync(file);
                }

                return Results.File(P, contentType, enableRangeProcessing: true);
            }

            byte[] imageBytes = await response.Content.ReadAsByteArrayAsync();
            return Results.Bytes(imageBytes, contentType);
        }
    }
}

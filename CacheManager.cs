using System.IO;
using System.Text.Json.Nodes;

namespace LOLLOMUSICX;

public enum ContentCachePageType
{
    Artist,
    Album,
    Playlist,
}


public class CacheManager
{


    public static void InsertInCache(JsonObject content, string key, ContentCachePageType type)
    {
        string DBpath = "";

        if (type == ContentCachePageType.Playlist) DBpath = Path.Join(Program.AppdataCachePath, "playlists.json");
        if (type == ContentCachePageType.Album) DBpath = Path.Join(Program.AppdataCachePath, "albums.json");
        if (type == ContentCachePageType.Artist) DBpath = Path.Join(Program.AppdataCachePath, "artists.json");

        if (!File.Exists(DBpath))
        {
            File.WriteAllText(DBpath, "{}");
        }


        var FileContent = JsonNode.Parse(File.ReadAllText(DBpath)) as JsonObject;

        FileContent[type == ContentCachePageType.Playlist ? $"VL{key}" : key] = content.DeepClone();


        File.WriteAllText(DBpath, FileContent.ToJsonString());

    }
    public static JsonObject GetFromCache(ContentCachePageType type, string key)
    {
        string DBpath = "";

        if (type == ContentCachePageType.Playlist) DBpath = Path.Join(Program.AppdataCachePath, "playlists.json");
        if (type == ContentCachePageType.Album) DBpath = Path.Join(Program.AppdataCachePath, "albums.json");
        if (type == ContentCachePageType.Artist) DBpath = Path.Join(Program.AppdataCachePath, "artists.json");

        var FileContent = JsonNode.Parse(File.ReadAllText(DBpath)) as JsonObject;

        if (!File.Exists(DBpath) || !FileContent.ContainsKey(key)) return [];

        return FileContent[key] as JsonObject;

    }

    public static void SaveHomeState(JsonObject content)
    {
        var P = Path.Join(Program.AppdataCachePath, "home.json");
        File.WriteAllText(P, content.ToJsonString());
    }
    public static JsonObject GetSavedHomeState()
    {
        var P = Path.Join(Program.AppdataCachePath, "home.json");

        if (!File.Exists(P)) return [];

        return JsonNode.Parse(File.ReadAllText(P)) as JsonObject;
    }


    public static void SaveLibraryState(JsonObject content)
    {
        var P = Path.Join(Program.AppdataCachePath, "library.json");
        File.WriteAllText(P, content.ToJsonString());
    }
    public static JsonObject GetSavedLibraryState()
    {
        var P = Path.Join(Program.AppdataCachePath, "library.json");

        if (!File.Exists(P)) return [];

        return JsonNode.Parse(File.ReadAllText(P)) as JsonObject;
    }


}

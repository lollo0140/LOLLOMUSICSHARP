namespace LOLLOMUSICX
{
    /// <summary>
    /// Chiave API Genius compilata dentro l'app, così l'app installata
    /// funziona senza dover configurare file o variabili d'ambiente.
    ///
    /// Il valore vero NON è in chiaro: sta offuscato in "GeniusKey.Local.cs",
    /// file escluso da git tramite .gitignore. Chi clona il repository trova
    /// solo questa classe e la build funziona comunque (senza chiave embedded):
    /// in quel caso si usano GENIUS_ACCESS_TOKEN o genius.json.
    /// </summary>
    internal static partial class GeniusKey
    {
        // Implementato esclusivamente in GeniusKey.Local.cs (non committato).
        // Se il file non esiste, questa chiamata viene rimossa dal compilatore.
        static partial void FillFromLocal(ref string token);

        // Decodifica il materiale offuscato. La chiave/byte array stanno solo
        // nel file locale ignorato da git.
        internal static string Decode(byte[] data, byte key)
        {
            if (data == null || data.Length == 0)
                return null;

            char[] chars = new char[data.Length];
            byte k = key;
            for (int i = 0; i < data.Length; i++)
            {
                chars[i] = (char)(data[i] ^ k);
                k = (byte)(k + 7);
            }

            return new string(chars);
        }

        public static string AccessToken
        {
            get
            {
                string token = null;
                FillFromLocal(ref token);
                return token;
            }
        }
    }
}

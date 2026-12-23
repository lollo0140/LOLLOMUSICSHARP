import { EInvokeJSON } from "./electronInvoker";


function StructurizePerformer(obj) {
    let artists = [];

    obj.forEach(a => {
        artists.push({
            name: a?.name,
            url: a?.url,
            img: a?.image_url
        });
    });

    return artists;
}

function StructurizeSongMakers(obj) {
    let makers = [];

    obj.forEach(m => {
        makers.push({
            label: m?.label,
            artists: StructurizePerformer(m?.artists)
        })
    });

    return makers;
}

function StructurizeSongInfo(obj) {

    const song = {
        id: obj?.id,
        artistsNames: obj?.artist_names,
        description: obj?.description?.plain,
        releaseDate: obj?.release_date,
        colors: {
            primary: obj?.song_art_primary_color,
            secondary: obj?.song_art_secondary_color,
            text: obj?.song_art_text_color
        },
        performances: StructurizeSongMakers(obj?.custom_performances)
    }



    return song;
}

function StructurizeArtistInfo(obj) {

    const artist = {
        id: obj?.id,
        name: obj?.name,
        url: obj?.url,
        img: obj?.header_image_url
    }

    return artist;
}







export async function SearchSongs(title, artist) {
    const res = await EInvokeJSON("geniusSearch", `${title} ${artist}`);


    if (res.hits.length < 1) {
        return undefined;
    }

    const best = res.hits[0].result;

    return best;
}


export async function GetSong(id) {
    return await EInvokeJSON("geniusSong", String(id));
}

/**
 * Dettagli di un artista Genius dall'id.
 * Restituisce { artist: {...} } oppure { error, message }.
 */
export async function GetArtist(id) {
    return await EInvokeJSON("geniusArtist", String(id));
}

/**
 * Canzoni di un artista Genius dall'id.
 * Restituisce { songs: [...], next_page: ... } oppure { error, message }.
 */
export async function GetArtistSongs(id, sort = "popularity", perPage = 20, page = 1) {
    return await EInvokeJSON("geniusArtistSongs", String(id), sort, perPage, page);
}


export async function FindSong(title, artist) {
    return await EInvokeJSON("geniusFindSong", title, artist);
}


// Cache in memoria delle info complete, chiave "titolo|artista" (minuscolo).
// Evita di rifare search + song + artist ogni volta che si torna sullo stesso brano.
const fullTrackInfoCache = new Map();

export async function GetFullTrackInfo(title, artist) {
    const cacheKey = `${String(title ?? "").trim().toLowerCase()}|${String(artist ?? "").trim().toLowerCase()}`;

    if (fullTrackInfoCache.has(cacheKey)) {
        return fullTrackInfoCache.get(cacheKey);
    }

    const searchResult = await SearchSongs(title, artist);


    console.log(`Genius results for: ${title} by ${artist}`, searchResult);


    if (searchResult.title != title || !searchResult?.primary_artist?.name.includes(artist)) {
        return undefined;
    }

    const artistId = searchResult?.primary_artist?.id;
    const songId = searchResult?.id;

    if (!songId || !artistId) {
        return undefined;
    }

    const [trInfo, artInfo] = await Promise.all([GetSong(songId), GetArtist(artistId)]);

    const result = {
        track: StructurizeSongInfo(trInfo.song),
        artist: StructurizeArtistInfo(artInfo.artist)
    };

    fullTrackInfoCache.set(cacheKey, result);

    return result;
}

import { EInvokeJSON } from "./electronInvoker";

export async function GetArtistPage(id) {

    if (navigator.onLine) {
        console.log("online result ---------- " + id);
        return await EInvokeJSON("getPageData", "artist", id)
    }

    console.log("offline result ---------- " + id);
    return GetSavedPage(id, "artist");

}

export async function GetAlbumPage(id) {

    if (navigator.onLine) {
        console.log("online result ---------- " + id);
        return await EInvokeJSON("getPageData", "album", id)
    }

    console.log("offline result ---------- " + id);
    return GetSavedPage(id, "album");

}

export async function GetPlaylistPage(id) {

    if (navigator.onLine) {
        console.log("online result ---------- " + id);
        return await EInvokeJSON("getPageData", "playlist", id)
    }

    console.log("offline result ---------- " + id);
    return GetSavedPage(id, "playlist");

}


// library home album artist playlist

export async function GetCached(key, type) {

    const res = await EInvokeJSON("getFromCache", key, type);

    console.log(res);

    return res;
}

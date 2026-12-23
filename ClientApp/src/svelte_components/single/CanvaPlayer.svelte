<script>
    import { flushSync, onDestroy } from "svelte";
    import { fade } from "svelte/transition";
    import { index, queue } from "../../routes/audioPlayer/playerStore";
    import { GetImmageUrl } from "../../scripts/immages";
    import { settings } from "../../stores/settingsStore";

    const FALLBACK = "/assets/defpng/def_song_icon.png";
    const CANVA_API = "http://127.0.0.1:8001/api/canva";
    const MAX_CACHE = 4; // ~4MB: solo handoff/preload, la cache vera resta in C#

    // ---------- cache blob: UNICO proprietario degli object URL ----------
    const blobCache = new Map(); // songKey -> objectURL

    function cachePut(key, url) {
        // doppione (main + preload hanno fetchato la stessa traccia):
        // sopravvive solo quello già in cache
        const existing = blobCache.get(key);
        if (existing) {
            URL.revokeObjectURL(url);
            return;
        }

        blobCache.set(key, url);

        // eviction LRU, senza mai toccare il canvas in riproduzione
        while (blobCache.size > MAX_CACHE) {
            let evicted = false;
            for (const [k, u] of blobCache) {
                if (k !== songKey(current)) {
                    URL.revokeObjectURL(u);
                    blobCache.delete(k);
                    evicted = true;
                    break;
                }
            }
            if (!evicted) break;
        }
    }

    onDestroy(() => {
        for (const url of blobCache.values()) URL.revokeObjectURL(url);
        blobCache.clear();
    });

    // ---------- helpers ----------

    function songKey(song) {
        if (!song) return "";
        return `${song.title ?? ""}|${song.artists?.[0]?.artistName ?? ""}`;
    }

    function fetchCanva(song, signal) {
        const params = new URLSearchParams({
            title: song.title,
            artist: song.artists?.[0]?.artistName,
        });
        return fetch(`${CANVA_API}?${params}`, { signal }).then((r) => {
            if (!r.ok) throw new Error(`HTTP ${r.status}`);
            return r.blob();
        });
    }

    // rilascio deterministico dei buffer decodificati quando il <video> esce dal DOM
    function freeMedia(node) {
        return {
            destroy() {
                node.pause();
                node.removeAttribute("src");
                node.load();
            },
        };
    }

    // ---------- stato ----------

    let current = $derived($queue[$index]);

    let src = $state(""); // object URL del canvas corrente
    let playedSrc = $state(""); // canvas che ha effettivamente fatto "play"
    let imageFailed = $state(false);

    let currentSongImmage = $derived.by(() => {
        if (!current?.thumbnails?.length || current.type === "none")
            return FALLBACK;
        const thumb = current.thumbnails[1] ?? current.thumbnails[0];
        const url = typeof thumb === "string" ? thumb : thumb?.url;
        return (
            url?.replace("=w120-h120-l90-rj", "=w512-h512-l90-rj") ?? FALLBACK
        );
    });

    let displaySrc = $derived(imageFailed ? FALLBACK : currentSongImmage);

    // reset del fallback quando cambia traccia
    $effect(() => {
        void current;
        imageFailed = false;
    });

    // ---------- canvas traccia corrente ----------

    $effect(() => {
        src = "";
        const song = current;

        if ($settings?.player?.showcanvas) {
            if (
                !song ||
                song.type === "video" ||
                !song.title ||
                !song.artists?.[0]?.artistName
            ) {
                src = "";
                return;
            }

            const key = songKey(song);

            // già in cache (es. preloadato)? usa subito, zero fetch
            const cached = blobCache.get(key);
            if (cached) {
                src = cached;
                return; // l'URL è della cache: nessun revoke qui
            }

            const controller = new AbortController();
            let cancelled = false;

            fetchCanva(song, controller.signal)
                .then((blob) => {
                    const url = URL.createObjectURL(blob);
                    cachePut(key, url);
                    // setta src solo se questa traccia è ancora quella corrente
                    if (!cancelled && songKey(current) === key) {
                        src = blobCache.get(key);
                    }
                })
                .catch(() => {}); // errore/abort: resta l'immagine

            return () => {
                cancelled = true;
                controller.abort();
                src = ""; // stacca il video; il blob lo gestisce la cache
            };
        }
    });

    // ---------- preload traccia successiva ----------

</script>

{#if $settings?.player?.showcanvas}
    {#if !src || playedSrc !== src}
        <img
            in:fade
            class="currentImg"
            src={GetImmageUrl(displaySrc, 300)}
            alt=""
            onerror={() => (imageFailed = true)}
        />
    {/if}

    {#if src}
        <!-- svelte-ignore a11y_media_has_caption -->
        <video
            use:freeMedia
            style={playedSrc !== src ? "opacity: 0; height: 0px;" : ""}
            onplay={() => (playedSrc = src)}
            loop
            autoplay
            {src}
        ></video>
    {/if}
{:else}
    <img
        in:fade
        class="currentImg"
        src={GetImmageUrl(displaySrc, 300)}
        alt=""
        onerror={() => (imageFailed = true)}
    />
{/if}

<style>
    video {
        border: rgba(255, 255, 255, 0.2) solid 1px;
        width: 284px;
        height: 400px;
        object-fit: cover;
        border-radius: 15px;

        margin-bottom: -100px;

        -webkit-mask-image: linear-gradient(
            to bottom,
            rgba(0, 0, 0, 1) 60%,
            rgba(0, 0, 0, 0) 100%
        );
        mask-image: linear-gradient(
            to bottom,
            rgba(0, 0, 0, 1) 60%,
            rgba(0, 0, 0, 0) 100%
        );

        transition: all 0.5s;

        pointer-events: none;
    }

    .currentImg {
        width: 286px;
        height: 288px;

        border-radius: 15px;

        outline: 1px solid rgba(255, 255, 255, 0.2);
        outline-offset: -1px;

        object-fit: cover;
    }
</style>

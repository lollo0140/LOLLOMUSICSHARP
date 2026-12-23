<script>
    import { onMount } from "svelte";
    import { NavigateTo } from "../../scripts/navigationScript";
    import { GetDefPng } from "../../scripts/defPngManager";
    import {
        downloaded,
        DownloadSong,
        likedSongs,
        SetVideoLike,
    } from "../../stores/songDataBase.js";
    import { openContextMenu } from "../../routes/ContextMenu.svelte";
    import { queue, index } from "../../routes/audioPlayer/playerStore";
    import { GetImmageUrl } from "../../scripts/immages";

    let {
        onclick,
        content,
        elIndex,
        renderPhoto = true,
        fatherId = undefined,
    } = $props();

    let Liked = $derived($likedSongs.has(content.id));

    let IsLocal = $derived($downloaded.has(content.id));

    let imgurl = $state("");

    async function SetDefault() {
        imgurl = await GetDefPng("track");
    }

    let fullInfos = $derived.by(() => {
        return {
            ...content,
            playlistId: fatherId,
        };
    });

    onMount(() => {
        if (renderPhoto) {
            imgurl = content.thumbnails[0];
        }
    });
</script>

<!-- svelte-ignore a11y_no_static_element_interactions -->
<div
    class="button {($queue?.[$index]?.id ?? '') === content.id ? 'active' : ''}"
    oncontextmenu={(e) => {
        e.preventDefault();
        openContextMenu(e, fullInfos, false);
    }}
>
    <div class="button-content">
        {#if content.type != "none" && content?.id != undefined}
            <button {onclick} class="song-button">.</button>

            {#if renderPhoto}
                <img
                    class={content.type === "video" ? "videoImg" : ""}
                    src={GetImmageUrl(imgurl, 30, true)}
                    alt=""
                    decoding="async"
                    loading="lazy"
                    onerror={() => {
                        SetDefault();
                    }}
                />
            {/if}

            <div class="data-strip" style="pointer-events: none;">
                <div
                    style="display: flex; flex-direction: row; align-items: center; pointer-events: none;"
                >
                    {#if content.explicit}
                        <img
                            class="badge"
                            src="/assets/badge/explicitbadge.png"
                            alt=""
                        />
                    {/if}

                    <p class="text">
                        {content?.title?.toUpperCase() ??
                            content?.itemTitle?.toUpperCase()}
                    </p>
                </div>

                <div class="subtext" style="pointer-events: none;">
                    {#each content.artists as art, i}
                        {#if art.artistId}
                            <!-- svelte-ignore node_invalid_placement_ssr -->
                            <button
                                style="pointer-events: all;"
                                class="link"
                                onclick={(e) => {
                                    e.stopPropagation();
                                    NavigateTo("/artists", [
                                        `browseid=${art.artistId}`,
                                    ]);
                                }}
                            >
                                {content.artists[i + 1]
                                    ? art?.artistName?.toUpperCase() + ","
                                    : art?.artistName?.toUpperCase()}
                            </button>
                        {:else if art.channelId}
                            <p>
                                {art?.channelName?.toUpperCase() ??
                                    art?.artistName?.toUpperCase()}
                            </p>
                        {/if}
                    {/each}

                    {#if content.album}
                        <p style="pointer-events: none;">•</p>
                        <!-- svelte-ignore node_invalid_placement_ssr -->
                        <button
                            class="link"
                            style="pointer-events: all; margin-left: -5px; pointer-events: all;"
                            onclick={(e) => {
                                e.stopPropagation();
                                NavigateTo("/album", [
                                    `browseid=${content.album.albumId}`,
                                ]);
                            }}
                        >
                            {content.album.titleName.toUpperCase()}
                        </button>
                    {/if}

                    <p style="pointer-events: none;">•</p>
                    <p style="pointer-events: none;" class="cont-type">
                        {content?.type?.toUpperCase() ?? ""}
                    </p>
                </div>
            </div>

            <div class="actions-div" style="pointer-events: all;">
                <button
                    style="opacity: {Liked ? '1' : '0.3'};"
                    onclick={() => {
                        SetVideoLike(content.id, !Liked);
                        Liked = !Liked;
                    }}
                >
                    <img style="outline: none;" src="/assets/badge/like.png" alt="" />
                </button>
                <button
                    onclick={() => {
                        if (!IsLocal) {
                            DownloadSong(content);
                        }
                    }}
                    style="opacity: {IsLocal ? '1' : '0.3'};"
                >
                    <img style="outline: none !important;" src="/assets/badge/local.png" alt="" />
                </button>
            </div>

            <p style="pointer-events: none;" class="song-index">
                {elIndex + 1}
            </p>
        {:else}
            <div class="unavabile">
                <p class="unavabile-title">
                    {content?.itemTitle?.toUpperCase() ?? ""}
                </p>
                <p class="unavabile-label">VIDEO UNAVABILE</p>
            </div>

            <p style="pointer-events: none;" class="song-index">
                {elIndex + 1}
            </p>
        {/if}
    </div>
</div>

<style>
    .unavabile {
        height: 100%;

        display: flex;
        flex-direction: column;

        align-items: start;
        justify-content: center;

        color: white;
        padding-left: 10px;
    }

    .unavabile-title {
        margin: 0px;
        font-size: 17px;
        font-weight: 800;
    }

    .unavabile-label {
        margin: 0px;
        font-size: 15px;
        opacity: 0.7;
        font-weight: 700;
    }

    .active {
        left: 40px !important;
        background: rgba(255, 255, 255, 0.15) !important;
    }

    .actions-div {
        position: absolute;

        display: flex;
        flex-direction: row;
        align-content: center;
        justify-content: space-between;

        right: 70px;

        gap: 5px;
    }

    .actions-div button {
        width: 30px;
        height: 30px;

        background: rebeccapurple;

        margin: 0px;
        padding: 0px;

        border: none;
        background: none;

        display: flex;

        align-items: center;
        align-content: center;
        justify-content: center;

        cursor: pointer;

        transition: all 200ms;
    }

    .actions-div button:hover {
        opacity: 1 !important;
    }

    .actions-div button img {
        width: 22px;
        height: 22px;

        margin: 0px;
        border: none;
        border-radius: 0px;

        object-fit: cover;
    }

    .song-button {
        position: absolute;

        left: 0px;
        top: 0px;
        right: 0px;
        bottom: -3px;

        border: none;
        padding: 0px;
        margin: 0px;

        opacity: 0;

        cursor: pointer;
    }

    .link {
        background: none;
        border: none;
        height: 21px;

        color: rgba(255, 255, 255, 1);
        font-weight: 800;

        margin-bottom: -1px;
        margin-left: 0px;
        margin-right: 0px;

        max-width: 170px;
        width: max-content;

        white-space: nowrap;

        text-overflow: ellipsis;
        overflow: hidden;

        backdrop-filter: none;
        text-align: start;
        cursor: pointer;
    }

    .link:hover {
        transform: translateX(0px);
        box-shadow: none;

        text-decoration: underline;
    }

    .song-index {
        position: absolute;

        right: 15px;

        font-size: 16px;
        font-weight: 600;
        color: rgba(255, 255, 255, 0.6);
    }

    .badge {
        width: 12px;
        height: 17px;

        margin: 0px;
        margin-right: 5px;

        border: none;
        background: none;
    }

    .button {
        left: 0px;

        display: flex;

        position: relative;


        border-bottom: 1px solid rgba(255, 255, 255, 0.3);
        background: rgba(255, 255, 255, 0);
        border-radius: 15px;

        width: 100%;
        height: 55px;
        padding: 0px;

        cursor: pointer;

        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275) !important;
    }

    .button-content {
        position: relative;

        display: flex;
        flex-direction: row;

        align-items: center;

        width: 100%;
    }

    img {


        width: 44px;
        height: 44px;

        margin-left: 6px;


        border-radius: 10px;
        outline: 1px solid rgba(255, 255, 255, 0.2);
        outline-offset: -1px;

        object-fit: cover;
    }

    .data-strip {
        display: flex;
        flex-direction: column;

        align-items: start;

        justify-content: center;

        color: white;

        margin-left: 9px;
    }

    .text {
        display: inline-block; /* Garantisce che max-width venga rispettato */
        max-width: 500px;
        height: 20px;

        overflow: hidden;
        white-space: nowrap; /* Massima compatibilità per l'effetto */
        text-overflow: ellipsis;

        font-size: 17px;
        font-weight: 800;
        margin: 0px;
    }

    .cont-type {
        margin-top: 0px !important;

        font-size: 15px;
        font-weight: 800;

        opacity: 0.55;
    }

    .subtext {
        display: flex;

        align-items: center;
        justify-content: start;
        justify-items: center;

        font-weight: 500;
        font-size: 15px;

        max-width: 600px;

        opacity: 0.7;
    }

    .subtext p {
        color: white;

        margin: 0px;
        margin-right: 5px;
    }

    .button:hover {
        transform: translateX(5px);

        background: rgba(255, 255, 255, 0.1);
        z-index: 2;
    }

    .videoImg {
        width: 72px;
        object-fit: cover;
    }
</style>

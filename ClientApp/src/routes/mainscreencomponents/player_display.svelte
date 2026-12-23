<script>
    import { fade } from "svelte/transition";
    import {
        NavigateToAlbum,
        NavigateToArtist,
    } from "../../scripts/navigationScript";
    import LoadingAnimation from "../../svelte_components/reusable/LoadingAnimation.svelte";
    import NextUpPannel from "../../svelte_components/single/NextUpPannel.svelte";
    import {
        queue,
        index,
        playState,
        loading,
    } from "../audioPlayer/playerStore.js";
    import { GetImmageUrl } from "../../scripts/immages";
    import {
        downloaded,
        DownloadSong,
        likedSongs,
        SetVideoLike,
    } from "../../stores/songDataBase";
    import { openContextMenu } from "../ContextMenu.svelte";
    import LyricsBox from "../../svelte_components/single/LyricsBox.svelte";
    import CanvaPlayer from "../../svelte_components/single/CanvaPlayer.svelte";
    import Artistinfo from "../../svelte_components/single/trackandartist.svelte";
    import Trackandartist from "../../svelte_components/single/trackandartist.svelte";

    let currentSong = $derived.by(() => {
        return $queue[$index] ?? undefined;
    });

    $effect( () => {
        currentSong;

        lyricsVisible = false;

    })

    let Liked = $derived($likedSongs.has(currentSong.id));

    let IsLocal = $derived($downloaded.has(currentSong.id));

    let lyricsVisible = $state(false);
</script>

{#if currentSong != undefined}
    <main>
        <div class="current">
            <CanvaPlayer />

            {#if $loading}
                <div transition:fade class="loading-div">
                    <div>
                        <LoadingAnimation />
                    </div>
                </div>
            {/if}

            <div class="track-actions">
                <button
                    onclick={() => {
                        SetVideoLike(currentSong.id, !Liked);
                        Liked = !Liked;
                    }}
                    style="opacity: {Liked ? '1' : '0.3'};"
                >
                    <img src="assets/badge/like.png" alt="" />
                </button>
                <button
                    onclick={() => {
                        if (!IsLocal) {
                            DownloadSong(currentSong);
                        }
                    }}
                    style="opacity: {IsLocal ? '1' : '0.3'};"
                >
                    <img src="assets/badge/local.png" alt="" />
                </button>
                <button
                    class="page-menu"
                    onclick={(e) => {
                        openContextMenu(e, currentSong, false);
                    }}
                >
                    <img src="assets/buttons/more_options.png" alt="" />
                </button>
                <button
                    onclick={() => {
                        navigator.clipboard.writeText(
                            `https://www.youtube.com/watch?v=${currentSong.id}`,
                        );
                    }}
                >
                    <img src="assets/buttons/share.png" alt="" />
                </button>
            </div>

            <div class="currentInfo">
                <p class="currentTitile">{currentSong?.title?.toUpperCase()}</p>
                <div class="currentArtist">
                    {#each currentSong?.artists ?? [] as A, i}
                        {#if A?.artistId}
                            <button
                                class="artButton"
                                onclick={() => {
                                    NavigateToArtist(A.artistId);
                                }}
                            >
                                {currentSong.artists[i + 1] != undefined
                                    ? A.artistName.toUpperCase() + ","
                                    : A.artistName.toUpperCase()}
                            </button>
                        {:else if A?.channelId}
                            <button class="artButton">
                                {currentSong.artists[i + 1] != undefined
                                    ? A.channelName.toUpperCase() + ","
                                    : A.channelName.toUpperCase()}
                            </button>
                        {/if}
                    {/each}
                </div>

                {#if currentSong?.album?.albumId}
                    <button
                        onclick={() => {
                            NavigateToAlbum(currentSong.album.albumId);
                        }}
                        class="albButton"
                    >
                        {currentSong?.album?.titleName?.toUpperCase()}
                    </button>
                {/if}
            </div>

            <NextUpPannel />

            {#if lyricsVisible}
                <LyricsBox />
            {:else}
                <button
                    onclick={() => {
                        lyricsVisible = true;
                    }}
                    class="show-lyrics"
                >
                    <p>SHOW LYRICS</p>
                </button>
            {/if}

            <Trackandartist />
        </div>
    </main>
{/if}

<style>
    .show-lyrics {
        cursor: pointer;

        background: rgba(255, 255, 255, 0.05);
        outline: 1px solid rgba(255, 255, 255, 0.2);
        outline-offset: -1px;

        border: none;
        border-radius: 15px;

        color: white;
        margin: 0px;
        font-size: 20px;
        font-weight: 800;


        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275) !important;
    }

    .show-lyrics:hover {
        transform: scale(1.01) translateY(-4px);
    }

    .show-lyrics p {
        margin: 16px;
        text-align: start;
        opacity: 0.4;
    }

    .track-actions {
        border-top: rgba(255, 255, 255, 0.3) solid 1px;
        border-bottom: rgba(255, 255, 255, 0.3) solid 1px;

        margin-left: 10px;
        margin-right: 10px;

        height: 50px;

        display: flex;
        flex-direction: row;

        align-items: center;
        justify-content: center;

        gap: 20px;
    }

    .track-actions button {
        background: none;
        border: none;

        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275) !important;

        cursor: pointer;
    }

    .track-actions button:hover {
        transform: scale(1.1);
    }

    .loading-div {
        border: 1px transparent solid;
        border-radius: 15px;

        position: absolute;

        width: 284px;
        height: 288px;

        overflow: hidden;
    }

    .loading-div div {
        width: 284px;
        height: 288px;
        transform: scale(3);
    }

    .current {
        display: flex;
        flex-direction: column;
        gap: 20px;
        padding: 10px;

        overflow-y: scroll;

        /* Per Firefox */
        scrollbar-width: none;

        /* Per Internet Explorer e legacy Edge */
        -ms-overflow-style: none;
    }

    .current::-webkit-scrollbar {
        display: none !important;
    }

    .currentInfo {
        color: white;

        display: flex;
        flex-direction: column;
        gap: 3px;
    }

    .currentTitile {
        font-size: 20px;
        font-weight: 800;

        margin: 0px;
    }

    .currentArtist {
        display: flex;
        flex-direction: row;
        flex-wrap: wrap;
        gap: 6px;
    }

    .artButton {
        padding: 0px;
        margin: 0px;
        background: none;
        border: none;
        color: white;
        font-size: 17px;
        opacity: 0.7;
        font-weight: 800;

        white-space: nowrap;

        cursor: pointer;
    }

    .albButton {
        padding: 0px;
        margin: 0px;
        background: none;
        border: none;
        color: white;
        font-size: 17px;
        opacity: 0.5;
        font-weight: 700;

        cursor: pointer;

        text-align: start;
    }

    .artButton:hover,
    .albButton:hover {
        text-decoration: underline;
    }

    main {
        display: flex;
        flex-direction: column;
    }

    .currentInfo {
        display: flex;
        flex-direction: column;

        align-items: start;
        justify-content: center;
    }
</style>

<script>
    import { goto } from "$app/navigation";
    import { fly } from "svelte/transition";
    import { queue, index } from "../../routes/audioPlayer/playerStore.js";
    import { GetDefPng } from "../../scripts/defPngManager.js";

    let nextSong = $derived($queue?.[$index + 1]);

    let src = $derived.by(() => {
        if (!nextSong?.thumbnails || nextSong.thumbnails.length === 0) {
            return "/assets/defpng/def_song_icon.png";
        }

        if (nextSong.type === "none") {
            return "/assets/defpng/def_song_icon.png";
        }

        const targetThumb = nextSong.thumbnails[1] ?? nextSong.thumbnails[0];

        if (typeof targetThumb === "string") {
            return targetThumb.replace(
                "=w120-h120-l90-rj",
                "=w512-h512-l90-rj",
            );
        }

        if (targetThumb?.url) {
            return targetThumb.url.replace(
                "=w120-h120-l90-rj",
                "=w512-h512-l90-rj",
            );
        }

        return "/assets/defpng/def_song_icon.png";
    });
</script>

<button in:fly={{ y: -100 }} onclick={() => goto("/queue")} class="container">
    {#if nextSong != undefined}
        <img src={nextSong?.thumbnails?.[0]} alt="" />
    {/if}

    <div class="content">
        {#if nextSong != undefined}
            <p class="label">NEXT UP</p>

            <div class="text">
                <p class="title">{nextSong?.title?.toUpperCase()}</p>
                <p class="artist">
                    {nextSong?.artists?.[0]?.artistName?.toUpperCase()}
                </p>
            </div>
        {:else}
            <p class="label">END OF THE QUEUE</p>
        {/if}
    </div>
</button>

<style>
    .text {
        position: relative;
        display: flex;
        flex-direction: column;
        align-items: start;

        text-align: start;
    }

    .title {
        margin: 0px;

        color: white;
        font-weight: 800;
        font-size: 20px;
    }
    .artist {
        margin: 0px;

        color: white;
        font-weight: 700;
        font-size: 15px;
        opacity: 0.7;
    }

    .container {
        cursor: pointer;

        position: relative;

        padding: 0px;

        border: none;
        background: none;

        overflow: hidden;

        background: rgba(255, 255, 255, 0.05);
        outline: 1px solid rgba(255, 255, 255, 0.2);
        outline-offset: -1px;
        border-radius: 15px;

        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275) !important;
    }

    .container:hover {
        transform: scale(1.01) translateY(-4px);
    }

    .container img {
        object-fit: cover;
        width: 100%;
        height: 100%;

        left: 0px;
        top: 0px;

        position: absolute;

        filter: blur(10px) brightness(0.8);
    }

    .content {
        margin: 16px;

        display: flex;

        flex-direction: column;

        align-items: start;
        justify-content: center;

        gap: 5px;
    }

    .label {
        color: white;
        margin: 0px;
        font-size: 20px;
        font-weight: 800;
        opacity: 0.4;
    }
</style>

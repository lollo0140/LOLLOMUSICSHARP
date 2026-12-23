<script>
    import { fly } from "svelte/transition";
    import { index, queue } from "../../routes/audioPlayer/playerStore";
    import { ESend } from "../../scripts/electronInvoker";
    import {
        FindSong,
        GetArtist,
        GetFullTrackInfo,
        SearchSongs,
    } from "../../scripts/geniusApi";

    let detailsVisible = $state(false);

    let currentSong = $derived.by(() => {
        return $queue[$index] ?? undefined;
    });

    let geniusResult = $state(undefined);
    let loading = $state(true);

    $effect(async () => {
        loading = true;

        geniusResult = await GetFullTrackInfo(
            currentSong?.title,
            currentSong?.artists?.[0]?.artistName,
        );

        loading = false;
        console.log(geniusResult);
    });
</script>

{#if !loading && geniusResult != undefined}
    <button
        in:fly={{ y: -100 }}
        class="art-container"
        onclick={() => {
            ESend("openBrowser", geniusResult?.artist?.url);
        }}
    >
        <img
            src={geniusResult?.artist?.img}
            alt={geniusResult?.name ?? "Immagine artista"}
        />

        <div class="art-overlay">
            <p class="about">ABOUT</p>
            <p class="artist-name">
                {geniusResult?.artist?.name?.toUpperCase()}
            </p>
        </div>
    </button>

    <button
        in:fly={{ y: -100 }}
        onclick={() => {
            detailsVisible = true;
        }}
        class="infos {detailsVisible ? '' : 'infosclosed'}"
        style="background: linear-gradient(
  to bottom,
  {geniusResult?.track?.colors?.secondary ?? '#000000'}50,
  {geniusResult?.track?.colors?.primary ?? '#000000'}80
); color: {geniusResult?.track?.colors?.text};"
    >
        <div class="info-content">
            <div class="section-controlls">
                <p class="sec-label">ABOUT TRACK</p>

                {#if detailsVisible}
                    <a
                        href="#close"
                        role="button"
                        class="close-button"
                        onclick={(e) => {
                            e.preventDefault();
                            e.stopPropagation();
                            detailsVisible = false;
                        }}
                    >
                        <img
                            src="/assets/windowbuttons/close.png"
                            alt="Chiudi"
                        />
                    </a>
                {/if}
            </div>

            {#if detailsVisible}
                <div class="labels-container">
                    {#each geniusResult?.track?.performances as p}
                        <div
                            class="divider"
                            style="background-color: {geniusResult?.track
                                ?.colors?.text};"
                        ></div>

                        <div class="details-buttons-container">
                            <p class="details-label">
                                {p?.label?.toUpperCase()}
                            </p>
                            {#each p?.artists as a}
                                <a
                                    class="link"
                                    onclick={() => ESend("openBrowser", a?.url)}
                                >
                                    {a?.name}
                                </a>
                            {/each}
                        </div>
                    {/each}
                </div>
            {/if}
        </div>
    </button>
{/if}

<style>
    .close-button {
        padding: 0px;
        background: transparent;
        border: none;

        width: 15px;
        height: 15px;

        opacity: 0.5;
    }

    .close-button img {
        width: 100%;
        height: 100%;
    }

    .section-controlls {
        display: flex;
        align-items: center;
        justify-content: space-between;

        margin: 16px;
    }

    .divider {
        width: 60%;
        height: 2px;
        opacity: 0.1;

        margin-top: -5px;
        margin-bottom: -5px;
    }

    .labels-container {
        display: flex;
        flex-direction: column;

        justify-content: center;
        align-items: start;

        margin: 15px;

        gap: 25px;
    }

    .info-content {
        text-align: left;
    }

    .sec-label {
        margin: 0px;
        font-size: 20px;
        font-weight: 800;
        opacity: 0.4;
    }

    .details-label {
        font-weight: 700;
        margin: 0px;
        opacity: 0.6;
    }

    .link {
        font-size: 15px;
        margin: 5px;
    }

    .details-buttons-container {
        display: flex;
        flex-direction: column;
    }

    .infos {
        cursor: pointer;

        padding: 0px;

        outline: 1px solid rgba(255, 255, 255, 0.2);
        outline-offset: -1px;
        border-radius: 15px;

        border: none;

        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275) !important;
    }

    .infosclosed:hover {
        transform: scale(1.01) translateY(-4px);
    }

    .art-container {
        position: relative;
        height: 150px;
        overflow: hidden;
        border-radius: 15px;

        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275) !important;

        background: none;
        border: none;

        cursor: pointer;
    }

    .art-container:hover {
        transform: scale(1.01) translateY(-4px);
    }

    .art-container img {
        position: absolute;
        inset: 0;
        width: 100%;
        height: 100%;
        opacity: 1;
        object-fit: cover;
        outline: 1px solid rgba(255, 255, 255, 0.2);
        outline-offset: -1px;
        border-radius: 15px;
    }

    .art-overlay {
        position: absolute;
        inset: 0;
        width: 100%;
        height: 100%;
        color: white;
        background: linear-gradient(
            to top,
            rgba(0, 0, 0, 0.88),
            rgba(0, 0, 0, 0.25)
        );
        overflow-y: auto;

        display: flex;
        flex-direction: column;
        align-items: left;
        justify-content: end;
        text-align: left;
        padding: 16px;
        box-sizing: border-box;
    }

    .artist-name {
        margin: 0 0 0px 0;
        font-weight: 900;
        font-size: 30px;
        line-height: 1.1;
    }

    .about {
        margin: 0px;
        font-size: 20px;
        font-weight: 800;
        opacity: 0.4;
    }
</style>

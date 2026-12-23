<script module>
    let ImmersiveMode = $state(false);
    export function SetImmersiveMode(state) {
        ImmersiveMode = state;
    }
</script>

<script>
    import { fly } from "svelte/transition";
    import { index, queue } from "../audioPlayer/playerStore";
    import NavigationBar from "./navigation_bar.svelte";
    import PlayerDisplay from "./player_display.svelte";
    import UpperBar from "./UpperBar.svelte";
    import ImmersiveDisplay from "./ImmersiveDisplay.svelte";
    import { onMount } from "svelte";

    let currentTrack = $derived($queue[$index]);

    let nonVisible = $state(false);

    onMount(() => {
        window.addEventListener("blur", () => {
            nonVisible = true;
        });

        window.addEventListener("focus", () => {
            nonVisible = false;
        });
    });

    let { children } = $props();

    let pageContent = $state();
</script>

<div class="content">
    {#if !ImmersiveMode}
        <div
            in:fly={{ y: 100, delay: 200 }}
            out:fly={{ y: 100 }}
            class="app-content"
        >
            <div
                style={currentTrack === undefined || nonVisible  ? "right: 0px;" : ""}
                class="app-navigator lollo-appstyle-DivContainer"
            >
                <nav
                    class="lollo-appstyle-DivContainer"
                    style="border-radius: 23px;"
                >
                    <NavigationBar />
                </nav>

                <div
                    bind:this={pageContent}
                    class="content-renderer lollo-appstyle-DivContainer"
                >
                    {@render children()}
                </div>
            </div>

            {#if currentTrack && !nonVisible}
                <div
                    transition:fly={{ x: 200 }}
                    class="display lollo-appstyle-DivContainer"
                >
                    <PlayerDisplay />
                </div>
            {/if}
        </div>
    {:else}
        <ImmersiveDisplay />
    {/if}
</div>

<style>
    .content-renderer {
        position: absolute;

        left: 73px;
        top: 0px;
        bottom: 8px;
        right: 8px;

        background: transparent;
        border: transparent;

        overflow: hidden;
        overflow-x: hidden;
    }

    nav {
        position: absolute;

        left: 0px;
        top: 0px;
        bottom: 0px;

        width: 50px;

        border-radius: 20px;
    }

    .display {
        position: absolute;

        width: 306px;

        right: 0px;
        top: 0px;
        bottom: 0px;

        border-radius: 25px;
        overflow: hidden;
        overflow-y: auto;
        scrollbar-width: none;

        overflow-y: scroll;

        scrollbar-width: none;

        -ms-overflow-style: none;
    }

    .display::-webkit-scrollbar {
        display: none;
    }

    .app-navigator {
        position: absolute;

        left: 0px;
        right: 331px;
        top: 0px;
        bottom: 0px;

        border-radius: 25px;

        background: none;
        border: none;
    }

    .app-content {
        position: absolute;

        left: 0px;
        right: 0px;
        top: 0px;
        bottom: 0px;
    }

    .content {
        position: absolute;

        left: 15px;
        right: 15px;
        top: 65px;
        bottom: 15px;

        opacity: 1;
    }
</style>

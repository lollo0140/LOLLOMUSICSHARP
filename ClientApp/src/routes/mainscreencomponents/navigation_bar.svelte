<script module>
    let playlist = $state([]);

    async function loadList() {
        playlist = [];
        let content = await EInvokeJSON("getLibraryPlaylists");

        content = content.items;
        content.splice(0, 1);

        playlist = content;
    }

    export async function reloadSidebarList() {
        await loadList();
    }
</script>

<script>
    let onlineMod = $derived(navigator.onLine);

    import { onMount } from "svelte";
    import { NavigateTo } from "../../scripts/navigationScript.js";
    import NavBarPButton from "./navBarPButton.svelte";
    import LoadingAnimation from "../../svelte_components/reusable/LoadingAnimation.svelte";
    import { fly } from "svelte/transition";
    import { goto } from "$app/navigation";
    import { EInvokeJSON } from "../../scripts/electronInvoker.js";

    onMount(async () => {
        await loadList();
    });
</script>

<main>
    <div class="page-button-container">
        {#if onlineMod}
            <button class="page-button" onclick={() => NavigateTo("/")}>
                <img src="/assets/navbar/home.png" alt="" />
            </button>
        {/if}
        <button class="page-button" onclick={() => NavigateTo("/search")}>
            <img src="/assets/navbar/search.png" alt="" />
        </button>
        <button class="page-button" onclick={() => NavigateTo("/library")}>
            <img src="/assets/navbar/library.png" alt="" />
        </button>
        <!-- <button class="page-button" onclick={() => NavigateTo("/localfiles")}>
            <img src="/assets/navbar/folder.png" alt="" />
        </button> -->

        <div class="divider"></div>
    </div>

    <div class="library-elements">
        {#each playlist as P, i}
            <div class="p-button-container" transition:fly={{ x: -10, delay: 50 * i }}>
                <NavBarPButton content={P} />
            </div>
        {/each}
    </div>

    <button class="page-button" onclick={() => NavigateTo("/settings")}>
        <img src="/assets/navbar/settings.png" alt="" />
    </button>
</main>

<style>

    .p-button-container {
        background: transparent;
    }

    .library-elements {
        position: absolute;

        top: 200px;
        bottom: 55px;

        width: 100%;

        overflow-y: scroll;

        display: flex;
        flex-direction: column;
        align-items: center;
    }

    .library-elements::-webkit-scrollbar {
        display: none;
    }

    .divider {
        height: 3px;
        width: 30%;

        background: rgb(255, 255, 255);
        opacity: 0.4;

        border-radius: 10px;

        margin-left: 19px;
        margin-top: 10px;
        margin-bottom: 10px;
    }

    .page-button {
        width: 55px;
        height: 55px;

        padding: 0px;

        background: transparent;
        border: none;

        overflow: hidden;

        opacity: 0.7;

        cursor: pointer;
    }

    .page-button img {
        width: 30px;
        height: 30px;
    }

    .page-button:hover {
        opacity: 1;
    }

    .page-button-container {
        display: flex;
        flex-direction: column;
    }

    main {
        position: relative;

        left: 0px;
        right: 0px;
        bottom: 0px;
        top: 0px;

        height: 100%;

        display: flex;
        flex-direction: column;

        align-items: center;
        justify-content: space-between;
    }
</style>

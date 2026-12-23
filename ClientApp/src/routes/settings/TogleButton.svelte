<script>
    let { value, onactivation = () => {}, ondeactivation = () => {} } = $props();
</script>

<button
    aria-label="."
    onclick={() => {
        value = !value;

        if (value) {
            onactivation();
        } else {
            ondeactivation();
        }
    }}
>
    <div class="sliding">
        <div
            class="indicator"
            style="margin-left: {value ? '50%' : '0px'}; opacity:{value ? '1' : '0.5'};"
        ></div>
    </div>
</button>

<style>
    * {
        transition: all 0.4s cubic-bezier(0.175, 0.885, 0.32, 1.275);
    }

    .sliding {
        height: 20px;
        width: 55px;
    }

    .indicator {
        width: 50%;
        height: 100%;

        background: white;

        border-radius: 10px;
    }

    button {
        border: 1px rgba(255, 255, 255, 0.2) solid;
        background: rgba(255, 255, 255, 0.05);
        border-radius: 30px;

        padding: 4px;
        padding-left: 4px;
        padding-right: 4px;

        color: white;
        font-weight: 800;

        cursor: pointer;
    }
</style>

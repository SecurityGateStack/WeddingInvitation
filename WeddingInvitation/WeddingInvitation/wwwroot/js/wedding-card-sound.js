(() => {
    const base = document.querySelector("base")?.href ?? `${location.origin}/`;
    const music=new Audio( new URL("audio/mohammad_noori_aroosi 128.mp3", base).href);
    music.preload = "auto";
    music.loop = true;
    music.volume = 0.85;

    window.weddingCopy = async (text) => {
        try {
            await navigator.clipboard.writeText(text);
            return true;
        }
        catch {
            return false;
        }
    };

    function play() {
        music.currentTime = 0;
        const pending = music.play();
        if (pending && pending.catch) {
            pending.catch(() => { });
        }
    }

    window.weddingStage = {
        _off: null,
        attach(ref) {
            this.detach();
            let locked = false;
            let startY = 0;
            const move = (direction) => {
                if (locked || !document.querySelector(".stage.is-open")) {
                    return;
                }

                locked = true;
                window.setTimeout(() => {
                    locked = false;
                }, 680);

                try {
                    const result = ref.invokeMethodAsync("Move", direction);
                    if (result && result.catch) {
                        result.catch(() => { });
                    }
                }
                catch {
                }
            };
            const wheel = (event) => {
                if (!document.querySelector(".stage.is-open")) {
                    return;
                }

                event.preventDefault();
                if (Math.abs(event.deltaY) < 6) {
                    return;
                }

                move(event.deltaY > 0 ? 1 : -1);
            };
            const touchStart = (event) => {
                startY = event.changedTouches[0].clientY;
            };
            const touchEnd = (event) => {
                if (!document.querySelector(".stage.is-open")) {
                    return;
                }

                const delta = startY - event.changedTouches[0].clientY;
                if (Math.abs(delta) < 34) {
                    return;
                }

                move(delta > 0 ? 1 : -1);
            };

            window.addEventListener("wheel", wheel, { passive: false });
            window.addEventListener("touchstart", touchStart, { passive: true });
            window.addEventListener("touchend", touchEnd, { passive: true });
            document.documentElement.style.overflow = "hidden";
            this._off = () => {
                window.removeEventListener("wheel", wheel);
                window.removeEventListener("touchstart", touchStart);
                window.removeEventListener("touchend", touchEnd);
                document.documentElement.style.overflow = "";
            };
        },
        detach() {
            if (this._off) {
                this._off();
            }

            this._off = null;
        }
    };

    document.addEventListener("click", (event) => {
        const opener = event.target.closest("[data-open-card]");
        if (!opener || opener.dataset.soundPlayed === "true") {
            return;
        }

        opener.dataset.soundPlayed = "true";
        play();
    }, true);
})();

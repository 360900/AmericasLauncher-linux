#!/bin/bash
# americas-bridge.sh - Linux side of AmericasLauncher's "Linux - Bazzite (corgi)" runner.
# Called by the launcher (running under Proton) through: start.exe /unix /bin/bash ~/americas-bridge.sh ACTION LOG DONE [EXTRA]
# Actions: head | check | update | build | play | stop
action="$1"; log="$2"; done_file="$3"; extra="$4"

# Leave Proton's environment behind (the launcher's own Wine prefix, libraries...): keep only the desktop session.
if [[ -z "$AMERICAS_CLEAN" ]]; then
    keep=(HOME USER LOGNAME LANG LC_ALL DISPLAY WAYLAND_DISPLAY XDG_RUNTIME_DIR XDG_SESSION_TYPE
          XDG_CURRENT_DESKTOP DBUS_SESSION_BUS_ADDRESS XAUTHORITY PULSE_SERVER)
    args=(AMERICAS_CLEAN=1 "PATH=/usr/local/bin:/usr/bin:/bin:$HOME/.local/bin")
    for v in "${keep[@]}"; do [[ -n "${!v}" ]] && args+=("$v=${!v}"); done
    exec env -i "${args[@]}" /bin/bash "$0" "$@"
fi

REPO="$HOME/victory-brayan"
GAME="$HOME/.var/app/com.usebottles.bottles/data/bottles/bottles/Victory/drive_c/Game"
GAME_PREFIX="$HOME/.local/share/victory/proton/pfx"
WINESERVER="$HOME/.local/share/victory/proton-viewtree/files/bin/wineserver"

finish() { echo "${1:-0}" > "$done_file"; exit "${1:-0}"; }
exec >>"$log" 2>&1

case "$action" in
    head)
        git -C "$REPO" rev-parse HEAD || finish 1 ;;
    check)
        [[ -d "$REPO/.git" ]] || { echo missing; finish 0; }
        git -C "$REPO" fetch -q origin 2>/dev/null || { echo unknown; finish 0; }
        if [[ "$(git -C "$REPO" rev-parse HEAD)" == "$(git -C "$REPO" rev-parse '@{u}')" ]]; then echo uptodate; else echo update; fi ;;
    update)
        before="$(git -C "$REPO" rev-parse HEAD)"
        git -C "$REPO" pull --ff-only || { echo "[!!] git pull failed (a file of the repo was changed by hand?)."; finish 1; }
        after="$(git -C "$REPO" rev-parse HEAD)"
        if [[ "$before" == "$after" ]]; then
            echo "[ok] Already up to date (${after:0:7})."
        else
            echo "[ok] Updated ${before:0:7} -> ${after:0:7}. New commits:"
            git -C "$REPO" log --oneline --no-decorate -n 30 "$before..$after" | sed 's/^/    /'
            echo "Click Build to rebuild the emulator with them."
        fi ;;
    build)
        if pgrep -f "victory\.exe (run|play)" >/dev/null; then echo "[!!] Close the game before building."; finish 1; fi
        distrobox enter victory -- "$REPO/scripts/base.sh" "${VICTORY_BUILD:-victory-neo}" || { echo "[!!] Build failed."; finish 1; }
        echo "[ok] Built. On the next launch, let the shaders finish (being made at 0)." ;;
    play)
        IFS='|' read -r -a parts <<< "$extra"
        console="series-x"; [[ "${parts[0]}" == "s" ]] && console="series-s"
        for kv in "${parts[@]:1}"; do [[ "$kv" == *=* ]] && export "${kv%%=*}=${kv#*=}"; done
        # VIctory-Neo (Brayan's default since 30/11) has its own play options: anything after the game's
        # path replaces them, so --console is only given to victory-corgi.
        build="${VICTORY_BUILD:-victory-neo}"
        args=()
        if [[ "$build" == victory-corgi ]]; then
            args=(--console "$console")
            # corgi defaults (a launcher value wins). Neo clears VICTORY_* itself, so they are not set for it.
            export VICTORY_RENDER_SCALE="${VICTORY_RENDER_SCALE:-0.4}" VICTORY_POOL_NO_ASSERT="${VICTORY_POOL_NO_ASSERT:-1}"
        fi
        # VICTORY_ARGS: Neo play options from the launcher (spaces or commas: "--dlss,performance,--framegen,2").
        [[ "$build" == victory-neo && -n "${VICTORY_ARGS:-}" ]] && IFS=" ," read -r -a args <<< "$VICTORY_ARGS"
        echo "Linux side: run-nvidia.sh, build $build ${args[*]}"
        # VICTORY_CPUS (e.g. 0-11): the game only on those processors (taskset), such as the P-cores.
        pin=()
        [[ -n "${VICTORY_CPUS:-}" ]] && pin=(taskset -c "$VICTORY_CPUS") && echo "Linux side: on processors $VICTORY_CPUS only"
        "${pin[@]}" "$REPO/run-nvidia.sh" "$GAME" "${args[@]}" 2>&1 | tee "$HOME/victory-corgi.log"
        code="${PIPESTATUS[0]}"
        WINEPREFIX="$GAME_PREFIX" "$WINESERVER" -k 2>/dev/null
        finish "$code" ;;
    stop)
        pkill -INT -f "victory\.exe (run|play)"
        for _ in $(seq 1 30); do pgrep -f "victory\.exe (run|play)" >/dev/null || break; sleep 1; done
        pgrep -f "victory\.exe (run|play)" >/dev/null && { pkill -f "victory\.exe (run|play)"; sleep 3; }
        WINEPREFIX="$GAME_PREFIX" "$WINESERVER" -k 2>/dev/null
        grep -aq "pipeline library saved" "$HOME/victory-corgi.log" && echo "[ok] Pipelines saved." ;;
    *)
        echo "unknown action: $action"; finish 2 ;;
esac
finish 0

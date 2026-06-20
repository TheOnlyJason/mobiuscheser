# Möbius Chess

Two-player (hotseat) chess played on a board that is topologically a **Möbius
strip**. Take a long board (**16 cells around × 8 across**), give it a half-twist,
and join the ends into a loop. The two armies line up **across** the strip's width
and march **along** the loop — the long way around — toward each other. Because of
the half-twist, going off the seam brings you back on the far side **flipped**. It
runs entirely in the browser with **Three.js** — no install, no build.

## Run it

- **Double-click `web/index.html`**, or
- serve the folder (recommended):

```bash
cd web
python3 -m http.server 8000
# open http://localhost:8000
```

Three.js loads from a CDN, so you need internet on first load.

## How to play

- Click one of your pieces — legal destinations light up (**green** = move,
  **red** = capture).
- Click a highlighted square to move there.
- **Drag** to orbit the board, **scroll** to zoom.
- Players alternate (White first). **Capture the enemy king to win.**

### Rules (v1, intentionally simple)

- Standard piece movement and captures, but on the Möbius topology below.
- No check/checkmate, castling, en passant, or promotion yet — the game ends the
  moment a king is captured.

## The Möbius topology

The loop coordinate `f` (0 … NL−1) runs **around the loop** (the march
direction); the width coordinate `r` (0 … NW−1) runs **across the width** and is
bounded by the strip's edge. The single half-twist means crossing the seam
between `f = NL−1` and `f = 0` flips the width (`r → (NW−1) − r`).

Move generation uses the strip's **orientable double cover**: a plain cylinder of
circumference `2·NL` in the loop direction. Sliding/jumping happen normally on the
cylinder, then each cover cell is projected back to the board, flipping the width
on the "second" sheet. This handles every piece — including knights — with no
special seam cases: going once around the loop lands you on the mirrored side,
going around twice brings you home.

```
project(F, R):  Fm = ((F mod 2·NL) + 2·NL) mod 2·NL
                Fm < NL  ->  (Fm,      R)             # sheet A
                else     ->  (Fm − NL, (NW−1) − R)    # sheet B (width flipped)
```

The armies sit **half a loop apart** (White at loop 0/1, Black at NL/2 / NL/2+1),
leaving an equal empty buffer on each side — the seam falls in the buffer, so
there's no first-move contact across the join. They meet in the middle as pawns
march around the strip.

## Tuning

In `web/index.html` (constants near the top of the script):

- `NL`, `NW` — cells around the loop and across the width. A longer loop
  (`NL`) gives squarer-looking cells; `NW` is the back-rank size (keep at 8 for
  a standard army). `NL` should be even.
- `RADIUS`, `HALF_WIDTH` — band size/shape (keep `HALF_WIDTH < RADIUS`). A larger
  `RADIUS`/`HALF_WIDTH` ratio = thinner, more ribbon-like strip.
- `LIGHT`, `DARK` — square colors.
- Camera defaults: `camDist` (and the initial `orbitOffset`).

## Files

| File | Responsibility |
| --- | --- |
| `web/index.html` | The whole game: Möbius geometry, board mesh, pieces, move logic, UI |

## Older prototype (Unity)

The `Assets/`, `Packages/`, and `ProjectSettings/` folders hold an earlier
**Möbius "runner"** prototype (a marble rolling on the strip) for the native
Unity build. It's superseded by the browser chess game and can be removed if you
don't want it — just say the word.

# Game-Mode Badge Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Show whether the running cat is in normal or game (admin) mode, and let the third tile switch between them.

**Architecture:** `Cat` gains an elevation check on the process that owns `KuroCatTrayOwnerClass`. `Hero` draws a pill badge above its title from a `GameMode` flag. `PanelForm.RefreshState` sets the flag and relabels the game tile, whose click either elevates (as today) or restarts the cat with `--no-elevate`.

**Tech Stack:** C# 5, WinForms, .NET Framework csc (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`), P/Invoke to user32/advapi32/kernel32.

**Spec:** `D:\KuroCat\docs\2026-12-07-game-mode-badge-design.md`

Source lives in `scratchpad\build\CatCore.part` + `Ui.part`. These are concatenated into `KuroCatPanel.cs`, compiled to `KuroCatPanel.exe`, and copied to `D:\KuroCat`. There is no git repo, so the plan has no commit steps.

## Global Constraints
- C# 5 only: no `?.`, `$""`, `nameof`, expression-bodied members.
- Badge copy: "● โหมดปกติ" (mint) and "โหมดเล่นเกม" with the gamepad glyph U+E7FC (lavender). The badge is hidden while the cat is asleep.
- Tile copy: "โหมด\nเล่นเกม", or "กลับ\nโหมดปกติ" in game mode.
- Busy text when going back: "กำลังพาแมวกลับโหมดปกติ…".
- If the elevation check is denied, count it as game mode.

## Review Focus
- The cat is elevated and the panel is not: the token can't be opened, so the check must return true, not false. Covered by the Task 1 harness asserting the deny→true path through `ElevationFromOpenResult`.
- The cat's own "Run as Admin" setting is on, and the user clicks "back to normal": the cat must not re-elevate. Covered because Task 2 starts it with `--no-elevate`.
- The cat is asleep: the badge is hidden and the tile shows "โหมด เล่นเกม". Checked in the Task 2 snapshot.
- The badge overlaps the cat's ears at 125%. Checked in the Task 2 snapshot at 1.0 and 1.25.
- The cat exits between the window lookup and the process open. `IsElevated` returns false, and the next poll corrects the display.

---

### Task 1: `Cat.IsElevated()`

**Files:** Modify `CatCore.part` (class `Cat`). Test with the harness `scratchpad\build\elev\T.cs`.

**Interfaces:**
- Produces: `public static bool Cat.IsElevated()`, which is false when no cat is running, and `internal static bool Cat.ElevationFromOpenResult(bool opened, int lastError, bool tokenElevated)`, the pure decision.

- [ ] Write harness `T.cs` with these asserts:
  - `ElevationFromOpenResult(false, 5, false) == true`: access denied counts as game mode.
  - `ElevationFromOpenResult(false, 87, false) == false`: process gone.
  - `ElevationFromOpenResult(true, 0, true) == true`
  - `ElevationFromOpenResult(true, 0, false) == false`
  - `IsElevated()` with the cat running normally `== false`.
- [ ] Compile the harness against the old source and expect error CS0117 (member missing).
- [ ] Implement. `IsElevated` does: `GetWindowThreadProcessId` → `OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION=0x1000)` → `OpenProcessToken(TOKEN_QUERY=8)` → `GetTokenInformation(TokenElevation=20)`. A failure at either open passes `Marshal.GetLastWin32Error()` (error 5 means denied) to `ElevationFromOpenResult`.
- [ ] Run the harness and expect every line to print PASS.

### Task 2: Badge + mode-switch tile

**Files:** Modify `Ui.part` (`Hero`, `PanelForm`). Test with `snap\Snap.cs`, extended to take state args.

**Interfaces:**
- Consumes: `Cat.IsElevated()`
- Produces: `public bool Hero.GameMode`, plus `bool gameMode` in `PanelForm` used by the tile click.

- [ ] Extend `Snap` to take `<png> <scale> <awake 0|1> <game 0|1>`. It sets `hero.Awake`, `hero.GameMode` and the tile labels through `PanelForm.ForceState(bool awake, bool game)`, a test hook that also disables the poll timer.
- [ ] Draw the badge in `Hero.OnPaint`, centred at logical y≈204, height 24, with a fully round pill. Only draw it when `Awake`. Move the title and subtitle down to make room, and keep the button at y=290.
- [ ] In `RefreshState`: set `gameMode = running && Cat.IsElevated()`, set `hero.GameMode`, and set the tile text, glyph and tooltip for each mode.
- [ ] Tile click: in game mode, call `Run("กำลังพาแมวกลับโหมดปกติ…", stop → Start with "--no-elevate" → WaitFor)`; otherwise call `AdminMode()` as today. Add a `Cat.Start(bool asAdmin, string extraArgs)` overload, or a `Cat.StartNormal()` that passes `--no-elevate`.
- [ ] Render 4 PNGs (asleep, awake-normal and awake-game at 1.25, plus awake-game at 1.0). Expect the badge readable, clear of the ears, and absent when asleep.

### Task 3: Install + live check
- [ ] Close the running panel, copy `KuroCatPanel.exe`/`.cs` to `D:\KuroCat`, and open the panel.
- [ ] Live check: with the cat running normally, the badge reads "● โหมดปกติ". Game mode needs a UAC click, so the user verifies it.

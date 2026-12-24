# Changelog

## 2.23.0

For game 0.2.6437. That update changed a function 2.22.0 calls, so part of 2.22.0 fails on it. Update the mod and the sidecar together: unpack the new archive from the mod's `Sidecar` folder.

**Works again**

- Everything that reads the air: listing rooms, your vitals, checking fire risk, moving gas, the layout and rule checks, removing structures and swapping walls.

**New**

- `move player` can stand you within reach of a thing, clear of other things and on a floor, also below a switch high on a wall.
- `write interact` presses a thing's switch or button as you would; `inspect device` lists them. It is off until you, the host, set "Agents may press switches" to true in the mod's settings file (`BepInEx\config\net.xceled.stationeers.stationgodmcp.cfg`) and start the game again. The agent presses only what you could reach, within 3 m and with nothing in between; anything else is a cheat (`force`). Pressing as another player is a cheat. To light a grenade, set off a charge, open a gas canister or open a helmet someone wears, the agent must ask for that by name (`allow: ["danger"]`).
- `server command` refuses an agent a mod's console command whose words say that it publishes to the Workshop, unsubscribes, or deletes a mod or blueprint, in every world and with cheats on too (`players_only`): BlueprintMod's `bpworkshop` and `bpdelete`, LaunchPad's `slp repomods remove`, and any named that way. It goes by the words alone; any other command StationGod does not know is a cheat, as before.
- `write needs` sets a player's food, water and waste (a cheat); `inspect player` shows the waste level.

**Fixed: things that were lost**

- Gas no longer vanishes when the game saves while pipes are being built or swapped. The build waits for the save and then goes on.
- When you put part of an ingot into the Ingot Vault, the rest keeps its true amount of metal. Before, storing that rest later counted far too much.
- A build that is still running when you leave a world ends there. Before, it went on in the next world you loaded.
- A script saved for one world is found again after that save is loaded again.
- Without Lattice: a file of planned ghosts that cannot be read is kept beside the new one, and ghosts of a cancelled load no longer show up in the next new world.

**Fixed: ghosts and the rest**

- Ctrl+H and the ghost menu's switch also hide the ghosts Lattice draws.
- If you join a world and have StationGod and Lattice, the ghost menu counts the planned ghosts and can take them off.
- Loading, pasting or recolouring a very large plan no longer freezes the game.
- A server without graphics no longer writes a warning into its log every frame while a planned ghost stands.
- StationGod's messages stand in BepInEx's `LogOutput.log`, and the log names a slow frame only when StationGod itself was slow.

## 2.22.0

(2.21.0 was tagged but never released; its changes ship here.)

- Put an item in a slot by its key or in a hand; build item fills a storage from a list, all or nothing; inspect contents shows slot keys and inspect player the worn items.
- inspect slots lists up to 32 slots before cutting; generated cuts.json lists every reply list that can be cut.
- Pipe-rig tests wait on a handled signal, not wall time (test only; fixes two flaky tests).

## 2.20.1

- Plainer wording in the ghost menu, the ghost card, the `stationgod` console command and the mod settings.

## 2.20.0

- **New: `remove item` deletes items by id** (a cheat, nothing refunded, cannot be undone): in one call or from a script (`sg.remove('item', id=[...])`, no longer stopped as an untargeted write). Items a player carries need `allow: ["carried"]`, items holding items `allow: ["contents"]`; a refused id never stops the others.
- **inspect prefab lists a prefab's slots.** `slots` (index, name, key, class, and whether it takes any item) and `general_slots` come from the prefab itself, so counting a suit's or backpack's slots no longer needs spawning one; `fields: ["slots"]` selects them.
- **A script that passes an option scripts don't take is refused before it runs.** `sg.inspect('contents', ..., whole=True)` used to fail only at that call, after earlier builds in the script had already run.
- **Build: a checkout whose line endings differ from `.gitattributes` is refused** (`tools\working-eol.ps1`, checked before the tests). A CRLF working copy of an `eol=lf` file built a different dll than a fresh checkout of the same commit.
- **Build: a deploy given a board item passes it to the game lock.** `build.ps1 -Deploy -LockItem <id>` failed with `A positional parameter cannot be found that accepts argument '-Item'`.
- **Tooling: the picture rig has an item check.** `vm-pictures.ps1 -ItemChecks` compares `inspect prefab` slot rows with a live thing's slots (index, name, class, and the `general` flag) and runs the `remove item` cases in the VM's throwaway world; evidence goes to `out\items.json`.

## 2.19.2

2.19.0 and 2.19.1 were tagged but never released: their builds stopped on the Workshop change notes (over the 8,000-character limit, then missing old versions). 2.19.2 is the same code, with six old note lines in About.xml shortened.

- **Tooling: the picture rig proves the key guard in the game** (`vm-pictures.ps1 -KeyGuard`, `keyguard_check.py`): after the pictures it sends keys in the guest and fails if a ghost key fires while the Stationpedia search has focus (a control first shows keys reach the game). The ghost menu logs `[Ghosts] menu open` / `menu closed`.
- **Fix: StationGod's ghost keys no longer fire while you type**: in the Stationpedia search, the console, a labeller or sign, the IC10 editor, or any other game text field. Escape still closes the ghost menu, even with its search focused.
- **Tests: the five timing-window flakes made deterministic**: one `TestWait` helper with 30 s safety-net bounds replaces eight private copies; the first-line drop is timed from the server side; the GameLink retry test waits for `LinkUp`; the session-end cleanup window runs on a `TimeProvider` (`RunHostSettings.Time`, used only there).
- **Tooling: the four VM rig launchers start RigVM in its own pwsh child process** (`Invoke-RigVMEntry` in `tools\rigvm-host.ps1`, tested by `tools\test-rigvm-host.ps1`, run by `build.ps1`; RigVM's host side is pwsh 7.5 only), and pass what RigVM main now needs: `-CheckScripts`, a required `-Item item:StationGodMCP/<id>`, `-ExpectedMinutes`, a dashed owner, and the `31b4f68` pin.
- **Tooling: host scripts run on PowerShell 7 only**: build.ps1, release.ps1, summary.ps1 and the four rig launchers need pwsh 7.5 (`#Requires`) and start `pwsh`; the VM guest scripts keep 5.1 syntax.
- **New: `runtime.game_frame_ms` in `server info` counters**: the game's whole frame time over the last 60 s of real time (`frames`, `mean`, `p50`, `p95`, `p99`, `max`, in ms; null with no frames), from `Time.unscaledDeltaTime`.

## 2.18.0

- **New: `inspect player` reports worn gear** (`gear`): the suit and helmet, the jetpack the game's own lookup finds
  (its stabilizer switch, and whether the player is in jetpack mode), and the suit's live speed and storm-speed multipliers (null with no storm) and slot count.
- **Fix: `show ghost` with Lattice no longer answers "named no ghost" for a ghost placed the same frame.** Every id is
  sent to Lattice; one not yet answered is reported as pending.
- **Fix: `show ghost` keeps the "not yet answered" note when some removals are refused**, and says "1 ghost removal" for one.
- **Fix: two saves under new names in a row both get the ghost board** when the world is left right after.
- **Fix: a ghost placed before the save's board is read is kept.** Without Lattice it is merged with the file's ghosts (keeping its id unless the file's ghost has it); with Lattice it is placed into Lattice when Lattice attaches (Lattice assigns the id, logged old to new; a ghost Lattice already holds at that spot is not placed twice). Before, it was dropped.
- **Tooling: the VM scripts find RigVM's `host\` folder by default** (the sibling RigVM repo, found relative to the script); `STATIONGOD_RIGVM` and `STATIONGOD_RIG_LIB` are gone. Pass `-RigVM` / `-RigLib` for a different folder.
- **New: `[Rig] MaxFps`, an opt-in frame cap** (default 0 = off; `-sgfps N` overrides it for one run). The picture rig sets 30.
- **Build: a deploy no longer keeps the version it replaces.** The backup step 2.17.1 added to `build.ps1 -Deploy` and
  `-DeployOnly` is gone (source control is the backup); deploys still take the game lock and refuse while the game runs.
- **write fabricator: make a recipe's item on a fabricator at once.** A cheat that finishes one make on any Autolathe, Tool Manufactory, Electronics Printer or other printer-family machine in a single call, optionally loading ingots first, and replies with the item made, the stock before and after and what was consumed. It uses the fabricator's own recipes, tier and multipliers; the recipe's time and energy are skipped.

  The stock must cover the recipe times the build state's material multiplier (stricter than the game's own check), and a product that is not stackable makes one item, since the output slot holds one.
## 2.17.1

- **Fix: `show ghost` says why a ghost was not taken off.** With Lattice, a refused removal was reported as "ids named
  no ghost on the board"; the reply now carries Lattice's reason (also for `clear`), says when removals were sent and
  not yet answered, and uses "named no ghost" only for ids that were not on the board.

- **Fix: a ghost placed just after a world loads is no longer lost.** The save's ghost board is read by whichever
  comes first of the first running frame and the first ghost change, so a ghost placed before the first frame no longer
  vanishes from `find ghost` and the file when the board is read.

- **Fix: ghosts follow a save under a new name even if the world is left at once.** The board is written to the new
  save's folder when the world is left right after the save; leaving a world that was never saved logs that the ghosts
  were not kept.

- **Fix: once-only warnings come back in the next world** and say so when they stop at the cap, instead of going
  silent for the rest of the session.

- **Fix: a refused `show ghost` leaves the board as it was.** A call that restyled and removed ghosts could take the
  ghosts off and then refuse on the restyle; it now checks the restyle first, so a refusal changes nothing.

- **Fix: ghosts follow a save into a new folder.** The ghost board was written to the folder the world was first
  loaded from, so a save under a new name lost its ghosts; it is now written to the folder in use when it saves.

- **Fix: no Lattice errors in the log of a game without Lattice.** StationGod worked there since 2.16.1, but its log
  still held about 68 alarming lines (TypeLoadException naming `StationGodMCP.LatticeLink`, and a HarmonyX
  `ReflectionTypeLoadException` warning) as StationeersLaunchPad and the patch setup read through the mod's types.
  The parts that use Lattice no longer name Lattice's types where those reads look, and the build checks that they
  stay that way.

- **Build: the same commit builds byte-identical files from any folder.** A root `Directory.Build.props` maps the repo
  root to a fixed path (PathMap, deterministic source paths) for the mod, the sidecar and the client, and the sidecar's
  field-selector regex no longer comes from a source generator that named its type from the folder.

- **Build: a deploy into your own mods folder keeps the version it replaces.** `build.ps1 -Deploy` and `-DeployOnly`
  move the installed folder to `<BackupRoot>\StationGodMCP\<old version>-<time>` (default `STATIONEERS_MOD_BACKUPS`,
  else LocalAppData\StationGodMCP\backups) before copying, and refuse if that move fails. `release.ps1` defaults to
  the `origin` remote and hashes its assets without `Get-FileHash`.

- Docs: the ghost tooltip is named as off by default (`[Ghosts] ShowTooltip`) everywhere, and `docs/configuration.md`
  lists every `[Ghosts]` setting and says which settings read an environment variable.

## 2.17.0

- **`show picture`: a PNG of a thing or the player from a placed camera.** `id` (default `"player"`), `yaw` (0 the
  thing's front, 90 its right side, 180 behind), `pitch`, `distance` (left out, the thing fills the picture), `fov`,
  `width` and `height` (1920x1080 by default, up to 4096 a side), and `file` and `folder` under the pictures folder.
  A temporary camera renders into a texture, so the player's own view, camera and HUD never change, and the player's
  body and worn suit show as in third person, whatever the view. `lighting: "neutral"` swaps the scene's sun for a
  fixed light for that picture only, so pictures taken at different times compare. The reply gives the path, the
  size, the pose used and `occluded_by`. One picture at a time (`busy`); a game without graphics refuses
  `not_rendered`; `file_exists` unless `overwrite`. New setting `[Pictures] Folder`: every picture stays inside it
  (`bad_path` otherwise: no `..`, drives, device names or links). A cancelled or timed-out call leaves no file. The
  sg client has `sg.show('picture', ...)`. A player's front is its body's facing (the way it last looked while
  standing), not the world's north, and the reply's `target.front` says which way that was.

- **Build: deploys take the game lock themselves.** `build.ps1 -Deploy` and `-DeployOnly` take
  the game lock (`-LockScript`, default `STATIONEERS_GAME_LOCK`), only around removing and copying the mod
  folder, and release it even when the copy fails. `-NoLock` deploys without one; `-LockHeld` is for a caller that
  already holds it.

- **sg 0.4.17: the child hub starts with no console window on Windows.** From a host with no console of its own
  (pythonw, a GUI app, a scheduled task), every `sg.connect` opened a new visible console that took the player's
  focus. Nothing changes on other platforms.

## 2.16.1

- **Fix: StationGod answers calls again in games without the Lattice mod.** Lattice is optional, but since StationGod
  started using it, a game without Lattice answered no StationGod calls at all: at load, StationGod read through its
  own code, including the parts that use Lattice, and that failed every frame before any request was answered. It now
  leaves out the parts that use Lattice when Lattice isn't installed, and a failure in that load-time step is logged
  once instead of stopping requests.

## 2.16.0

- **`inspect prefab` answers game-data questions.**
  - `include: ["data"]` gives the prefab's own game data, read generically from every field the game serializes on
    it: `maxPressureDelta` (-1 for no limit), `flashpointTemperature`, `autoignitionTemperature`, `MaxQuantity`,
    `UsedPower`, `BuildStates` with each state's tool and cost, and the rest. It adds `mass_kg`. `fields`
    (`data.maxPressureDelta`) narrows it, and `output_file` takes it whole.
  - `include: ["recipes"]` gives what makes it, from the game's own recipe list: each machine, its inputs, time and
    energy, and a furnace's temperature and pressure range ("what makes Kit (Airlock), and from what").
  - `prefab` takes a list or a pattern (`"*Door*"`): a row per prefab, by name, at most 64, to compare a family.
  - A prefab that is not a buildable structure (an item, a kit) answers its facts instead of `invalid_prefab`.
- **`swap door`.** Replaces doors with another door prefab in place, without opening the doorway, as `swap wall` does
  for walls: glass door to airlock and back. It keeps Open, Lock and the label. Before the old door goes it repoints
  what pointed at it: airlock and door control boards (their linked doors, exterior and interior), IC housing pins,
  and logic readers, writers and mirrors. A chip program that names the old id, or a batch write by another prefab's
  hash, is reported as `still_points` with what to change. Each piece's `handover` plans it, and the job's
  `handover` says what was done. It pays and refunds like `swap wall`.
- **sg 0.4.16** (`swap door` and the new help).

## 2.15.0

LU (through Loom's decision page): the ghost tooltip shown outside planning, "Disabled by default for now."

- **The ghost tooltip is off by default.** The panel under the crosshair for a ghost (plan, steps, materials, ports)
  no longer shows unless `[Ghosts] ShowTooltip` is `true`. Turned on, it still hides while the game's UI is hidden
  (Loom planning, the hide-UI key). The ghost under the crosshair is still drawn brighter either way.

## 2.14.0

Lattice 0.22.4 is in LU's game (contract 0.22, the builders contract).

- **find lattice builders**: every registered builder (id, name, owner, what it builds, area, state idle, working or
  stuck, latest supply), one builder and its plans with progress, or one plan's builders (each one's answer: asked,
  accepted, refused or absent, and progress), the plan's progress, its unclaimed ghosts and what its builders set
  aside for it.
- **Plans have builders and a colour**: plan answers carry `build_by` and `colour`; `create_plan` takes `colour`;
  `edit_plan` takes `recolour`, `assign` and `unassign` (a builder as `owner/name`).
- **The agent as a builder**: write lattice `locate`, `say`, `offer` and `answer` as StationGod's agent executor,
  which now registers as building for the agent.
- A completion names the builder that held its claim (`by`); a catalogue piece says how the game places it
  (`placing`: grid, face or face_mount, from Lattice 0.22.1); events add `builder_changed`.
- Each only when the running Lattice has it; older ones answer as before. The running patch is read from
  `ApiVersion.CurrentPatch` (0.22.4), and a Lattice without it counts as patch 0.

## 2.13.3

Lattice 0.21.1 is in LU's game (contract 0.21).

- **find lattice shows Lattice 0.20 and 0.21's new facts**: a merge step's `held` (the kit stack in hand), a paint
  step's `can` and `acts_per_can` (null for a can that never empties), a rename or set value step's `labeller`, a
  bill's `held`, and a piece's `allowed_turns` ("all", or each turn as rotation degrees; another turn fails
  `turn-not-allowed`). Each only when the running Lattice has it; older ones answer as before.

## 2.13.2

LU (through Loom): "StationGod agent" shows in Loom's plan menu every session, open and empty.

- **The agent's plan closes once empty**: StationGod finishes a "StationGod agent" plan with no ghost left (Lattice
  FinishPlan), on load, after the agent takes its ghosts off and after its ghosts are built. Ghosts a player or
  another mod takes off leave it open until the next load, so their undo can put them back. The next agent ghost
  opens a new plan.

## 2.13.1

LU (through Loom): the ghost tooltip covers the screen while planning in Loom, and over Loom's build menu.

- **The ghost tooltip hides while the game's UI is hidden** (`InventoryManager.ShowUi` false): while Loom plans (it
  turns the game's UI off) and when the player hides the UI with the game's key.

## 2.13.0

LU: the ghost tooltip renders small and hard to read; make it pretty, informative and readable. And a live move
item bug (Mimas, 2026-10-25).

- **The ghost tooltip is a panel**: a dark card edged in the ghost's tint, with the title (the label, else the
  piece), a badge for where the ghost stands (planned, ready, started, waiting, warning, blocked, stale) and why,
  what it asks for (build, remove, swap, finish) and its id, then its plan, who placed it, the next build steps, the
  materials and tools still needed, its ports by type, and Lattice's warnings. The facts come from Lattice (board
  record, findings, steps from the world as it is, ports) twice a second for the ghost shown; on StationGod's own
  board the panel shows the board record. Sized for the screen's height, kept on screen (above the crosshair when
  there is no room below), with a one-pixel text shadow; [Ghosts] `TooltipScale` (0.5 to 3) makes it larger or
  smaller.
- **move item to: "player" finds the player's free slots**: slot auto now tries the slots of what the player wears
  (a mining belt's Tool slots, a backpack) and then a free hand, before refusing. Three Mining Charges were refused
  `no_free_slot` with a hand and two belt Tool slots free: auto looked only at the body's own slots, by the game's
  quick-move rule, which skips the hands. A slot filled this way is reported as the belt's or backpack's slot.
- **no_free_slot says why**: each slot whose class fits names what stopped it (holds something, a full stack, locked,
  hidden, the game's own refusal), for every target, not only a player.

## 2.12.0

LU: support everything Lattice offers, not only build ghosts (Lattice 0.11); and the Workspace's ghost entries of
2026-10-25 (version skew, restyle in place, x-ray strength and markers):

- **find lattice, write lattice, show lattice: Lattice's whole contract as JSON** (help topic lattice). find lattice
  asks any of Lattice's answers: every ghost of every intent (build, remove, swap, finish) with its look, plans with
  their facts and state, the last load, templates as Lattice's text, validation, steps, bills, swaps a structure can
  take, analysis, a command's preview, executors' claims and status, ghost and plan stories, plan export, the
  catalogue (pieces, kits, families), ports and facing of any placement, groups, modules, the world (structures,
  rooms, networks, the ghosts on a structure), a ghost's resolved style, style matches, picks, the clip, and the last
  300 events. write lattice takes every Lattice command (place, remove, change, move, create/edit/finish/reopen/catch
  up plans, move to plan, revert, batch, mark removal, plan swap, plan finish, plan split, plan run and plan route
  with ports, branches and toggles, transform with copies, place template, place template in, repair, take down)
  plus the agent's executor work (claim, renew, release, report status) and the plan size limit; it reports
  Lattice's preview until confirm. show lattice draws on this seat only: the agent's own style layers and Lattice's
  library layers, ghost and structure sets, drafts (raw or a command's preview), the clip, highlights.
- **Restyle in place**: show ghost `restyle` (ghost ids) changes look, x-ray, markers, style, tint and label as one
  Lattice batch of edits; the settings not named are kept. find ghost reports each ghost's look (look, xray,
  strength, range, markers, problem, style), and `explain` gives the style Lattice resolved and which layer set each
  property.
- **X-ray and markers are the caller's.** show ghost `xray_strength` (0 to 1, default 1) and `xray_range` (metres,
  default 120; was 0.5 and 60), `xray_opacity` (Lattice 0.11: the hidden part's own opacity, so a no-fill look
  still shows through), `markers` (ports, open ends, flow arrows, waits
  links: each on or off), and `style` (any Lattice style property on top). quiet now only hides the markers: x-ray
  works with every look. An option that would be dropped is refused (x-ray strength with x-ray off, look options with
  nothing placed or restyled).
- **A ghost's look is one attachment** (stationgod/style), drawn by a style layer per distinct look that every
  StationGod seat adds when it first sees one; looks placed by 2.11 keep drawing.
- **Help and refusals follow the game's mod.** The MCP server reads the connected mod's catalogue: help names what
  the game's mod lacks, an option the mod lacks is refused `needs_newer_mod` (naming both versions) before it is sent,
  and one only the mod has is `needs_newer_server` (LIVE: help listed show ghost look and xray, the game ran 2.10.3
  and refused them as "not an option").
- write lattice and every other confirm-route write report until confirm on the direct face too.

## 2.11.0

LU: StationGod must support Lattice ghosts properly (Workspace umbrella entry, 2026-10-25), with Lattice 0.8:

- **Runs end at ports no built device holds yet.** plan route's start and end take `{ghost, port}` (a board ghost's
  device port; ports from Lattice's `Catalogue.PortsAt` with Lattice 0.8, else read from the ghost's prefab) and
  `{at, toward}` (toward: the way the port points, as ghost replies give it), and the last piece turns into the port
  (an elbow, not a straight with its far end open).
- **show ghost takes `run`**: a cable, pipe or chute run (build's options: waypoints, branches, pieces, extra ends)
  planned as build plans it, elbows and tees included; each new piece goes on the board.
- **Looks.** show ghost `look` (plan, the default: see-through, ports and open ends shown; solid; wire; pulse; quiet)
  and `xray` (default true) are kept on Lattice ghosts as attachments, so every StationGod viewer draws them; a
  placement whose plan has problems, or a run piece left with an open end, pulses red. Agent ghosts glow violet.
- **show highlight `{ghost: id}`**: a beacon where the ghost stands; with Lattice the ghost itself lit (Styles.Highlight).
- **find ghost `bill`** (Lattice): what the listed ghosts take to build: items needed, given back, tools.
- **A build that completes a board ghost** warns `completes_ghost`; undo of that build puts the ghost back once the
  removal takes the structure down (a Condenser Intake ghost was lost to a build and its undo).
- **show preview** draws run pieces left with an open end red and names them.
- **Scripts get whole reports.** Script and program calls tell the mod they take whole replies (max_bytes), so a
  large report keeps its lists: a script's build pipe report had no `cells` (the summary form a client gets).

## 2.10.4

From the Workspace agent's 2026-10-25 note (LU's Venus world: two Active Vents built on the roof by "check" builds in a
confirmed script, both undone):

- **show ghost, show preview and find ghost give ports.** Each placement in show ghost's plan and show preview's brief
  plan, and each ghost find ghost lists, carries its orientation, a device's `ports` (index, at, toward, type, role) and
  `layout.port_checks` (what stands in each joining cell now, whether it joins), at build structure's key paths, so
  planning runs to a ghost needs no build call. Other ghosts are not seen in those cells.
- **build structure `check_only`.** Only the report, never a build: confirm is ignored, and in a confirmed run_script
  the gate reports it (its rows are REPORTED rows) instead of acting.
- **StationGod's ghosts show through walls under Lattice's drawing** (LU: board ghosts x-ray by default), the agent's
  and ghost mode's alike, as StationGod's own board drawing already did: the `stationgod/look` layer sets SeeThrough
  (half strength, 60 m).

## 2.10.3

For Lattice's renderer (package 63):

- **StationGod's look in Lattice's drawing.** A style layer `stationgod/look` in the Meaning band (a viewer's theme still
  wins): the agent's ghosts glow in StationGod's agent colour (violet, palette token `stationgod/agent`). Fill (the
  ghost's tint), patterns (Lattice's library means fails, removes and warns by them) and edges (findings, the owner's
  colour) stay Lattice's. Added once per world; a refusal is logged once and ghosts keep Lattice's look.
- Tests run the layer through Lattice's own style cascade (Lattice.Testing, test project only).

## 2.10.2

From the Workspace agent's 2026-10-24 list (LU's Venus world):

- **run_script footers stay short.** A report run listed up to 60 rows per write and every warning: 84 report-only
  build probes made a 12 KB reply. Now 10 rows per write, then `... N more (seen too; every row: inspect job whole)`:
  every row still counts as seen, so the same code runs with confirm as before. Warnings that differ only in their
  numbers (ids, cells, pressures) are told once with `(xN alike)`, at most 10 kinds. `inspect job whole` lists all.
- **remove structure** lists a removal's own refund only with `verbose`: 81 walls repeated one refund 81 times. The
  report's `refund` still sums every piece's.
- **would_breach** no longer reads a solid frame cell as outdoors. An Iron Frame lets air through its build state, but
  its cell is blocked (BlockGrid), so the game gives it no atmosphere and the check sampled the planet (274 kPa on
  Venus). A blocked cell now seals its faces, as it does in the game.
- **inspect connections** answers any structure: a wall or a frame gives its position and rotation with no ends,
  instead of refusing.
- **list_limits** naming a what's own paged list (survey area's `cells`) sets the page when `limit` is not given, up to
  the limit's maximum: `list_limits {cells: 60}` gave 8 cells.
- **inspect player** `suit_worn`: true for a suit in any suit slot (`Human.Suit` first). The game's `SuitSlot` is only
  the last suit-class slot, so a suit worn could read as not worn.
- **find damaged** `near` takes a point, `looking_at` or a thing's id with radius, not only `player`.

## 2.10.1

- **Lattice's turns from the contract.** A ghost's turn is read and written through Lattice's own `Turn.Axes` and
  `Turn.Of` (where a turn sends +X, +Y and +Z), not a copy of Lattice's numbering; attaching reads the whole board
  with `Selector.Everything`. Needs Lattice contract 0.2 or later: with an older Lattice, StationGod logs a warning
  once and leaves the ghosts off until Lattice is updated.

## 2.10.0

- **Ghosts on Lattice.** With Lattice (the ghost core library) installed, the world's ghosts are Lattice's: StationGod
  places and takes off ghosts only through Lattice commands, and Lattice saves them, syncs them to its clients, takes a
  ghost off when it is built, and shows them to Loom and every other mod. The agent's ghosts (show ghost) go into a
  Lattice plan of their own, `StationGod agent`; a player's (ghost mode, the ghost menu) into Lattice's default plan as
  that player. find ghost lists Lattice's build ghosts, whoever placed them (ids are Lattice's), and StationGod clients
  without Lattice are still sent them. A save's old `stationgod-ghosts.json` is moved into Lattice once and renamed
  `.moved-to-lattice`. Without Lattice nothing changes: StationGod keeps its own board.
- **find ghost `check`**: Lattice's validation of each listed ghost, in build order with the ghosts before it assumed
  built: `passes`, `waits` (with `waits_for`), `fails` or `warns` with `why`. While Lattice is still working it out,
  `check_note` says to ask again.
- **`board`** on find ghost and show ghost: `lattice` or `stationgod`, who keeps the ghosts.
- Once Lattice draws ghosts itself (its `render` module), StationGod stops drawing the board's and keeps them only for
  hover labels and picking. show preview's boxes, ghosts and runs are still StationGod's own.
- Building needs Lattice's contract: `LATTICE_API_DIR`, else the Lattice repo's build beside this one. `Lattice.Api.dll`
  is never shipped with StationGod.

## 2.9.4

- **The save's own files are found again.** A world loaded from `saves\Venus_2` read no `lint-rules.json` there
  (`rule_source.save_file` null): StationGod took the folder from the game's station name, which the game's world reset
  clears partway through a load (and which comes from the save's metadata, not its folder). The folder is now taken
  from the save file the game loads (menu, console `load` and `loadlatest`, workshop saves; `autosave`, `quicksave`,
  `manualsave` and backup subfolders count as their station's folder) and, for a new world, from the folder its first
  save creates; the station name is the fallback. The same folder now serves the ghost board
  (`stationgod-ghosts.json`) and flight log CSVs.
- **`rule_source.save_path`** says where the save's `lint-rules.json` is looked for, found or not, and
  **`save_folder_how`** how that folder was found (`loaded save`, `new save`, `station name`, `none`).

## 2.9.3

- **survey network's open ends say what each one is.** With `open_ends: true` a device with a free port (a logic
  switch's data port, a battery's) and a cable piece with an open end stood in one list, told apart only by `member`
  (`device`, or the network's kind for a piece), and `open_ends` gave bare indexes. Each member with open ends now
  carries `open_end_details`: per open end its `index` (as inspect connections lists ends), connection `type` (Power,
  Data, PowerAndData, Pipe ...) and `role`, `at` (the cell a joining piece takes) and `toward` (the way the end
  points), so a junction's open end is named among its others and a device's free port is a port, not a cable tail.
  The same in the box form and in summarize's open_ends list.

## 2.9.2

From the MCP pane's furnace-block planning (heavy replies):
- **find thing `exclude_prefab`**: leave prefabs out, as `prefab` names them (`["*Frame*", "*Wall*"]`). A box of
  structures came to 177 KB, mostly frames and walls. (The two find replies written to files that session carried no
  `fields` at all, and the hub sends `fields` to the game with `output_file` as without it, now pinned by a test.)
- **A failed call in a script no longer echoes its whole arguments**: each value shows at most 120 characters and its
  size (`placements=[{...}]... (168 items, 20934 chars)`), the whole call at most 400.
- **survey area's legend only on request**: `include: ["legend"]`; the legends are in `help survey area`.
- **show preview and show ghost take 512 placements** (build structure keeps 64). A label is now only the ghost's
  tooltip and never goes to the planner, so labels on frames and walls no longer raise a Labeller problem per piece.
- **show preview**: `seconds` up to 3600; a box's `color` takes any tint name (orange, purple ...) or `[r, g, b]` /
  `[r, g, b, a]`, opaque unless an alpha is given.
- **sg 0.4.15**: the shorter failed-call text; find thing's `exclude_prefab`.

## 2.9.1

- **A run_script call the client cancels after it started no longer stands.** A call the user rejects or interrupts
  in the MCP client after it was sent arrives as a cancel; the hub already stopped the run, but what it had written
  stayed (live: a printer job and a storm override ran though the calls showed as rejected). Now the hub also undoes
  the run's logic writes once it has stopped (a value someone changed since is left), and every reply carries a
  notice until the run is inspected by id: `script-N ... STARTED IN THE GAME although its run_script call was
  cancelled in the client ...; then the hub undid it: 2 of 2 logic writes reverted; not undone: ...`. What undo cannot
  take back (items a printer made, gas moved) is named there. The stop reason reads "the client cancelled the
  run_script call (rejected or interrupted)".

## 2.9.0

- **Ghosts for players.** The world now keeps a ghost board: structures planned but not built, which every player
  sees until they are built or taken off. It is saved beside the save (`stationgod-ghosts.json`) and kept in step on
  every StationGod client. A structure built where a ghost of its prefab and turn stands takes that ghost off.
  - **Ghost mode** (`[Ghosts] GhostModeKey`, default Ctrl+G): with a kit in hand the game's own cursor moves, turns and
    snaps as always, and a click places a ghost instead of building (nothing paid, and allowed where the game would
    not build yet). The cursor takes the ghost tint while it is on.
  - **The ghost menu** (`MenuKey`, default Ctrl+Shift+G): search every structure, pick one to place ghosts of it
    without its kit (right click or Escape ends it), choose the tint, and switch ghost mode or the ghosts' visibility.
  - **Taking off and hiding:** in either mode the ghost under the crosshair is drawn brighter and `RemoveGhostKey`
    (Delete) takes it off; `ShowGhostsKey` (Ctrl+H) hides or shows every ghost. All keys are BepInEx shortcuts in
    `[Ghosts]`; `Enabled = false` turns the player tools off; `Tint` sets the starting colour.
- **Labels on hover.** A ghost's label shows as a tooltip under the crosshair, with its structure and who placed it,
  for previews (`show preview`'s `label`, per placement or at the top level) and board ghosts alike.
- **`find ghost`** lists the board (ids, prefab, owner, source, near and radius; nearest first) with each ghost's
  `build_arguments` and the page's as one build. `from_plan` takes a find ghost ref: `build {from_plan: "r5"}` builds
  the listed ghosts, `"r5.ghosts.2"` one.
- **`show ghost`** puts placements on the board for every player (planned as build structure plans them, free),
  with `tint` and `label`; `remove` takes ghosts off by id, `clear: "agent"` or `"all"` empties it. Takes a plan spot
  ref in `from_plan`.
- **show preview, from live use:** the reply's `plan` is brief by default (ready, problems, warnings, where each
  placement went), `verbose: true` for build structure's whole report; previews plan free, so missing materials no
  longer make `ready` false; a run's ghosts always get the see-through pass (pieces sit inside floors and frames);
  `ghosts_total` beside `ghosts`; tints take the game's paint names too (purple, pink, khaki, brown, black, gray).
- View protocol 4: a 2.8 game and a 2.9 game no longer share views or drawings.
- **sg 0.4.14**: `sg.find('ghost', ...)`, `sg.show('ghost', ...)`; show preview's `label` and `verbose`.

## 2.8.0

- **Ghosts in show preview.** `style: "ghost"` draws each planned placement as the structure itself: its prefab's
  own meshes at the build state it would be built to, see-through, where and as it would stand, in the shader the
  game's construction cursor uses. `style: "both"` adds the wire boxes; `boxes` stays the default. The colour is
  `tint`, the agent's choice with no meaning of its own: a palette name, `[r, g, b]` or `[r, g, b, a]` (alpha 0.4
  when left out), for the call or per placement. With `xray: true` a second, fainter pass in the T-Ray material shows
  a ghost through walls, frames and terrain.
- **Runs in show preview.** `run` takes `build cable`, `pipe` or `chute`'s options with `what` and plans the run as
  the build would, without the lint, never acting; each new or changed piece is drawn as a ghost (finished, in the
  turn the run lays it) or as its cell's box. The reply's `run` is brief: `what`, `ready`, `pieces`, `problems`,
  `warnings`. A call with `run` is scheduled as a plan.
- **`from_plan` in show preview.** A `plan route` or `plan spot` ref, or from a script the plan reply or one spot:
  a route becomes `run`, a spot the one placement; options given beside it replace the plan's.
- **Remote players see ghosts.** Ghosts travel to a player's StationGod as prefab hash, build state, position, turn,
  tint, seconds, xray and source (agent or player, so ghosts a player places can later use the same path). The view
  protocol is now 3: a 2.7 game and a 2.8 game no longer share views or drawings.
- Reply: `ghosts` (drawn) beside `shown` (boxes). New error `no_ghost_material`.
- **sg 0.4.13**: `sg.show('preview', ...)` takes `run`, `from_plan`, `style` and `tint`.

## 2.7.1

- **Console commands are not cheats en masse.** In 2.7.0 every `server command` was a cheat, so with cheats off even
  `help` was refused. Now only a command that changes the world outside normal play is: `thing spawn`, `spawnvel` and
  `delete`, `teleport`, `deletenear`, `voxelfillnear` and every other command the game scopes [creative],
  `deletelooseitems`, `deleteoutofbounds`, `cleanupplayers`, `setbatteries`, `power chargeall`, `plant grow`,
  `structure completeall`, `addgas`, `difficulty <name>`, `storm start` and `stop`, `player set...`, the rocket
  helpers (`refuel`, `recharge`, `clone`, `instantmove`, `abandon`, `refresh`, `relink ... apply`), trader
  `land`/`call`/`depart`/`regenerate`, space map and orbit changes, and Terraforming Reloaded's `terraform set <key>
  <value>`, `size`, `reset`, `gas add`/`remove` and `curves reload`. Read-only and diagnostic commands (`help`,
  `organs`, `thing find`/`info`, `rocket print`, `listnetworkdevices`, `terraform status`, ...) run with cheats off.
  A command or subcommand StationGod does not know is a cheat. The refusal, the reply's `cheat` note and the
  `server info` log name the command and why (`server command 'thing spawn' (makes things out of nothing)`). Every
  console command still reports until `confirm: true`.
- **sg 0.4.12** (help text only).

## 2.7.0

- **The cheat switch.** Outside a creative world every cheat is now refused as `cheats_off` (report and act alike)
  until someone at the host's console turns cheats on: `stationgod cheats on <minutes>` (1 to 1440, real time; it
  turns itself off after), `stationgod cheats off`, and `stationgod cheats` for the state; the command is listed in
  the console's `help`. It works at the F3 console and a dedicated server's console. StationGod cannot run it:
  through `server command` or a script it is refused as `console_only`. The world's difficulty is not changed, and
  the switch is never saved: it is off at every start and every world load. This replaces the creative-only refusals
  (`not_creative`) of `build item`, `move gas` source `"create"` and free placement, and now covers every cheat: build
  item, blueprint and terrain, free builds and `build finish`, `remove terrain`, `move item` `force`, `move gas`,
  `move player`, `write memory`, `battery`, `genes` and `health`, and `server command`. Creative worlds allow every
  cheat as before.
- **No player is told.** While the switch lets a cheat through, its reply carries `cheat` (`cheats_on`,
  `minutes_left`, a note), and `server info` shows `cheats`: on or off, the minutes left, whether the world is
  creative, and the last 20 cheats run under it in this world.
- **sg 0.4.11** (help text only).

## 2.6.0

- **Runs a hub restart ends keep their output.** A run lives in the hub that started it, so when the MCP client
  restarts the hub (a reconnect) the run ends. Its printed output now goes to the hub's journal as it prints (before
  each sg call and every 8 KB), and its end line keeps its returned value, error and stop. The next hub's first reply
  names each such run as "ended by hub restart" with `inspect {what: "job", id: "script-<pid>.N"}`, which shows its
  output and returned value; `inspect job script-N` with the old number names the new id.
- **`inspect job` of a run takes `whole: true`** (its returned value and printed output without the 4 KB cut) and
  **`output_file`** (`{id, state, returned, printed, error, text}` whole in the file).
- **Plan refs keep the whole `build_arguments`** when `fields` name only part of it (`build_arguments.branches`), so
  `from_plan` builds the route.
- **`build item` into a named slot** judges a prefab that reports no slot class (ScriptedScreens' Circuitboard (Lua
  Chip)) on the made item, as `move item` judges it: the Lua board goes into a Console's slot.
- **`plan route` keeps devices' free port cells free by default**, every kind: the cell where a piece joining a free
  port of the route's kind stands is not taken. `allow: ["device_ports"]` lets the route take them.
- **`read logic` `atmosphere: true`** reads the thing's own atmosphere (as `{}`); `false` reads none.
- **`remove pipe` `allow: ["contents"]`** lets a removal split a network holding gas (a warning; the game divides it
  among the parts by volume). Emptying a network stays refused.
- **`find thing` and `survey area` take `offset` in scripts**; `survey area` pages up to 1000 cells.
- **`find device` takes `near` with `radius`, and `box`**, as `find thing`.
- **`controls_facing`** (the world side a structure's controls face) on `find thing` rows and `inspect connections`.
- **New check layout rules** `room_without_door` (a room holding devices that no door, airlock, hatch or force-field
  door leads into; room field `door_count`) and `controls_unreachable` (lint function `controls_reach`: a first walk
  from a room's doors over 2 m cells, each with a 1 m wide free column, to the cell in front of a device's controls).
- **`survey area` `include: ["wall_planes"]`**: small strings mark the cells on a cell's -x, -y and -z face planes
  with that face's wall, window or door.
- **`job_ended` events carry a swap or upgrade job's `swapped` and `removed`**, so undo and `sg.until_job` read them
  from the event.
- **sg 0.4.10.**

## 2.5.1

- **`sg.ok(reply)` and `sg.failed(reply)`.** `ok` returns a reply's result rows when every one is ok and raises one
  `sg.Error("rows_failed")` naming each failed row's index, `reference_id`, code and message (and its fix, when the
  row has one), the failed rows as `data`; `failed` lists them. A one-id reply with no `results` is one good row, so
  both work on a script's one-id shape and on a program's rows; rows behind a cursor are paged in.
- **`sg.values(ids, *logic)` and `sg.value(id, logic)`.** Logic values of many devices in as few `read logic` calls
  as its limits allow (256 pairs, or 128 items and 1,024 values per call), as `{id: {Logic: value}}` keyed by the
  replies' id text (an int id finds the same entry); every failed read is raised together as one
  `sg.Error("read_failed")`.
- **`sg.trace()`**: the last 20 calls sg made (`verb`, `what`, `args` cut to 120 characters, `ms`, `ok`, `code`),
  calls whose connection failed included. Every `sg.Error` carries the last 5 after its message, in a program and in
  a `run_script` run, where a failed run's text lists them after the values.
- **`sg.until_job(reply_or_ids, timeout)`** waits for the jobs a write started (its reply on either face, a job id or
  a list) and returns `{job_ids, created_ids, removed, changed, placed}` merged across them; a swap or upgrade job's
  `swapped` counts as `changed` and its new ids as `created_ids`. It raises `job_failed` for a job that ended with an
  error and `timeout` (`maybe_ran`) at the timeout; a report returns as it is.
- **`sg.geom`**, pure Python: `cells(box, size=2)` lists the cell centres a box holds (2 m cells on odd metres, or
  0.5 m cells on half metres), `merge_rects(cells, size=2)` boxes covering exactly the given cells, and
  `tiles(box, max_cells, size=2)` cuts a box into boxes of at most `max_cells` cells.
- **sg 0.4.9.**

## 2.5.0

- **New `build item`** (a cheat, creative worlds only; `not_creative` elsewhere): makes items out of nothing by
  `prefab` and `quantity` (in full stacks, at most 64 stacks), into a holder's slots (`to`: a container, device,
  suit or `"player"`, with an optional `slot`; what the slots cannot take is refused `no_room` and nothing is made)
  or loose at a point (`at`). It works with no player in the world and inside `run_script`; `placed` names the new
  items, so a run's later writes act on them. It reports until `confirm: true`.
- **`move gas` source `"create"`** (a cheat, creative worlds only): `amount_mol` of each named gas at
  `temperature_k` arrives in `to`, as the console's `addgas` makes it, applied at the next atmospherics tick with
  every check on `to`. A confirmed run accepts it (`"create"` is a literal of the code).
- **A confirmed run's own reads make ids seen.** Ids any reply to a non-write call of the run answers (find,
  inspect, survey, read, plan, check) are seen for that run's later writes, as targets and inside a selector
  (`network`), so a saved script that finds and then removes or swaps acts in one run. An id the run neither read,
  wrote nor was shown still stops it with `unseen_target`.
- **A write the game refuses on its own checks fails loudly in a run.** A confirmed build whose check fails (a
  blocked cell) used to come back as a quiet `REPORTED` row; it now raises `sg.Error` with the first problem's code
  and message, the report as `data`, and is listed refused.
- **One reply shape on both faces.** A script call with one id answers the what's one-id shape, as a direct call
  does (`inspect atmosphere`, `inspect connections`, `read logic`); an id list answers `{results: [...]}` on both.
  Scripts that read `['results'][0]` after a one-id call read the reply itself now. A `--hub` program (the
  dashboard) keeps rows for one id, as before.
- **`survey area` with `sections` that leave `cells` out reads every cell**, so its `pieces` and `devices` come
  from the whole area, not from a first page of 8 cells nobody sees.
- **Removals with no player give nothing back.** `refund_to` left out, with no player and no `materials` holder,
  is `none` (warning `refund_nothing`), so a headless removal drops no kits or coils on the ground; a `refund_to`
  the call names, or a `materials` holder, still receives it.
- **`remove structure` takes `box`** (every structure whose position lies in it, at most 32 m a side and 256 found,
  `prefab` to filter it), alone or with `id`, in one job. Its plan reads each neighbour of the pieces once.
- **Ending a run on an existing piece needs no hand swap**, and the help says so: a run cell on a piece of the
  kind, a run end meeting one, or a `piece`'s end pointing into one makes that piece the junction it needs in the
  same job; `join_to` with `join_trunk: true` ends on a network.
- **`write script` takes `code_file`**, and a saved script edited on disk gets its header rebuilt (its parameters
  read from the source again, saved as the next version) at its next find, inspect or run.
- **`survey network` `summarize`'s help names the pipe facts** its `summary` carries: `volume_l`, `pressure_kpa`,
  `temperature_k`, `total_mol` and `gases`.
- **`build structure` takes `logic`**, `{On: 1, Setting: 50}` at the top level or per placement: set once the piece
  stands built, as `write logic` sets them; a value the device refuses is a verification difference.
  `logic_not_built` refuses logic on a build state short of finished.
- **`inspect connections` gives each end's `at`** (the centre of the cell a piece joining it stands in, as build
  reports a port's `at`) **and `piece_end`** (the end that piece needs, pointing back into the thing).
- **`build structure` with `above_floor` counts the job's earlier placements**: a frame or floor plate placed
  earlier in the same column is the floor a later placement is aimed at, as the job will find it.
- **`find room` takes `near` and `radius`**: the rooms whose bounds hold a point or come within radius of it,
  nearest first.
- **sg 0.4.8.** The verb layer is regenerated (`build item`, `temperature_k`, `box`, `logic`, `near`, `code_file`).

## 2.4.3

- **A cut cell list names the option that lifts it.** `plan route`'s `build_report.cells` (and the `cells` of
  `build`/`remove` cable, pipe and chute reports) said "pass limit (max 1024)", an option none of them takes, and
  `list_limits` cannot lift a list the game itself cuts at `rows`. The note now says "pass rows (max 1024)"; `rows`
  works on every one of them, in `run_script` too.
- **`build cable`, `build pipe` and `build chute` take `free: true`** (a cheat, creative worlds only, refused with
  `not_creative` elsewhere; it reports until `confirm: true` as other cheats do). The run takes no coils or kits from
  anyone, so it builds on a world with no player; what it replaces or removes gives nothing back unless `refund_to`
  names where. Its undo gives nothing back either.
- **`plan route`'s `rotation_deg` rebuilds the planned piece.** It was the game's `eulerAngles`, which for a piece
  lying on its side (a vertical corner) can come back as another rotation, so `build structure` with that `rotation`
  placed a corner with other ends (planned `+x, -y`, built `+x, -z`). `rotation_deg` is now the quarter turns
  `build structure`'s `rotation` turns back into exactly the planned rotation; `swap` pieces' `rotation_deg` too.
- **Run notices belong to their world.** A run that stopped with something left gave its notice on every reply,
  also after the world changed, where its ids name other things and its undo is refused. Ended runs' notices (and
  adopted journals' runs) now ride only the replies of the world they ran in; a journal run with no world gives none.
- **A confirmed `move gas` waits for its tick.** The reply was meant to wait for the atmospherics tick (as it says),
  but the wait looked for a `job_id` and a gas move names a `transfer_id`, so it answered `queued` at once and an
  `addgas` sent next landed in the same tick and was deleted with it. The reply now waits (polling the transfer, up to
  `max_wait`), and a move still queued says in its `note` that it applies at the next tick, after anything else
  queued. It is not applied before the reply: the atmospherics thread owns the gas and the game holds no lock on it.
- **`inspect job` takes `max_wait` in `run_script`**: how long that call waits for the job it names. Other script
  calls' refusal of `max_wait` now says the call waits up to 30 s and names that call.
- **`build {from_plan}` given a build's ref** says to use `repeat` with that ref, which sends the build again.
- **A script name saved in both scopes can be cleared.** A world script `tidy` in world A and a shared `tidy` saved
  from world B left world A unable to run, inspect, remove or save `tidy`: every verb refused "saved in both", and
  `remove script` opened it the same way. `remove script` takes `scope` (`shared` or `world`) to remove one copy, and
  a shared save is now refused while any world's folder holds that name.
- **A crashed rocket's flight log is read, stopped and cleared.** `read flight_log` and `write flight_log` stop or
  clear looked for the live rocket first, so a rocket destroyed on landing answered `rocket_not_found` while its log
  (stopped, samples kept) was listed. They now find the log first, by the rocket's id or name; with `id` left out and
  one log, that log.
- **Undo of a removal brings back labels and paint.** Pieces of a removed pipe, cable or chute came back unnamed, and
  no removed thing came back in its colour. The job's record now keeps the paint, and undo builds each structure and
  piece with its label and colour. `build cable`, `pipe` and `chute`'s `piece` and `pieces` take `label` and `color`
  for this (a colour index or name). A structure only keeps a colour `build structure` can build it in.
- **`show preview` of a blocked placement keeps its layout.** It answered the layout out with "pass verbose: true",
  an option `show preview` does not take; the layout (what blocks the spot) is now always in a preview's reply.
- **`build terrain` names the pieces it covers.** Its help said pipes and cables are never buried, but a voxel is kept
  only inside structures (all eight cubes around it built), so a pipe, cable or chute lying in open ground (outside
  frames) is covered. The help now says so, and the report and the result list them in `covers`.
- **sg 0.4.7.** A list the game cut under a dict (`build_report.cells`, `preflight.cells`) now raises
  `sg.Error("truncated")` on use like any other cut list, instead of handing a script its first rows. A main list
  whose rest no page reaches (a capped list without a walk, such as `check layout`'s `findings`, or the hub's
  `rest_unreachable`) raises `truncated` from `all()` and at the end of `walk()` with the way to get the rest. sg's
  verb layer is regenerated (`into_frames`, `free`, `inspect job`'s `max_wait`, `remove script`'s `scope`), and
  `build.ps1` now runs sg's tests, so a stale verb layer stops the build.

## 2.4.2

- **`build structure` spread keeps its last placement.** A spread whose step lands exactly on `to` lost that last
  placement at many world coordinates: 118.2 to 128.2 is 9.999999999999986 m in floating point, so a step of 2 made
  5 placements, not 6. A step now counts as landing on `to` when it falls within a micrometre of it.
- **Read calls are classed as reads.** `server info`, `server console`, `trade contacts` and `trade inventory` were
  taken for writes because their verb has writes: with the game at the main menu `server info` was refused with "No
  world is loaded", a dropped connection did not send them again, and a program's pass-through refused them. They
  now behave as every other read.
- **Commented-out Lua calls are no controllers.** A Lua chip's `-- ic.write(0, "On", 1)` (or a call inside a
  `--[[ ]]` block) was read as a live write, so `inspect controllers`, driven_by and the lint function `chip_writes`
  named that chip as controlling the device. Comments are now skipped, as they already were in IC10.

## 2.4.1

- **`build terrain` restores the ground against frames on every side.** A voxel is a density node, the corner eight
  1 m cubes share; a fill kept it when the one cube on its + side held a structure, so the nodes on a frame's -x, -y
  and -z faces were never set and ground there stayed dug (or added). Now a node is kept only when all eight cubes
  hold a structure: ground meets every face of a frame alike, and nothing fills inside a frame.
- **`into_frames`: reach into the structures.** 0 (default) sets ground up to each frame's face; 1 or more also sets
  that many metres inside the frames, where the 1 m beside them is not enough for a smooth meeting.
- **Mode `original` puts back the generated material.** A dig to empty clears a voxel's material and a refill left it
  cleared, so restored ground looked like placed dirt. Original now sets each voxel's generated material, as the
  console's `voxelfillnear` does, and counts voxels whose shape was right but material wrong as `material_restored`.
  Clients see the material from the world they load when they join; the shape reaches them at once.

## 2.4.0

Fill and level terrain, find underground voids, and strict inside_frames routes.

- **New `build terrain` (a cheat): the reverse of the dig.** Fills a box's ground at once, with the same report, show
  box and confirm flow as `remove terrain` (at most 32,768 voxels). `mode`: `solid` (default) fills every voxel;
  `original` puts the box back to the generated ground, as the console's `voxelfillnear` does (dug ground filled,
  added ground taken away); `level` with `level: y` makes a flat plane, ground under it filled and above it dug, so
  the ground around buried frames can be smoothed to their edges; `voids` fills only the box's enclosed pockets. A
  voxel whose cell holds a structure (frame, wall, pipe, cable, chute, device) is never touched, so ground stops at
  the frames' faces; bedrock is never changed; a fill that would bury a player is refused (`player_in_fill`). Each
  voxel is set as the game's dirt placement sets one (VoxelAdd), from the bottom up over frames, one slice per state
  packet with clients. Where it digs, ore is dropped or discarded as `ores` says.
- **New `find void`: underground pockets.** Joined empty voxels in a box (up to a 64 m cube) that reach neither the
  box's edge nor a structure: dug or natural cavities apart from the base. Each gives its size, bounds, a voxel
  inside, any player inside, and `fill_box` for `build terrain` with mode `voids`. Space reaching the box's edge and
  space joined to the base are counted apart.
- **`style: inside_frames` keeps the whole run inside the frames' body.** A piece on a frame's surface plane (the
  face of a floor or wall in a room) was taken as inside, so runs lay along the room's floor and walls. Now every cell
  must be inside the frames (each 2 m cell it touches holds a frame), except the last 2 m to each end, where the run
  reaches a port on a room's face.
- **show preview says when its lines can be hidden.** Boxes and cells always honoured `xray`; a drawing without it
  now notes that walls, frames and terrain in front hide the lines, and the option's help says it covers boxes.
- Python `sg` 0.4.6: the stubs carry the two new whats.

## 2.3.0

Two cheats, for clearing ground and for a hurt player, and a placement fix.

- **New `remove terrain` (a cheat): dig out a box of ground at once.** Every 1 m terrain voxel whose centre lies in
  `box` (at most 32,768, a 32 m cube) is dug as the game's quarry and deep miner dig one (density 0, removed terrain),
  top layer first, over frames. The report counts the voxels it would dig, those already empty and those kept at
  bedrock (below y 2), the ore it would release by prefab, and the players standing in the box; its `box` is the
  voxel-aligned box, ready for `show preview`'s `boxes`, so the player sees it before saying go. `ores: "drop"`
  (default) leaves each ore as an item where it lay, as a mining charge does; `"discard"` makes none. The opened space
  joins the air beside it, and connected players get every voxel through the game's own terrain sync, one slice per
  state packet. Structures in the box are not touched.
- **New `write health` (a cheat): heal a player.** The body and each organ (brain and lungs) healed of every kind of
  damage, as the game's healers heal them (HealAll on each), so brain damage goes too. `player` by name or id, in the
  game or not; a dead player is refused (`player_dead`). The reply gives each part's damage before and after and
  whether every part reads none; hunger and thirst are left as they are.
- **build structure: a face-placed piece's own position builds it in the same place.** An elevator shaft or level
  stands on the face of its cell, and a point on that face was snapped to either cell depending on the coordinate
  (the game rounds a half to the even number): with its front toward -x, `at` x -848 built at -846 beside a level
  standing at -848, so the shaft did not join. The cell is now taken 0.1 m along the piece's front, as the game files
  a standing piece, so the face names the cell in front of it; a point inside a cell is read as before.
- Python `sg` 0.4.5: the stubs carry the two new whats.

## 2.2.0

Smaller and more exact replies, from what agents ran into.

- **inspect contents is compact by default.** Each occupied slot is `{slot, reference_id, prefab_name, quantity}`,
  with what the occupant holds itself under `slots` (only when it holds something) and `slots_not_shown` past the
  depth limit; no null keys, no empty slots. `include: ["detail"]` gives the full form (each slot's `index`,
  `display_name`, `slot_class` and its `occupant` whole), `include: ["empty"]` the full form with the empty slots
  too, as before. A list of 30-slot lockers answered 77 KB, mostly nested nulls and empty slots.
- **empty_slots_omitted counts the holder's own slots.** A 30-slot locker reported 74, counting the empty slots of
  the suits and backpacks in it; an occupant's empty slots are still left out, and no longer counted.
- **move item auto fills stacks first.** With `slot` auto and `merge` on, matching stacks are topped up to their
  most in slot order, and the rest goes into the first empty slot: 3 into a locker holding 3 of at most 5 makes it
  5 and puts 1 in a free slot (before, the whole 3 took a new slot). Part of a stack is split into the free slot
  first and the stacks are topped up from it. A move spread over several slots answers `filled`: each slot, the
  stack there, how many were `added` and its `quantity_now` read back after the move. With no empty slot the
  matching stacks must take all of it; into a slot given by index the whole moved stack must still fit.
- **find thing gives a stack's quantity**, as find item does; things that are not counted leave it out.
- **fields reads id, prefab and label** as `reference_id`, `prefab_name` and the label (`custom_name`, else
  `display_name`), on every verb, and says so in `fields_mapped`. A reply with its own `id` key keeps it.
- **A confirmed job's reply keeps only what fields and omit keep.** The MCP server polled the job without the call's
  shape, so `fields: ["status", "verification.ok"]` on a confirmed swap still answered the whole job view.
- **swap cable, pipe and chute verification leaves the network device lists out** (each network's `device_count`
  stays); `include: ["network_devices"]` lists them. An 87-device network sent about 7 KB on every swap.
- **A report keeps the lists fields names.** A report over 12 KB answers its summary form, which drops every list:
  `fields: ["cells"]` on a long `build pipe` dry run came back without its cells. The size is now judged as the
  call's fields and omit write the report, and the summary keeps every list fields names.
- Python `sg` 0.4.4: the stubs carry the new reply shapes.

## 2.1.0

StationGod handles multiplayer: on a dedicated server with several players, every tool that acts for "the player"
can be told which one, and show draws for all of them.

- **`as_player` on every verb.** A player's name as the game shows it (any case, or part of it) or their id says who
  "the player" is for that call: `near: "player"`, `looking_at` / `id: "looking_at"`, placing at the crosshair, the
  `player` frame, `materials` or `refund_to` `"player"`, `move item` to `"player"`, `move player`'s default,
  `inspect player`, carried goods for trade, distances in replies, and `show`'s screen. A job keeps its call's player
  for every later step. Without it, a server with several players refuses those calls as before, and the message now
  says to give `as_player` and names the players. `write screen`'s own `as_player` means the same.
- **The sidecar's player.** `--as-player <name>` (or `STATIONGODMCP_PLAYER`) names the player an agent acts for: the
  sidecar adds it to every verb call that names none, script calls included.
- **show draws for everyone.** `show preview` and `show highlight` with no `as_player` and several players connected
  draw on every connected player's screen instead of refusing `no_view`. `drawn_on` is now a list of the players whose
  games drew it. A player whose game cannot be reached (no StationGod, left) is a note; the call fails only when no
  screen could be drawn on. Highlight distances are from the first current player's camera, said in a note. Clearing
  clears every player's screen.
- **`find thing` filters by colour.** `color` (a name or index, as `write paint` takes it) keeps things showing that
  colour; `painted: true` keeps paintable things painted off their own colour (`false`: still in it).
- **run_script on an installed sidecar.** `build.ps1 -Deploy` copied only the sidecar's top-level files, so
  `%LOCALAPPDATA%\StationGodMCP\server` had no `python\sg` and scripts failed "No module named 'sg'". It copies the
  whole sidecar now, and a sidecar without sg says how to fix it instead.
- Error descriptions that read "a as_player" and "no local as_player" say "player" again.
- Python `sg` 0.4.3: every verb function takes `as_player`.

## 2.0.2

- **A plan's ref keeps its build_arguments whatever the plan call showed.** fields and omit are applied by the game,
  so a `plan route` with `fields: ["found", "route.waypoints"]` came back without build_arguments, its ref held that
  reply, and `build {from_plan}` refused it as a plan that found nothing. The MCP server now asks the game for
  build_arguments as well on a plan route or plan spot call whose fields or omit would leave them out, keeps them in
  the ref, and takes them out of the reply, so the caller still sees only what it asked for. list_limits, the 12 KB
  cut and output_file never touched the ref's copy. `repeat` and refs as targets work on what the reply showed, as
  before.

## 2.0.1

- **build's from_plan works on its own.** `build {from_plan: "r1"}` builds the plan route's or plan spot's
  build_arguments (`"r1.spots.2"`: that spot, default the first): `what` comes from the plan when it is left out, the
  options given beside it replace the plan's, and a run given beside it (waypoints, cells, piece or pieces) replaces
  the plan's run. Before, the MCP server sent from_plan to the game unread, so build asked for `what` and then for the
  run. A ref of another call, a plan that found nothing and a `what` other than the plan's are refused at from_plan.
- **Every plan reply carries a ref**, as the refs topic says; a plan route with no long list had none.
- **sg 0.4.2: `sg.build(from_plan=p)`** takes the plan reply or one spot (`p['spots'][2]`) with `what` left out; the
  hub resolves it as it resolves a ref, and the IDE stubs carry that form.

## 2.0.0

StationGod 2.0 replaces the 1.x tools with 17 verbs (find, inspect, survey, read, write, plan, check, build, swap,
remove, move, trade, show, undo, server, help, run_script), most taking a `what`: one set of option names, one write
rule (typed ids act, everything else reports until `confirm: true`), refs and a 12 KB reply cap, scripts through
`run_script` and the `sg` 0.4.1 library, and a cost build that keeps StationGod's frames inside the request budget
(work over frames, followed and refreshed facts, a world index, replies written off the game's thread). A 1.x tool
name is not taken: an agent or script written for 1.x must use the verbs. Python `sg` 0.4.1 ships with it.

- **A long frame is logged with what identifies it.** When the game's whole frame ran 50 ms or more and 2.5 times the typical frame (a running average), or StationGod's
  own Update 16 ms or more, the log says (at most once per 10 s) the frame, its whole ms, StationGod's ms by part
  (world stores, subscriptions and facts, world model, requests and jobs, previews), the calls it ran with their ms,
  and the GC collections in or after it. Always on; nothing is allocated unless a line is written.
- **find water reads a refreshed set and answers `as_of`.** Which atmospheres and pipe networks hold water is swept
  in the background a slice a frame (while find water is being asked); a call reads that set, each source's water
  read now, and `as_of` is the game time its sweep began. Its cost follows the sources, not the world's atmospheres.
  The first call (and the first after ten idle minutes) reads the pools itself, as of now. With `min_mol` 0 only
  atmospheres that held some water are listed.
- **sg 0.4.1: a list the game cut raises instead of handing a script part of it.** A reply's `truncated` names the
  lists the game cut (a nested one such as `results[].slots`, or a top-level list other than the main list); using
  one (iterating, len, an index, `in`, its truth) raises `sg.Error("truncated")` whose `fix` says how to get it whole,
  and `.entries` gives the part that came. The main list pages as before.
- **A find subscription's evaluation keeps to the subscription lane's share.** The find handler's own first steps ran
  to the frame's end, so a new evaluation could take the frame's whole budget; they now stop at the lane's end.
  `stream_costs` counts each evaluation as a sample of every subscriber's stream, its ms split evenly over them.
- **find device with a prefab or a name, and find room with an id, are scheduled as bounded again** (1.33.2's
  `x-cost-when`, by the call's arguments): they go to the light lane by their measured cost instead of always waiting
  in the heavy lane.
- **The default list caps are back** (1.33.2's `x-default-limits`, lost in the verb move): find plant (plants 15),
  room (10), water (sources 15), food (3 each, not_counted 5), check ignition (items 12), inspect slots (5), inspect
  chip (stable_selectors 12), plan mining (sites 3), trade inventory (contacts 2), server info (methods and
  reflection 10), server profiling (scopes 10, calls 8), survey feeds (devices 15, unreached 10), survey area (pieces
  40, devices 20), swap cable, pipe and chute (devices 5). A cut list says so in `truncated`, and `list_limits` keeps
  more. Scripts and programs are never cut: the hub lifts the caps there. With StrictArguments off, `fields`, `omit`
  and `list_limits` given as options now shape the reply too.
- **build structure's and show preview's `at` read the help's words.** `"looking_at"`, `{looking_at: true, right, up,
  forward}`, `{relative_to: "player" | "looking_at" | id, frame, right, up, forward, anchor}` and `{on_face: true,
  along_right, along_up}`: a relative offset was read under the old names and silently dropped, `"looking_at"` was
  refused. orient's thing target is an id. `above_floor` is read as itself (no `above_floor_m`).
- **Unknown keys in nested options are refused with the nearest names**, never dropped: placements, `at`, `orient` (and
  its `ports` and `flow`), `spread`, the build runs' `piece`, `pieces`, `branches` and `extra_ends`, plan route's
  `start`, `end`, `reroute`, `trunk` and `reserve_ports`, plan spot's `require`, read sample's `reads`, show preview's
  `boxes` and survey wall's `free_rects`.
- **undo of a build or remove job works again, and is spread over frames.** It failed with an internal error since
  the handlers answer typed replies. Its replayed removal, placement and piece-run planners now run a step at a time
  over frames, as every other call does, instead of in the call's frame.
- **`server stop` answers what PLAN 2.2 says.** One run: `{id, first_line, state, line, left, in_flight, undo}`
  (`left`: what the run has changed and not restored, with the code line of each write; `in_flight`: each job it
  started that has not ended, with its fate; `undo`: `undo script-N` when there is something to undo). No id: `{runs,
  count, left}`. A job id drops a job still waiting in the queue; a started job is refused `job_not_waiting` and runs
  to its end (it was `method_not_found`).
- **A find can be subscribed to.** `subscribe {topic: "find", what, ...the find's options, interval_s}` (thing,
  item, device, container, frame, damaged, pad, water, food, plant, room, gateway; no paging or shaping options)
  answers the whole list once, then sends `find_update` events with only what changed: entries added, changed and
  removed by key, and the reply's other keys when they changed. One evaluation of a query serves every subscriber of
  it; it runs again every `interval_s` (default 10 game seconds) and earlier when the world model sees a change on
  its channels. Replies and updates carry `as_of_s`. `server info` gains `runtime.subscriptions` (measured load,
  shared reads, find queries and evaluations).
- **sg 0.4.0: `sg.follow("find", what, interval_s=10, **options)`** follows a find through the hub: `.result` is the
  whole reply kept current from the game's updates, `.next(timeout)` the next change, `.close()` (or `with`) ends it.
  The hub relays the find topic like the others.
- **Subscriptions share their reads and are admitted by what they cost.** Every subscription sampled in a frame
  reads a device's value once, whoever subscribed to it (any connection, any hub session), and subscriptions with the
  same interval are sampled on one grid of game time (multiples of the interval), so they come due together. A
  gateway-scoped read (`read logic`, a subscription's or `read sample`'s sample) finds its devices in the gateway's
  kept map. `subscribe` measures its first read and admits against the projected load from measured costs (each
  sample moves it), not fixed per-value guesses; a subscription past the load is refused `subscription_limit` after
  that read, keeping nothing.
- **Frames' faces, damaged things and gateways' devices are followed, not rebuilt per call.** The mod keeps them from
  the game's change points (structures placed, removed or rebuilt, doors, rooms, terrain edits, every damage write,
  cable networks' device lists). `find frame` measures a frame's faces again only after something near it changed; `find
  damaged` reads the damaged things instead of every thing, so its `scanned` is now the number of damaged and wrecked
  things it looked at; a gateway-scoped call reads the gateway's kept device map. `server info` gains `runtime.facts`;
  `[Performance] VerifyFacts` checks every read against the game.
- **Replies are written off the game's thread, once.** The game's thread copies the facts into plain views and hands
  them to the connection's writer, which writes the reply text once, applies `fields`/`omit`/`limit` as it writes and
  stops keeping text at the size cap (`reply_too_large` still reports the whole size and every list's length). A
  report's summary form and `report_too_large` are decided there too. Nothing on the wire changes but `server info`'s
  counters: a method's `main_thread_ms` is its handler alone, and `serialize_ms` the writer thread's time.
- **First calls after a load cost little more than later ones.** The mod compiles its own code and what it calls at
  load, a millisecond of each frame (about 2 s of frames), instead of in the first call of each kind.
- **Long work is spread over frames.** Scans, plans, route and flight searches, ore search, apply loops and job
  steps run in bounded steps inside StationGod's frame budget (job steps included); a call's own wall time may grow,
  the game no longer freezes for it. A cancel or a deadline stops started work at its next step.
- **The mod answers verbs.** Every call is a verb, and most take a `what` naming the kind of thing:
  `{"method": "<verb>", "params": {"what", ...options}}`. The tool surface is the 15 verbs - `find`, `inspect`,
  `survey`, `read`, `write`, `plan`, `check`, `build`, `swap`, `remove`, `move`, `trade`, `show`, `undo`, `server` -
  plus `help` and `run_script`, each with its generated instructions. The old per-tool methods are gone: a call naming
  one is refused `method_not_found`.
- **Calls are checked in verb names, and `help` answers the built pages.** Every call is checked against its what's
  options before anything is sent - every problem at once as `invalid_argument`, with the nearest valid names - and the
  mod binds them to typed option classes generated from the catalogue. A what that takes an id takes a list, answered
  one row per id (`results`, `count`, `success_count`, `error_count`); a write that cannot be undone refuses a list,
  naming `run_script`. Replies come from shared writers: one report shape, list pages, per-id rows. `help` lists the
  verbs and topics, gives a verb's whats and shared options, one what in full, and the shared topics, and with
  `lang: "python"` the stub for script calls. `--record <path>` appends one line per call.
- **One write rule: typed ids act, everything else reports until `confirm: true`.** So do build, swap, remove, trade
  and undo, and every cheat. A write whose targets were not typed out - a ref, a network, a spread - reports too,
  listing every target with its current value. Every report carries `report_only` and `targets` (rows with the undo
  mark, `placed` for builds); `confirm: false` only reports. A confirmed job answers when it is done, up to `max_wait`;
  past that it answers its id, and `inspect job` follows. `undo` takes back a build or removal job, a bulk write
  (`write-N`, what a write on a list acts as) or a script run.
- **Refs and the reply cap.** Replies that are reports, plans, cut, or lists with `has_more` or three or more ids carry
  a ref `rN`: a target, or `repeat` to call it again - with `confirm: true`, the report it listed runs for real. A
  direct reply over 12 KB is cut to about 4 KB with `ref`, `cut` and `next`; a report, `whole: true`, `output_file`
  and `list_limits` are never cut.
- **run_script.** A run is `script-N` on its own stream, served by a pre-started Python worker (one per run, in a
  kill-on-close Job Object on Windows; `--python` picks the Python, sg ships next to the binary). Without `confirm`
  it is a report run: every write is listed `[id, name, current -> new]` and nothing changes. With `confirm: true`
  writes act on seen targets (ids this session's replies showed, the code's own constants and selectors, the run's
  builds, `player`); an unseen target stops the run with its rows and the fix. Saved scripts (`write script`,
  `find script`, `inspect script`, `remove script`) run through `run_script {name, args}`. `server {what: "stop"}` (or
  cancelling the request, or a world change) stops a run once; its `finally` may still put back what it wrote and its
  held restores, and the worker is killed 5 s later. Confirmed runs answer within `--confirmed-ceiling-s` (30 s), then
  `script-N running`; `inspect job` follows. Replies end with the writes by outcome and a cost line; a run that left
  something is a notice on every reply until inspected.
- **The journal, undo of runs, and the session end.** Each hub writes a journal (`--journal-dir`) ahead of every write
  of a run; the next hub serving an MCP client adopts what an earlier one left (`script-<pid>.N`), reads what its held
  restores did, and reports it on its first reply. `undo {id: "script-N"}` puts a run's logic writes back to their
  values before the run, newest first, reporting until `confirm: true`; a target changed since is left unless
  `allow: ["overwrite"]`. When the client closes stdin the hub stops every run, lets their cleanup writes and held
  restores go for 0.3 s, then ends the session so the mod applies what is still held.
- **Frame cost measurement.** `server {what: "info", include: ["counters"]}` adds `runtime.frame_ms`: StationGod's
  request time per busy frame in fixed buckets, reported as `frames`, `p50`, `p90`, `p99` and `over_8ms`, with the 20
  `buckets` so two reads can be differenced into a window; the default reply is unchanged. A reply says `budget_hit`
  when the frame's request budget had been reached as the call's handler finished; it is left out otherwise, so
  ordinary replies are the same size.
- **The game-side counters, profiling, and fixes that change no replies.** The same `include: ["counters"]` adds
  runtime counters next to `prefab_index`: how long jobs hold the game tick (`job_holds`, counts in five length
  buckets), the print log fill (`print_log`), prefab-index `arrived` and `left` totals, the lint chip-program cache
  size (`lint_chip_programs`) and the batch console line rate (`batch_console`). `server profiling` gains a
  `job_gas_walk` scope for the gas move's per-tick pipe network walks.

  Under the hood:
  - The mod build takes game assemblies only from their HintPath, so a stray .NET 8 dll in the repo can no longer
    break it.
  - The parsed chip-program cache and print provenance's stop flag reset on a world change.
  - The state packet count is atomic.
  - A request's argument names are checked once, not again on the main thread after a strict connection checked
    them.
  - Five unused members are gone.
  - The catalogue's integer bounds, stated defaults and stated maximums match the code.

- **Every call states how its cost may grow, and server info shows StationGod's worst frame.** Each what's `x-cost`
  gains `growth` (`by-id`, `index`, `area` or `plan`; a walk of the whole world is not one), the promise the cost gate
  measures on a normal and a large world. `server info` with `include: ["counters"]` adds `update_ms`: StationGod's
  whole frame, job steps included (`frame`, `frames`, `worst_ms`, `worst_frame`, `over_budget`, `buckets`, and
  `recent`, the latest frames over 1 ms with their numbers).
- **`read snapshot` answers again.** Its reply carried `truncated` twice (its own flag and the reply's list), and the hub
  refused it; `server command` (run) and `move item` into a vault or silo had the same flaw. Their own flags are gone:
  a cut list is in the reply's `truncated` list, as everywhere else.
- **One world index.** The mod keeps its own index of the world's things, by prefab and by class (structures, frames,
  devices, items, plants, pads, silos, dishes, food and machines that hold reagents), kept by hooks on the game's own
  add and remove paths; calls ask it instead of copying the game's lists. `server info` `runtime.prefab_index` is now
  `runtime.world_index`, with `classes` (things filed per class). When a game update breaks its hooks, world queries
  refuse `game_changed` instead of walking everything. The `[Performance]` debug switch `VerifyPrefabIndex` is now
  `VerifyWorldIndex` and checks every class query too. Every call now reads the world through it: no call copies a
  game list any more, `find food` reads only food and drink, `find pad` only pad centres, machine stock only machines
  that hold reagents. Lists the game kept in its own order now come by reference id (silos, pads, frames, machine
  stock). The loaded prefabs' catalogues (what kits build, swap targets, each family's kits, the ignition table) are
  built once per load instead of per call; logic-type names are one lookup; the lint rule file is looked at once per
  frame at most.
- **Every paged list walks under a cursor.** `find device`, `find item`, `survey area`, `survey network`, `inspect
  screen`, `read flight_log` and a silo's store in `inspect contents` now keep their first page's entries under a
  cursor like `find thing` (`cursor_id` on the wire), describe only the page's entries, and take later pages from the
  kept entries instead of searching again. One thing's list (screen, flight log, silo store) walks for a call that
  names one id; a call naming several pages each by offset. A later `read flight_log` page's `offset` counts the rows
  its walk passed.
- **Scripts walk a list only when they ask.** In `sg`, a reply's main list is the page the call answered: `.walk()`
  goes through every entry page by page, `.all()` pages in the rest, `.more` says entries remain. A `for`, `len`, an
  index or a returned value no longer fetch pages behind your back. The hub pages every list on the mod's own walk
  (no more offset re-scans) and keeps at most 256 walks, dropping one idle for ten minutes (`cursor_expired`).

## 1.33.2

First release of the 1.33 changes (tags v1.33.0 and v1.33.1 were never built: the Workshop ChangeLog was over 8000 characters; every entry is now one shortened line).


- **A `fields` name with near keys answers `fields_closest` alone**, for every tool: `fields_valid` (every key the
  reply had, sorted, up to 100) is left out when each unmatched name has near keys, and added as before when one has
  none. On `planet`, where every key of `gases`, `range`, `temperature_parts` and the rest counts, `fields:
  ["temperature_part"]` answers about 0.5 KB instead of about 1.4 KB. `tool_info {tool}` `reply_keys` lists them all.
- **`network_snapshot` leaves out zero gas ratios by default** (changed default). Without `logic_types`, a gas or
  liquid ratio reading 0 (`RatioOxygen`, `RatioNitrogenInput2`, ...: four per gas on a filtration unit) is left out and
  counted in the device's `zero_ratios_omitted`. One filtration unit's snapshot drops from about 10 KB to about 2 KB.
  `include_zero_ratios: true`, or naming them in `logic_types`, reads them as before; `Ratio` itself and
  `CompletionRatio` always stay.
- **`grid_survey` `prefab`, `prefabs` and `prefab_contains`** list only the pieces and devices of those prefabs, with
  `network_ids` and `kinds` (as `find_items` and `find_things` read them). A 300-piece `pieces` section of about 50 KB
  comes to about 9 KB for its 50 insulated pipes (`prefab_contains: "Insulated"`).
- **`lint_layout` `reference_ids` and `since_id`** list only the findings on the things a build just placed:
  `reference_ids` keeps findings naming one of them (as `reference_id` or `other_id`), `since_id` findings on things
  with that id or a higher one (the game numbers things in the order it makes them, so that thing and those made after
  it). Both given, either keeps a finding; they compose with `codes` and `exclude_codes`, `counts` still counts every
  finding and `filtered_out` the rest. A room with 90 standing findings and 2 on a pump just placed: about 26 KB, with
  `since_id` under 1 KB. Help: `tool_info` lint_layout/filters.
- **`find_items` `group_by`** sums the matches instead of listing each item with its holder chain and position:
  `holder` gives one entry per outermost holder and prefab (`prefab_name`, `display_name`, `quantity`, `entries`,
  `location`, `holder`, `position`, `distance_m`; loose items of a prefab together, with no holder), `prefab` one entry
  per prefab (`quantity`, `entries`, `holders`). Groups come in the order of their first entry and page like items. 360
  stacks in a row of 12 lockers: about 130 KB listed, about 25 KB by holder, under 1 KB by prefab.
- **`find_items` `exclude_in_use`** (default false) leaves out parts a device is using and what is inside them (a
  running filtration machine's filters, chips in their housings: the `in_use` rule `move_item` refuses on), counted in
  `in_use_left_out`. The default lists them as before: a chip sits in its housing for good, so leaving such parts out
  unasked would hide every installed chip from a search for chips.
- **A Combustor standing where it was built is replaceable again.** `check_replaceable` and lint_layout's
  `not_replaceable` called freshly built Combustors not replaceable, naming only the Combustor: its inner pipe ends lie
  in the cells its own Input2 and Output1 ports face, so the game's adjacent-device check (`Device.CanConstruct`) on a
  cursor where it stands met the Combustor itself ("Cannot place adjacent to Combustor"). That refusal now counts as
  the replaced thing's, and the devices the ports meet are checked again without it, so a real neighbour still refuses
  (rule `adjacent`, naming its id). Any device whose ports meet its own cells gains the same.
- **`controls_blocked` no longer flags a device with no controls.** A device whose prefab lists no interactable a
  player uses (`Thing.Interactables` empty, or indicators only: a Medium Convection Radiator) has no control side, so
  nothing in front of it is reported; before, its forward stood in and lint_layout flagged radiators against walls.
  `describe_prefab` leaves `controls` out for such a device, as its help already said, and a placement preview no
  longer reports `controls_blocked` for it; `orient` still aims its forward.
- **`grid_survey` cells answer what occupies them by default** (changed default). Each cell is `at`, `empty: true`
  when it holds nothing, `frame_id`, `faces` (six characters, +x -x +y -y +z -z: `.` nothing, `w` wall, `g` window,
  `x` door) and `small` (left out when every small cell is `.`), with a short legend. A 125-cell page of a framed,
  walled hub drops from about 94 KB to about 13 KB. `cell_detail: "full"` gives the cells as before (room, frame
  build state, walls by id and prefab, `small`, `support`, the long legend). `compact` is gone: callers that passed
  it drop it (the default is smaller still) and callers that read `support`, `walls`, `frame` or `room_id` pass
  `cell_detail: "full"`.
- **`lint_layout` `codes` and `exclude_codes`** list only the findings of those codes, or leave them out (a room's
  not_replaceable cladding pairs no longer bury the rest). A `rule_error` goes with its `rule_id`. `counts` still
  counts every finding; `total` and `has_more` follow the listed ones and `filtered_out` says how many were left out.
- **`fields` finds keys below the entries.** A single name that is no entry key but ends exactly one deeper path is
  read as that path (`pressure_kpa` keeps `atmospheres.atmosphere.pressure_kpa`), listed in `fields_mapped`; several
  such paths, or a near name, are named in `fields_closest` (`gases` -> `atmospheres.atmosphere.contents.gas`). A
  unit spelt out reads as the short one: `total_moles` for `total_mol`, `temperature_kelvin` for `temperature_k`.
- **An `output_file` name with a folder is refused naming the folder and machine** this MCP server writes to (the
  machine the server runs on, also with a remote game), so the caller knows where to read the file.

- **No tool takes a part out of a device that is using it.** `move_item` and `silo_deposit` refuse with `in_use`,
  naming the device, its label and the slot: a programmable chip in any chip holder (IC housing, a circuit device's
  chip slot, laptop, robot, suit, tablet) and a computer's or console's motherboard always; a filtration machine's or
  atmos dock's filter, the battery cell of a placed battery-run machine (area power control, battery wall light,
  robot, rover) and the canister of a Stirling engine, portable generator, composter, portable air conditioner or
  portable hydroponics while the device is switched on. Taking a running chip out resets it and stops its program.
  `allow_in_use: true` (per move in `moves`) takes it anyway; `silo_deposit`'s dry run reports the refusal and its
  filter form skips such parts; a build's `from_id` never pays with them. Battery chargers, canister docks and carried
  gear (suits, tools, helmets, jetpacks) are not guarded. Help: `tool_info` slots/in_use.

- **`vault_transfer`: move stock from one Ingot Vault straight into another.** `from_vault_id`, `to_vault_id` (either
  may be a Remote Vault), `items: [{prefab_name, prefab_hash or reagent, quantity}]` or nothing for everything. Each
  line comes off the source as the vault's vend takes it and onto the target as its import adds it (ingot grams of
  reagent, ore and ice counts); no item is made and nothing passes a locker or room, so ice no longer melts into the
  air on the way, as it could going out with `vault_withdraw` and back with `vault_deposit`. More than the source holds
  moves what it holds, marked `partial`; each entry reports both vaults' amounts before and after. Both vaults must be
  on and powered; dry run by default. New refusal `same_vault`.

- **Runs keep joined clients' pipe, cable and chute networks in step with the host.** A run builds all its pieces in
  one frame, and a client builds them from one state packet in the same order, each piece naming the network it ends
  in. A run built in its plan order could start a piece alone on a new network (the first piece of a branch, the far
  end of a line), have the standing network take that one in, and later go into another lone piece's network: the
  client then merged away the network the host kept, threw in `Pipe.DeserializeOnJoin` (losing the rest of that
  packet, so later updates for the run's last pieces threw too) and then at `StructureNetwork.DeserializeDeltaState`
  on every packet. Every run now grows outward from the standing pieces it touches, even with no changed cell, so no
  piece of a run that meets a standing network stands alone, and the standing network keeps its id. A client that
  already lost a network needs to rejoin once.

## 1.32.0

Smaller inventory replies, and a `fields` name that is nearly right no longer costs a second call.

- **`container_contents` leaves empty slots out** at every depth, so a player with empty ore bags and backpacks answers
  with what they hold. An item holding nothing keeps no `slots` list. `empty_slots_omitted` counts the slots left out;
  `include_empty: true` keeps them (to find a free slot). `slots_not_shown` on an item past `depth` now counts the
  slots a deeper call would show (the occupied ones, or every one with `include_empty`).
- **`fields` near misses.** A name that matches no key but has exactly one safe match in the reply is read as that key,
  and `fields_mapped` says so (`{"name": "display_name"}`). Safe: the same words respelt (`REFERENCE_ID`,
  `displayName`), in another order, or with one naming qualifier more or fewer (`display`, `count`, a unit:
  `slots_used` or `used_slots` for `used_slot_count`, `name` for `display_name`, `distance` for `distance_m`), or one
  typing slip in a word of four letters or more. Any other unmatched name stays in `fields_unmatched`, now with `fields_closest` naming up to
  five near keys (`network` -> `networks`, `refund` -> `refund_enabled`) before `fields_valid`.
- **One naming across tools.** Slot keys follow the rest: `container_contents`' slot `name` is now `display_name` (as
  in `inspect_slots`), `list_containers`' `slots_total` and `slots_used` are now `slot_count` and `used_slot_count`,
  and `inspect_slots`' `total_slots` is now `slot_count` (as `describe_device`'s device has it). `tool_info` topic
  shaping/names gives the naming scheme.
- **`clips_surface`** (lint rule): a small-grid device whose mesh
  box runs more than 0.1 m into a wall, floor or ceiling plate or a frame's body it does not rest on, named with how
  deep. A device rests on the face plane behind its small cells along its top (its back when mounted); a pump built
  lying, its top sideways, rests on none and is sunk into the floor.
- **Lint `controls_blocked` reads meshes too** (the layout preview's own check is unchanged). Besides the cell in front, any plate, frame or thing whose mesh box covers a
  quarter of the controls side within 0.5 m of it, or across it, blocks it: controls sunk in a floor, facing down
  onto one, or pressed against a furnace's body 0.44 m away. A lying Turbo Volume Pump (controls on its local top,
  turned sideways) passed before because only the empty small cell in front was asked.
- **`blocks_window`** (lint rule): a device or other small-grid thing whose mesh box crosses or sits on a window's
  plane within the window's rectangle, mounted there or not (pipe analysers on a glass wall). New lint function
  `window_crossed(x)`.
- **Lint problems refuse.** The building tools' dry-run lint findings (`lint_<rule id>`) at level `problem` now refuse
  the request (place_structure, place_cables/pipes/chutes, and the plan tools' dry runs), naming the rule and how to
  allow it: its `level` warning, or `"enabled": false`, in the save's lint-rules.json. Warnings and info stay warnings;
  a rule turned off never runs. `controls_blocked`, `clips_surface`, `blocks_window` and `chute_outside_frame` ship at
  level problem (`controls_blocked` stays info for a forward fallback); `solar_outdoor_reinforced` was already one.
- **No runs on a window's plane.** `run_crosses_window` (now level problem) takes every cell on a window's plane
  inside the closed square of each face it covers: seams with the next pane, edges and base included (a run on the
  frame edge between panes no longer passes). The route planners keep off those cells while the rule is a problem,
  pay 6 more per cell at warning, and ignore windows when it is off. grid_survey's `g` overlay and place_structure's
  `crosses_window` read the same closed squares.
- **`plan_chute_route` honours `chute_outside_frame`** while it is in effect, whatever the `style`: cells outside a
  frame's body are refused at level problem, avoided at warning or info; the ends and the cells next to them (a
  device's port stub) are exempt. A note says so.
- **`chute_outside_frame`** (lint rule): a chute piece with a cell outside a frame's body (on a frame's face, a wall
  or floor plane, or in air) warns; a device's port stub (the piece in its chute port's joining cell, or one cell
  from it) is not checked. New lint functions `clips_surface(x)` and `port_stub(x)`. `place_chutes` dry runs warn
  `lint_chute_outside_frame`.
- **Route planners take one `style`** instead of `frames_first`, `prefer` and `inside_frames` (gone; passing them
  is an unknown argument). `plan_cable_route`, `plan_pipe_route` and `plan_chute_route` alike: `supported` (default:
  over frames or along walls before air, as `frames_first` did), `frame_edges`, `walls`, `hidden` (each supported and
  preferring those cells; hidden the least visible route), `inside_frames` (only cells inside or on a frame, the ends
  excepted) and `free` (the shortest, air or not). No kind keeps to frames unless asked: a chute route stays inside
  them with `style: "hidden"` or `"inside_frames"`.

## 1.31.0

Lists filtered by prefab cost the game a fraction of what they did, and one call counts several prefabs.

- **Prefab index.** `find_things`, `find_items` and `item_totals` with `prefab`, `prefabs` or `prefab_contains`, and
  every other item list filtered by prefab (`list_containers`, `vault_deposit`, `silo_deposit`), read only the things
  of the matching prefabs instead of walking every thing in the world (some 34,000 on a big base). The index follows
  the game's own lists of things: it hears of every thing they take in and let go, is rebuilt when a world loads, and
  reads each thing's membership from the lists themselves, so it answers what a full walk would. Everything else a
  reply holds (where a thing is, its holder, quantity, position) is read live as before. Replies are the same: order,
  paging, totals and truncation; `find_things`' `scanned` counts the things actually looked at.
- **Machine stock and silos without a walk of every structure.** `find_items` and `item_totals` skip the walk over
  every structure for machine stock when the prefab filter can match no ingot (stock counts under an ingot's prefab
  or none), and find SDB Silos through the prefab index instead of walking every structure.
- **`prefabs`: several exact prefab names in one call** (up to 200) on `find_things`, `find_items` and `item_totals`.
  Not with `prefab`; with `prefab_contains` both must match. Each result's `prefab_name` tells them apart.
- **New setting `[Performance] VerifyPrefabIndex`** (default `false`): every indexed call also walks every thing and
  logs a warning when the two differ. `mod_info`'s `runtime.prefab_index` reports whether the index is in use, what it
  holds and, with the check on, the calls checked and the differences found.
- When a game update moves one of the places the index listens at, the mod logs it and the lists walk every thing as
  before.

## 1.30.2

A client joined to a server keeps the same pipe and chute networks as the server while StationGod jobs build.

- **Each job step reaches the clients on its own.** A client applies a state packet in a fixed order (new networks,
  new things, destroyed things, then the network rebuilds), not in the order the server made the changes. A run that
  removed pieces in one frame and built in the next often landed in one packet: the client placed the new pieces into
  the network from before the split, then replayed each split over pieces the server's split never saw, and dropped a
  network the server kept. The server then sent that network's state in every packet and the client threw at
  `StructureNetwork.DeserializeDeltaState` each time, losing the rest of the packet; only a rejoin cleared it. With a
  client connected, a job's next step now waits until a state packet written after its last step's frame has gone
  out (about 50 to 100 ms a step; a job goes on after 10 s without one and logs a warning).
- **A job's own merge keeps the network clients keep.** When a changed run cell or a split long straight's singles
  join a network that stood there before, the old piece's network now goes into that one (the clients put the new
  pieces there) instead of taking it over unseen by the clients. A merge with a network of only the new pieces keeps
  the old network's id as before.
- A client that already lost a network needs to rejoin once.

## 1.30.1

Fewer long frames on a busy server, and mod_info says who calls what.

- **Three calls wait for the heavy lane.** `run_console_command` and `rocket_status` are costed `world` and
  `dish_aim` `plan`, so they run at most one a frame, after the quick calls and within the frame's budget, instead of
  in the light lane, where nothing stopped a slow one.
- **Pipe jobs skip settles that would do nothing.** After each piece a pipe job applied the game's queued gas changes
  on a pool thread and waited for it. It now skips that when the game has nothing queued (both event queues and the
  awaiting cells empty, no pipe network waiting for an event), which is when applying them changed nothing. Anything
  it cannot read settles as before. `mod_info`'s `runtime.job_settles` counts settles run, skipped and unchecked.
- **Per-connection counts in `mod_info`.** Each entry of `runtime.connections` lists the connection's three
  most-called methods (`calls`, `errors`, `total_ms`), `method_count` and the `subscriptions` it holds. To keep the
  default reply within its budget, `mod_info` lists 12 `methods` by default (was 15; `list_limits` keeps more).
- **`water_sources` says where a slow call went.** A call that holds the main thread 250 ms or more logs, at most once
  a minute, how long it waited for the game's atmosphere and pipe network lists (the game tick holds those locks for
  its passes over every atmosphere), the scan, the rows and the garbage collections during it. The profiler times
  every pool copy as `pool_snapshot`.

## 1.30.0

What StationGod costs a server's main thread can be measured while the server runs.

- **New tool `profiling`.** `action: on` starts a profiling session, `off` stops it and answers the final report,
  `reset` clears it (after `off`, the stored report), `report` reads it. The report gives StationGod's main-thread ms per frame over the
  last 600 frames (p50, p95, max); each timed piece of its update (the request frame, the subscription lane, each
  call's execute and serialise, a job's step, apply and gas open, settle and close, the atmosphere wait) and each timed
  handler and game hook, with total and self ms, count, mean, and p95 and max per frame; the worst frame with its
  breakdown and calls; per method, queue wait, execute, serialise and reply bytes; how long each job held the game
  tick, in ms and frames; and the heap's growth per frame (frames where a collection shrank it left out).
- **Slow frames.** A frame over `slow_frame_ms` (default 8, 1 to 1000) logs a warning naming its three costliest pieces
  and its calls, at most one every 10 seconds, the rest counted. With `csv: true` a rolling CSV goes to
  `BepInEx/StationGodMCP/profile-<time>.csv`: a row per slow frame and a summary row per second, written off the main
  thread, a new file every 10 MB, the newest 3 kept.
- **Off costs next to nothing.** With profiling off each timed piece costs one check, and the timed handlers and game
  hooks are not wrapped at all; they are wrapped when it goes on and unwrapped when it goes off. A failure inside the
  profiler is logged once and turns it off; it never reaches the game.
- **New setting `[Performance] Profiling`** (default `false`) starts it when the mod loads.
- `mod_info`'s `runtime` has a `profiling` summary while profiling is on.
- Host only: profiling measures the game that runs the requests and sends nothing to other players.

## 1.29.0

Things go straight into and out of an SDB Silo, with the silo's own bookkeeping; nothing is dropped on the ground.

- **New tool `silo_withdraw`.** Takes items of one prefab (`prefab_name` or `prefab_hash`) out of a silo straight into
  a holder's slots (`to_id`, default the player; `to_slot`, an index or `auto`), front of the store first, as the
  silo exports. Stacks holding nothing are pooled: matching stacks are topped up, then new full stacks fill empty
  slots, and the store goes down entry by entry, the last entry keeping the rest. A thing that is not a stack, a thing
  holding things (a backpack with its contents, a canister with its gas) and stored food come out whole, each into an
  empty slot, as the silo's export loads them; food comes out rotten, as from the export. A quantity that would split
  such an entry is refused with the quantities that do not. `allow_ground` puts what does not fit in front of the
  holder; otherwise `no_room` and nothing changes. The reply gives the entries taken, where everything went, the
  prefab's total before and after, and the entry count. Dry run by default.
- **New tool `silo_deposit`.** Puts things into a silo from wherever they are, each as one entry at the back of the
  store with everything it holds, as the silo's import stores them (then destroys them); part of a stack takes only
  the part. By `items`, `reference_ids` or a `find_items` filter (`limit`, default 64). The silo's import rule applies
  (items whose slot class fits its import slot), and its 600 entries (an import the silo is saving counts):
  `silo_full`. Dry run by default.
- **A silo's store is visible.** `container_contents` on a silo adds `silo`: the count, capacity, import and export
  in progress, an IC's DispenseSlot and a page of entries (`entries_limit`, default 10; `entries_offset`), each with
  its prefab, quantity, contents and whether it rots when taken. `find_items` and `item_totals` count every entry and
  everything stored inside one at the new `location: silo` (`reference_id` null; `item_totals` adds `silo` and
  `silo_entries`). `move_item` given the id of a thing a silo stores names the silo and `silo_withdraw`.
- **Refusals:** `not_a_silo`, `not_in_silo`, `silo_unpowered` (the silo imports and exports only when built, on and
  powered), `silo_busy` (an IC's DispenseSlot names an entry a withdrawal would take or move; a deposited thing sits in
  a silo's slot), `silo_full`; `not_enough_stock`, `no_room` and the slot refusals as for the vault tools.
- **Multiplayer:** host only. Clients get every change through the game's own sync (new things as the silo's export
  sends them, destroyed things, stack changes, the silo's synced count); no StationGod message is involved, and
  players without the mod see items appear and the count change. Only the host keeps a silo's store: on a client
  `container_contents` shows `entries_known: false`.
- See [docs/silo.md](docs/silo.md).

## 1.28.3

Smaller answers on a big base.

- **`find_things`, `find_items` and `item_totals` take an exact `prefab` and an area.** `prefab` is the whole prefab
  name, any case, as `place_structure` and `describe_prefab` take it (`StructureFrame` is not
  `StructureFrameCorner`); with `prefab_contains` both must match. The area is `near` [x, y, z] with `radius_m` (up to
  1000 m), or `min` and `max` (a box, which `find_things` already had): only things or items whose outermost holder
  stands there, a machine's stock where the machine stands. A deck of 150 frames among 9,427 things is one call.
  `find_items` keeps its `location` filter: `ground`, `player` (carried), `stored`, `machine_stock`.
- **`describe_prefab` counts its small cells** (`small_cell_count`) and lists them only with `include_small_cells`;
  `grid_box` is still their box. `fields` keeps only the keys asked for, such as `allowed_rotations.facing` and
  `allowed_rotations.up`.
- **`summary` on `plan_cable_route`, `plan_pipe_route` and `plan_chute_route`** gives `dry_run_summary` in place of the
  whole dry run: status, ready, every problem in full, warnings as codes, the counts, bridges and splits, and the
  coils or kits needed, without the per-cell list. The route and `place_arguments` stay.

## 1.28.2

`move_player` works in low orbit.

- **`safe_ground` in the low-orbit area** (`Rocket.LowOrbitPlayableBounds`, where orbital launch mounts are deployed)
  no longer drops the player to the planet: the game's safe point starts from the terrain at that x and z, 2 km
  below. Up there it stands the player 0.5 m above the highest structure in that column (a launch mount's deck, a
  station's roof), or keeps the point when nothing is built there; there is no gravity to fall in. Points, `to_id`
  of a thing up there and `near_player` were already allowed by the world-edge check; this is now documented and
  tested.

## 1.28.1

A rocket payload can be put into a payload bay from anywhere.

- **`force` on `move_item` (a cheat: ask the user first).** Puts one whole item into an empty slot, even a hidden
  one, with the game's own move, as a wrench mounts a rocket payload in a payload bay (`RocketPayload.AttackWith`
  calls `OnServer.MoveToSlot` on the bay's hidden slot). The slot must still be empty and unlocked, its class must
  take the item and the item must accept it; a draggable such as a payload is allowed. It needs a slot index, moves
  the whole item, and is not taken in a `moves` list; a stack's own slot, a vault's display slots and a grower's
  slots keep their rules. Without `force` nothing changes; a hidden-slot refusal now names it.

## 1.28.0

A player can be moved anywhere, on a dedicated server too.

- **New tool `move_player` (a cheat: ask the user first).** Moves a player at once to a point (`at`), beside a thing
  (`to_id`: on the side facing the player, at its base) or beside another player (`near_player`). `player` takes a
  name or a reference id; without it, the player. `safe_ground` drops the point onto the ground the game's own
  teleport and respawn pick: the highest surface at that x and z, 4 m above it, away from lava and landers. The reply
  gives the place before and after with each one's room, the distance, and `moved_by`. `dry_run` moves nothing and
  reads where the player stands. Refusals: `player_not_found`, `ambiguous_player`, `player_not_movable` (dead, or
  being dragged), `outside_world`, `client_cannot_move`.
- **Moving a player on another machine.** The game lets a player's own game move their character and the server
  follow, so a position set on the server alone is pulled back by the player's next movement update. The server
  therefore sends the order to the player's StationGod, which moves them (`moved_by: client`), and puts its own copy
  there too. A player in a seat, bed, cryo tube or capsule leaves it for the point the way getting up does, which
  reaches every player (`seat_exit`); this game's own player and a body nobody controls are moved here (`server`).
- **StationGod on a dedicated server and on the players' games must both be 1.28.0** for shared views, drawings and
  moves: the messages between games carry the next protocol, and a game on another version neither sends nor reads
  them (the camera tools refuse `no_view`, `move_player` refuses `client_cannot_move`).

## 1.27.2

Frames can be taken from under a device that stays.

- **`allow_unsupported` on `remove_structure`.** A frame, wall or other large piece that a device is mounted on or
  stands on, with nothing else to rest on, was always refused (`has_mounted`), though the game lets a player
  deconstruct it: clearing the frames under a solar array whose panels stay was blocked. It is still refused by
  default; with `allow_unsupported` it goes and warns `left_unsupported`. The device stays where it is and keeps
  working, since the game checks support only when a thing is placed, but it cannot be rebuilt in place until
  something supports it again (`check_replaceable` and `lint_layout` report it `not_replaceable`). A device the game
  counts as attached to the piece, which the game takes down with it, is still refused whatever is allowed.

## 1.27.1

Build parts that do not stack are found and paid like any other material.

- **Printer mods and other single items pay their build state.** A build state whose entry is an item that does not
  stack (an Autolathe's Autolathe Printer Mod, the Electronics and Tool printer mods, the Pipe Bender mod) was
  never counted, so placing an Autolathe to its last state answered `not_enough_materials` with the mod sitting in a
  `from_id` locker. Every item of the entry's prefab now counts, one per item, in the player and in every `from_id`
  container; building takes it whole, as the game does by hand. Every building tool that pays materials counts them
  the same way, and lists them in its `stacks`.

## 1.27.0

Paging a long list no longer misses or repeats entries when the player moves between pages.

- **`order` on `find_things`, `find_items`, `list_containers` and `outer_frames`.** `nearest` (the default, as
  before) sorts by distance from where the player stands at each call, so pages taken while the player walks overlap
  and leave gaps: a diff of a 9,600-structure box paged 500 at a time reported built pieces as missing.
  `reference_id` sorts by reference id, which nothing moves, so the pages fit together. A cut nearest-first list
  measured from a player says so in its `truncated` note and names `order reference_id`; the `paging` help topic
  explains it.
- `list_containers` breaks distance and name ties by the holder's reference id instead of the order the world
  listed it.

## 1.26.0

Batteries can be charged one at a time, where the console's `setbatteries` fills every battery in the world.

- **New tool `set_battery_charge` (a cheat: ask the user first).** Sets the charge of the batteries named, full by
  default, or `ratio` (0 to 1) or `joules` (clamped to each battery's capacity). Targets: `reference_ids` (up to
  256, each checked alone), `rocket_id` (every battery of that rocket) or `in_id` (every battery cell in a thing's
  slots and their slots: a suit, a tool, a locker, `"player"`). Covers placed station batteries, rocket batteries,
  battery cells of every size (wireless too) loose or in any slot, and a power pylon end's buffer. Each result gives
  `kind`, `held_by`, `capacity_j` and the charge before and after; anything else is `not_a_battery`, naming what
  it is and, when its slots hold cells, the `in_id` call that sets them. Dry run by default; host only, and clients
  see the new charge through the game's own sync.

## 1.25.0

A burst or broken piece is found even when its network does not hold it, and every swap the upgrade tools refuse
names the one call that does it.

- **`thing_health {network_id}` reports broken pieces touching the network.** A burst or broken piece stays in its
  cell, joined at its ends, but need not be on its network, so the network's `things` (and `damaged_only`) cannot show
  it. The network form walks every piece's and device's ends as the game attaches them and adds
  `broken_neighbour_count`, and when there are any a `warning` and `broken_neighbours` (the first one: `position`,
  `pipe_burst`, its own `network` or null, `touches`).
- **`connections` does the same for a network:** the members form adds the `warning`, `summarize` adds the count and
  the list. Filters do not hide them.
- **Refusals that name the fix.** `upgrade_pipes` and `upgrade_cables` (and the clean tools) refuse a piece inside a
  rocket (`rocket_internal`) and a piece in its broken build state (`broken_build_state`, which was `not_complete`);
  `upgrade_pipes` to `repair` also refuses a burst pipe not on the network of the pipes its ends meet (`off_network`),
  since a swap would take its replacement off the line. Each message names the `place_pipes` (`place_cables`,
  `place_chutes`) call that builds a new piece at its cell with its ends and grade and removes the old one in the same
  job.
- `upgrade_pipes` to `repair` takes a broken pipe as well as a burst one.

## 1.24.0

Default replies leave out text and lists most calls do not need; every part is still one argument away.

- **`rocket_status` `explanations` only with `explain: true`.** The paragraphs on `max_recorded` thrust, the landing
  checks and the power tick are in the tool's help (topics `engines`, `landing`, `other`).
- **`describe_device` in short by default**: `logic_type_count` and `writable` (the writable logic types by name).
  `include_logic_types: true` adds `logic_types`, every one with id, name and access, as before.
- **`looking_at` gives the target and a brief `hit`** (`point`, `distance_m`, `face`, `thing`). `include` adds parts:
  `player`, `interactable`, `view`, `hit` (the full hit), `body` (a structure target's body), or `all`. A part asked
  for that is empty (no interactable) is left out rather than `null`.
- **`get_ic_status` returns the last 5 Lua log lines by default** (20 before); `log_lines` takes up to 200, and the
  reply's `truncated` says when more were printed.
- **`rocket_forecast` and `rocket_mining_options` keep their fixed explanations for `explain: true`.** By default
  `assumptions` holds what the request and the rocket change (what-ifs, the stop, warnings, the first engine's thrust
  100 K colder and warmer); `explain` adds the model's rules (physics step, engines on, each engine's feed law, lines
  keeping their make-up, power, cargo mass). `rocket_mining_options` `notes` gives how Mine mode works only with
  `explain`; the note on why `collectable_only` kept nothing stays.

## 1.23.1

- **Removed game objects are checked as the game checks them.** Taking materials from the player
  (`advance_build_state`), the toucher's name in `screen_press`, the power check on a pass-through run and where a
  refund lands beside a stored item no longer treat a removed object as present.

## 1.23.0

- **New tool `screen_read`**: what a ScriptedScreens screen (a Console or Computer board, a tablet, a visor) shows,
  from the host's UI model, so a dedicated server answers too: its surfaces, the screens showing each, and one
  surface's elements with their box on the surface, `shown`, `touch` and props. `image: true` adds ScriptedScreens'
  own PNG of the drawn surface where the game draws (`not_rendered` on a dedicated server).
- **New tool `screen_press`**: touch a control as a player does (click, change with a value, toggle), by
  `element_id` or at a point on the surface; the script's handler runs on its next tick with `player` as the toucher.
- **`rocket_forecast` `mine` switches the miners on.** A miner or gas collector switched off on the pad is modelled
  switched on at the site, as you switch it on to mine, and named in the assumptions; before, it read as collecting
  nothing.

## 1.22.0

- **New tool `advance_build_state`**: builds a placed structure on to a later build state (`to_state`, default the
  next), paying each state's materials from `from_id` (default the player) as a player's construction does. Dry run
  by default; `confirm` to build. A damaged or broken structure is refused, as the game refuses it; tools a state uses
  are listed, not needed. `free` (creative only) takes no materials.
- **Build states are reported.** `describe_device` and `thing_health` (one thing by `reference_id`) give
  `build_state {current, last, complete, next}`, `next` naming what one more state takes. `find_things` gives
  `build_state {current, last, complete}` for a structure short of its last state.
- **`connections` gives colours**: the one-thing form, network members and box-form pieces report
  `color {index, name, is_default}` as `paint` reads it.
- **`connections` `summarize`**: the network form counts its members by prefab (and by colour), and lists its devices
  and the members with an open end (up to `limit`, default 10) in one reply, without paging pieces.
- `connections`' network form gives 30 members per page by default (40 before), to make room for the colours.

## 1.21.2

- **`find_things` gives a thing's colour**: a paintable thing reports `color {index, name, is_default}` as `paint`
  reads it (a state-coloured thing, such as an LED display, its state colour).
- **Run reports count devices one way.** `networks_after` `device_count` counts each device once, as
  `networks_before` does; the new `port_count` counts the device ports (a device on a cable network by its power and
  its data port counts twice). Before, `networks_after` counted ports under `device_count`, so a one-piece join read
  as dozens of new devices.
- **`plan_*_route` names only the door keep-out end cells on or beside the route**, not those of a target network's
  far ends.
- The shaping help gives an example of a path through a nested list (`rocket_status` `fields
  ["rockets.fuel.total_mol"]`).

## 1.21.1

- **A network id given to a logic tool** (`read_logic_many` with a pipe network's id, say) is refused naming it as a
  network, with where to read it instead (`atmosphere_contents` for a pipe network's gas, `connections` for its
  members).
- **`rocket_status` lists every pipe network on the rocket** in `pipe_networks`: engine lines and the rest, such as a
  tanker's cargo or socket line, with volume, moles, pressure, temperature and each gas, and `feeds` naming the engine
  inputs that draw from it.

## 1.21.0

- **`remove_structure` `gas_to` keeps a device's gas.** The game deletes a device's own gas when it is deconstructed
  (a Medium Convection Radiator's, say). `gas_to: "connected"` hands it to the first of the device's pipe networks
  the job leaves standing that can take it (liquid only into a liquid network, never past its weakest pipe's
  rating); `gas_to` with a pipe network id, or a pipe on one, names the network. The dry run warns
  `gas_handed_over` with the network and the pressure after, or refuses `gas_to_refused` with the reason; the job
  moves the gas just before the device goes and its gas check expects it there.
- **Split warnings in short.** `remove_structure` gives one `would_split` warning per device naming every port it
  cuts, not one per port; `verbose: true`, on a dry run too, gives each port in full.
- **Refunds name their container.** A refund to a `container` target gives `target_id` and `target_name`, in the
  dry run's `refund_plan` and in the job's refunded entries.
- The 200 KB cap on the whole tool list is lifted for now; the size is still reported (descriptions keep their cap).

## 1.20.0

- **`rocket_forecast` names a missing battery**: a rocket with no battery stalls with "Engine unpowered: no battery"
  (it used the burn wording), and a `battery_j` or `battery_percent` what-if on such a rocket warns that it changes
  nothing.
- **`rocket_mining_options` says why `collectable_only` kept nothing**: no site, nothing on board that mines, or each
  site's kind and the machines' own reasons.
- **`container_contents` filters**: `prefab_contains` and `name_contains` keep the slots holding a match at any
  depth. Its help shows the field paths through nested slots (`slots.occupant.prefab_name`,
  `occupant.slots.occupant.prefab_name`).

## 1.19.1

- **`describe_prefab` reports a rocket engine's numbers**: `engine` with the thrust, exhaust velocity, specific
  impulse and fuel flow the game fills in when it loads (the prefab file holds 0), efficiency, mass and chamber
  volume, read from the live prefab, plus its feed (`pumped_gas`, `pressure_fed_gas`, `pumped_liquid`,
  `pressure_fed_liquid`), each input's role and pipe rating, and the feed's limits per tick.

## 1.19.0

- **`from_id` takes a list.** The place, upgrade, clean and replace tools (and the route planners, which pass it on)
  take up to 8 things, tried in order for each material: a fuselage piece pays its kit from the rocket parts locker
  and its steel from the materials locker in one placement. The dry run's materials give `paid_by` (each thing, what
  it pays and what it holds) when more than one thing is listed. The first thing stands for the source where one
  thing is meant (refunds to `source`, `undo_job`). The remove tools keep one `from_id`.
- Shortage refusals name every thing that was searched.

## 1.18.1

- **`output_file` with a path** is refused naming where the file goes: the output folder
  (`%LOCALAPPDATA%\StationGodMCP\output` unless the server runs with `--output-dir` or `STATIONGODMCP_OUTPUT_DIR`).
- **A prefab no kit builds** (`describe_prefab`, `place_structure`, the replace tools) names the buildable prefabs
  whose name holds it: `StructurePipeOneWayValve` points to `StructurePipeOneWayValveLever`.

## 1.18.0

Fixes for tools that confused agents working on a fuel plant.

- **Burst pipes can be replaced in place.** `upgrade_pipes` `to: "repair"` swaps each burst pipe for a new piece of
  its own kit, joined to the network before the burst piece leaves, so a burst pipe that is the only pipe of its
  network keeps the contents. Upgrades and clean-ups no longer refuse burst pieces (`burst_pipe` is gone).
- **`thing_health` says why a pipe burst**: `damage_record` lists every cause the game recorded (pressure, liquid,
  solid). `pipe_burst` reads pressure for any burst pipe, whatever the cause.
- **Swap jobs answer briefly.** A confirmed `upgrade_*`, `clean_*` or `replace_*` run answers `preflight_summary`
  instead of the whole preflight, and polls leave out the preflight and the final check (kept for a refused job),
  as the place and remove tools do; `verbose: true` gives both.
- **`connections` over a box**: `min` and `max` alone list every cable, pipe and chute piece with an open end in the
  box, across all networks, each with its `network_id` (25 a page).
- **`set_ic_source` counts lines as the in-game editor does**: a trailing line end adds no line, so a 128-line file
  ending in a newline no longer warns `over_editor_lines`.
- The `fields` argument's description says what it keeps without restricting it to list entries.

## 1.17.0

Shaping that works on every reply, and smaller replies where agents found them heavy.

- **`fields` shapes single-object replies.** A single name that is a top-level key keeps it whole (`looking_at`
  `fields ["target"]`); a path keeps part of it (`target.reference_id`). Every other top-level object is shaped like a
  list entry, so `looking_at fields ["reference_id", "display_name"]` keeps those keys of `target` and `player`.
  Numbers, strings, booleans and nulls at the top stay (counts, paging); a top-level list or object that had something
  and kept none of it is left out; an empty list stays.
- **A bare `omit` name reaches one level down**: `looking_at omit ["body"]` leaves out `target.body`, as a bare
  `fields` name does; paths still read from the top.
- **A list named by a single name keeps whole entries**: `describe_prefab fields ["ports"]` gives the ports, not
  empty objects.
- **`fields_unmatched` comes with `fields_valid`**: the keys the reply had, sorted, so a wrong name (`label` for
  `custom_name`) shows the right one. Each tool that takes `fields` names its main reply keys in `tool_info`
  (`reply_keys`).
- **Empty pins left out.** `get_ic_status` and `set_ic_pins` list only pins with a device or an alias,
  `resolve_ic_selectors` only pins with a device; each pin keeps its name.
- **`grid_survey`**: a piece filling more than one small cell gives `cell_count` and `cell_box` instead of every cell
  (an in-line tank listed 392); `include_piece_cells` lists them. New `occupied_only`: only cells holding a frame, a
  face structure or a small-grid thing, so a large sparse box takes fewer pages.
- **`find_things`**: `min` and `max` keep things standing in a box; a rocket's part reports `rocket_state`, so a
  position read while the rocket flies is not mistaken for where it parks.
- **`place_structure`** with `placements` says to give per-thing arguments such as `label` in each placement, in the
  help and in the refusal.

## 1.16.0

Chute networks get a clean-up tool. 95 tools (94 plus tool_info).

- **New `clean_chutes`.** Finds the chute pieces that serve no path and removes them, by the item flow: a piece stays
  only when an item can reach it from a source (a device port that pushes items out, a two-way umbilical port, a
  piece an item rides in) and go on from it to a consumer (a device port that takes items in). An open end is no
  consumer. Each removal says why: `orphan`, `no_consumer` or `no_source`. Select a network (`network_id`), pieces
  (`reference_ids`) or every chute in a box (`min`, `max`); the whole networks are judged, only the selection changes.
- **Junctions, overflows and splitters** on a path that are left with one way in and one way out become the straight
  or corner with those ends in the same run (Kit (Chute), same paint and owner). The run never opens an end items
  would fall out of: a dead piece that something staying would push items into stays (`would_drop_items`).
- **Items riding in chutes** are never lost: a piece holding an item is neither removed nor replaced. `riding: "skip"`
  (default) leaves it and what the item moves into; `riding: "refuse"` refuses the run (`items_riding`). The report
  lists them in `riding` with what each carries. `keep_ids` spares pieces.
- Dry run by default, then the usual confirmed job, polling, `refund_to` and report. Chute networks take new ids after
  a removal, so the check after a chute run compares the links around every change rather than device network ids.
- Upgrade and clean reports carry `riding` and `riding_count` (clean_chutes only) and each clean_chutes removal its
  `why`.
- A removed chute stays in its network until it is destroyed, as a player's deconstruction leaves it, so neighbouring
  chutes removed in one run never leave a link to a removed piece (the 1.14.1 fix, applied to the clean tools).
- The upgrade, clean, place and remove tools no longer read arguments they do not take (`to` on clean_cables and
  clean_pipes, `acknowledge_gas_lost` on the cable and chute tools, `min`/`max` outside clean_chutes); the game's log
  no longer warns that their catalogue entries leave them out.

## 1.15.0

Short tool descriptions, long help on demand. 94 tools (93 plus tool_info).

- **Tool descriptions are short.** Each tool's description is two or three lines (what it does, the arguments that
  matter, its safety flags: cheat, dry run by default) ending with `More: tool_info {tool: "<name>"}`, and every
  argument has a one-line description. The tool list an agent loads is about 196 KB, down from about 501 KB; the
  descriptions alone are about 20 KB, down from 247 KB. Version history and code internals left the text; every
  rule the tools follow is still documented.
- **New `tool_info`.** The long help in three levels, each reply under 1.5 KB: `{}` lists the shared topics
  (positions, turns, refunds, paging, shaping, truncation, cheats, jobs, gateways, player, networks, errors);
  `{tool}` a tool's text and topics; `{tool, topic}` or `{topic}` one topic and its subtopics;
  `{tool, topic, subtopic}` the detail. The MCP server answers it from the catalogue, with or without the game.
- **Explainer errors.** Every error carries `see` `{tool, topic, subtopic}`: the `tool_info` node that explains its
  code. The catalogue gives every code a plain message saying what went wrong and what to do. A direct client that
  sends `set_ic_source`'s `source_file` (read only by the MCP server) is told to send `source` itself.
- **The build enforces the text.** A lint in the test suite holds every description, argument, help topic and error
  message to the catalogue's text rubric (docs/architecture/catalogue.md, *Help and the text rubric*): lengths, node
  sizes, no versions, history, dates, code internals, names, URLs or em dashes, every argument described, every
  pointer resolving, every error code with a message and a `see`, and a cap on the tool list's size. `build.ps1` runs
  the tests and fails on any of it.
- **Plain JSON escaping in MCP replies.** The MCP server writes quotes and apostrophes inside strings plainly instead
  of as six-character escapes, so every reply's text copy is smaller. The content is the same.
- Error messages no longer cite game source files or internal method names (`not_paintable`, `manned_target`,
  `command_not_ready`).
- The server's instructions are short and point at `tool_info`.

## 1.14.1

2026-10-03. Fixes to chute removal and safety checks on item moves and material use.

- **Removing chute pieces that touch each other no longer leaves a broken link.** `remove_structure`, `remove_chutes`,
  `place_chutes` with `remove_ids` and `clean_chutes` took each chute piece out of its network before removing it.
  When two removed pieces touched, the game's own chute clean-up then failed (a `Chute.OnDestroy` error in the
  console). The removed piece stayed in its grid cell, and the chute beside it kept a link to it, so later edits
  there were refused with `connectivity_model_mismatch`. Chutes are now removed the way a player takes them down. A
  link left by an earlier removal clears when the world is saved and loaded again.
- **`move_item` never replaces what a slot holds.** As before, it joins only a stack of the same item with room for
  the whole stack, or takes an empty slot. It now also checks the slot again just before the move, and refuses if
  anything changed (`slot_occupied`). `to_slot: "auto"` now leaves an Ingot Vault's display slots alone when it looks
  for a stack to join, as it already did for empty slots (the vault drops what is in them when it redraws its store).
  If the game fails to put part of a split stack into the slot, that part goes back onto the stack it came from,
  instead of being left in the world.
- **Building takes exactly what it needs.** Every builder (`place_structure`, the place, replace, upgrade and clean
  tools) takes exactly the quantity each build state needs, splitting the last stack. If a stack ever loses more than
  its share, the build stops with an error naming that stack.

## 1.14.0

2026-10-03. Small default replies everywhere; fixes found on a dedicated server. 93 tools.

- **Every tool's default reply stays under 8 KB on a large base.** A test now holds every tool to it, measured on a
  large world (a 1,257-member cable network, a 60 KB Lua chip, 150 devices, 6,000 things), so a heavy default cannot
  come back unnoticed. Changed defaults, each still lifted by the tool's own argument: pages of `find_things` (8),
  `find_items` (10), `list_containers` (12), `outer_frames` (20), `thing_health` scans and networks (8), `connections`
  members (40), `item_totals` (12 types, 1 holder), `lint_layout` (25), `read_console` (40 lines),
  `rocket_flight_log` (12 rows), `network_snapshot` (2 devices), `grid_survey` (8 cells); run reports list 5 cells,
  upgrade and clean reports 5 pieces per list (their networks give `device_count`, the devices only in a
  job's verification), replace reports 5; `rooms` lists devices only with `include_devices`;
  `plants` lists every plant in short unless `verbose` or one plant is asked for.
- **Every reply says what it held back.** A reply ends with `truncated`: per list it carries only part of, the list,
  how many it returned, how many there are, and the exact argument that gets the rest (`limit`, `offset`,
  `holders_limit`, `max_devices`, `stack_count`, `log_lines`, `list_limits` ... with its maximum); `at_least: true`
  where the total is a lower bound; `[]` when nothing was held back. `fields` and `omit` never remove it, and an
  `output_file` pointer carries it. It replaces `shape_truncated`.
- **Long lists are cut to their first entries by default** where a tool has no page of its own (`list_devices`,
  `consumables`, `feed_paths`, `rooms`, `water_sources`, `inspect_slots`, `mod_info`, `resolve_ic_selectors`,
  `ignition_risk`, `trader_inventory`, `rocket_mining_options`, a survey page's pieces and devices, an upgrade
  report's devices). Each cut list is named in `truncated` with its full length; the new `list_limits`
  argument (`{"devices": 100}`) keeps more.
- **Fixed explanations left the replies.** The notes of eight read tools, `how_to_get` in every machine-stock entry,
  the fixed reminders of `highlight` and `show_preview`, `describe_device`'s note and the four range numbers of
  every gene are in the tool descriptions instead; report notes (`place_structure`, `remove_structure`, upgrade,
  clean and replace tools) and gene meanings come with `include_notes: true`. A `place_structure` report that is not
  ready answers its verdict without the layout previews (`verbose: true` keeps them). A brief job poll counts the
  placed pieces instead of naming each, and a chute network's riding items are listed only with
  `include_network_devices`.
- **`fields` reaches nested keys; new `omit`.** A dotted name in `fields` is also read from each list entry, through
  nested objects and lists at any depth (`inspect_slots` `occupant.prefab_name`, `find_items`
  `held_in.reference_id`). `omit` leaves keys out wherever a path from the top of the reply reaches them, top-level
  keys included (`get_ic_status` `omit: ["lua.log"]`, `connections` `omit: ["members.position"]`); an unused path comes
  back in `omit_unmatched`. A tool whose reply stays small now refuses `fields`, `omit`, `list_limits` and `output_file`
  instead of taking them silently; `paint` (up to 256 results) takes them.
- **Chips.** `get_ic_status` leaves the source out unless `include_source: true` (was in by default), and a Lua chip's
  `runtime` (IC10 registers and stack) is null. `set_ic_source` takes `source_file`, an absolute path on the machine
  the MCP server runs on, so a 60 KB Lua source never passes through the agent, and echoes the source back only with
  `include_source: true`.
- **`connections`: an area filter** on a network's members: `min` and `max` (a box) or `near` with `radius_m`.
- **`atmosphere_contents` on a pipe-mounted device** (a Pipe Analyzer, a gauge) reads the pipe network it sits on, as
  the game does (source `mounted_pipe_network`), instead of answering `no_atmosphere`.
- **Console on a dedicated server.** `run_console_command` captures what a command prints there (the lines the game
  writes to the server's console window), and `read_console` reads the last 500. `thing spawn <prefab> <amount>`
  spawns `amount` full stacks, not that many items; the description says so.
- **Logic Rocket Uplink.** `describe_device` on an uplink shows the downlink it follows, that downlink's rocket,
  whether the link is live and the downlinks it may follow; new `set_uplink` points it at one of those, as a
  screwdriver would.

## 1.13.0

2026-10-03. Every rocket design. 92 tools.

- **All six engines are flown.** `rocket_forecast` no longer refuses anything but the Pumped Gas Engine. Each engine
  draws its fuel by its own law from the game's code: the Pumped Gas Engine 18 mol a tick whatever the pressure; the
  Pressure Fed Gas Engine and its heavy version moles from each of its two inputs by that input's gas pressure, so the
  draw and the thrust sag as the tanks drain; the Pumped Liquid Engine 0.55 L of liquid a tick shared between its two
  inputs by its Setting (liquid hydrazine alone at Setting 100); the Pressure Fed Liquid Engine and its heavy version
  0.04 to 0.8 (1.5) L by the gas pressure over the liquid, plus some of that gas, its second input a heat exchanger.
  Thrust is the game's own combustion of what each tick draws, so a fuel-to-oxidiser ratio that drifts counts. A
  mod's engine is refused (`engine_not_modelled`); an engine missing an input it needs is refused (`no_fuel_line`).
- **Gas and liquid lines.** Fuel lines are both engine inputs; pipes and tanks hold gas and liquid, liquid takes its
  room from the gas, and tanks share both with the pipe by volume every tick.
- **Stops in space.** `deploy_payload` (the payloads' mass leaves at the planet's orbit), `transfer_mol` and
  `transfer_with` (another rocket's matching gas or liquid sockets even out with this rocket's by volume, as the
  Transfer action does), `transfer_battery_j`; what-if `payload_kg`. `return_to` and `to` take any launch mount,
  ground or orbital, and `pad` means this rocket's own pad when there are several. A crewed rocket may only target
  launch mounts (refused `manned_target`).
- **New `rocket_mining_options`.** The rocket's miners and their drill heads (speed, ore and ice factors, wear, power),
  gas collectors, scanners and their heads, holds and tanks, and for the destination's sites or every charted site
  what that loadout collects: units per cycle and per hour, cargo slots per hour, cycles until the site and the head
  run out, and the reason when it gets nothing (an ice head at an ore site gives 0 ore while each cycle still shrinks
  the site and wears the head; miners skip gas; a collector gets only gas). `rocket_forecast` reports `mining` for the
  destination, warns when the loadout collects nothing there, and with `mine` fills the cargo slots the stop yields.
- **`rocket_status`.** Engines with their feed law and inputs; fuel lines with liquid, pipe gas pressure and which
  engine inputs draw from them; `landing_at_pad`, the check the game makes at the pad the rocket is heading for (1
  m/s² at an Orbital Launch Mount); payload mass; `collects`; `manned`; burn time from the engines' own feeds.
  `compact` leaves out the long lists, `parts` lists every part's position and turn from the engine mount with what
  sits in its slots, and the thrust explanation is said once per reply (`explanations`) instead of once per rocket.

## 1.12.1

2026-10-03. 91 tools.

- **Fix: views of a player who rejoined their character.** On a dedicated server the views a player's StationGod
  sends were dropped when that player had rejoined an existing character (a loaded save, a reconnect): the server
  looked the player up through the game's own link from the client to its human, which the game sets only when a
  human changes hands. The server now takes that player's connected, living human from the world when the link is
  missing, so `looking_at`, the `crosshair`, `highlight`, `show_preview` and the other camera tools answer for them
  instead of refusing `no_view`. The log says once per connection when a player's views match no human, and once per
  player when their first view is kept.

## 1.12.0

2026-10-03. The player's view on a dedicated server. 91 tools.

- **Camera tools on a dedicated server.** A player whose game runs StationGod now shares where they look with the
  server: the cursor's ray, the thing and button under their crosshair and the first surface the ray hits, read on
  their own game exactly as the game's cursor reads them. So `looking_at`, `place_structure` at the `crosshair`,
  `on_face_i_look_at`, the `player` frame and `out_of_face`, `find_spot` near the crosshair or `looking`, and
  `wall_map` `looking` answer for that player as they do in single player. `highlight` and `show_preview` are drawn by
  that player's game, on their screen; the reply's `drawn_on` names them and `renderer` is `remote`. Replies that read
  the view say which one: `view` {`source` `local` or `remote`, `age_s`} (in `looking_at` inside its `view`, in
  `place_structure` in each placement's `resolved`).
- **StationGod stays optional on players' games.** A player without it, or with another version, joins as before. The
  server announces its StationGod in the join data; a player's game sends its view only to a server that speaks the
  same view protocol, and the server draws only on a game it has a view from, so nothing is sent to a game that cannot
  read it. Without a view the camera tools refuse the new `no_view`, saying why (no player, no camera yet, no
  StationGod on the player's game, or one speaking another protocol). A view the player has since walked away from
  (more than 0.3 m, or older than 5 s once they moved) is refused `view_stale`; age alone never makes a view stale.
  `no_camera` is gone.
- **New setting `[Multiplayer] ShareViews`** (default `true`). StationGod's messages go through StationeersLaunchPad's
  networking, and a game that uses it expects it on the other side of a join; on a server where no other mod uses it,
  `false` lets in players whose game runs no such mod.

## 1.11.0

2026-10-03. The player on a dedicated server; protocol version 2 only. 91 tools.

- **The player on a dedicated server.** Everything that means "the player" now finds one on a dedicated server: the
  local player when the game has one (single player and a hosted game behave exactly as before), else the one
  connected, living player in the world. That covers `player_vitals`, `container_contents` `"player"`, the
  `local_player` key and `near_player_m` of `find_things`, `find_items`, `item_totals`, `list_containers`,
  `outer_frames`, `thing_health` and the other distance-sorted tools, `rooms`' player room, `ignition_risk`, the
  default `from_id` of the build, removal, upgrade, replace and clean tools, `vault_withdraw`'s default `to_id`, the
  trader tools' default card and holder, and the player as a placement point or facing (`relative_to`, `near`,
  `orient`, `toward_player`; the `player` frame follows the camera, so on a dedicated server pass `frame: world`).
  With no player connected, or several, those calls still refuse `no_local_player`, and the message now says which
  (none connected, or how many and their names). The camera and screen tools (`looking_at`, `crosshair`,
  `on_face_i_look_at`, the `player` frame, `highlight`, `show_preview`) stay the local player's: a remote player's
  camera is not on the server.
- **Update the mod and the sidecar together.** The old protocol (one request line, one reply line) is gone: every
  connection now starts with a `hello`, and anything else as the first line (after the shared secret over TCP) is
  answered `protocol_error` and closed. A sidecar or script from before this version cannot talk to this mod, and this
  sidecar cannot talk to an older mod. `[Server] Protocol2` and `[Server] OverlappedPipes` are gone, and so is the
  synchronous pipe: off Windows only TCP serves. The Python library's `protocol` option is gone.
- **The method catalogue (new).** Every tool's description, argument schema, class (read, write or cheat), cost
  class and reply keys now live in one file, `catalogue.json`, built from `catalogue/` and embedded in both the mod and
  the sidecar.
  The sidecar's tool list comes from it, and so do the argument names the mod accepts from pipe clients (it replaces
  `tool-arguments.json`). Tools, descriptions and argument names are unchanged; tool schemas now also carry the
  integer bounds the mod already enforced (`minimum`, `maximum`), and the tool list is in name order.
- **Shaping in the mod.** `fields` is now applied by the mod while it writes the reply, so the keys left out are
  never formatted or sent, through the sidecar and for pipe clients alike. Dotted paths reach inside a list's entries
  (`things.position.x`, `results.logic.Temperature`). Pipe clients send it as a `shape` object beside `params`, with
  `limit` (keep the first entries of a list, `truncated` says how many there were) and `max_bytes`
  (`reply_too_large` with the sizes instead of a larger reply); the reply then carries `"shaped": true`. Every
  `fields` value that worked before gives the same result; a selector that is not a name is listed in
  `fields_unmatched`, as an unknown name is.
- **`fields` saves the game's work too.** A key that costs the game real work is not worked out at all when `fields`
  leaves it out; the reply is the same as before. The first is `thing_health`'s `networks` in a scan, a network's
  pieces and a list of ids (`fields: ["reference_id", "damage_ratio"]` no longer walks every structure's ends). The
  catalogue lists these keys per method (`x-costly`).
- **The pipe reads and writes at once.** Each pipe connection now has its own reader and writer on an overlapped pipe,
  up to `[Server] MaxPipeConnections` connections (32 by default, was 4); a client past the limit waits until one
  closes. Requests answer exactly as before. A request the game has started is now always answered with its result,
  even when it finishes after 30 seconds; one not started within 30 seconds is still answered `game_timeout` and never
  runs.
- **Protocol version 2 on the pipe (new).** A client starts with a `hello` and gets a `welcome` with
  its connection id, the server's identity and world (`instance_id`, a `world.id` new on every world load), the
  catalogue's hash and the limits; then `call` messages by id, up to 16 in flight per connection, answered in any
  order (`reply` with `shaped`, `elapsed_ms`, `queue_ms`, `frame`), `cancel`, `deadline_ms`, a `ping` after 30 s of
  silence, `world_changed`, and `goodbye`. A call that changes the world waits for the connection's earlier calls,
  and later calls wait for it. The protocol method `catalogue` answers the whole catalogue. Calls are taken from each
  connection in turn. `mod_info` `runtime.connections` lists the open connections. The protocol is in
  `docs/architecture/protocol.md`.
- **Every call is checked in full.** Before a call is queued, its arguments are checked against the
  method's catalogue entry: names at every depth, types, ranges, enums, patterns and required arguments. A refusal is
  `invalid_argument` with `data.problems`, each `{path, problem}` (`limit`, `items[0].logic`). A `shape` the mod
  cannot use (not an object, an unknown key, a selector that is not a name, more than 256 selectors, a `limit` on a
  key that is not one of the reply's lists, values out of range) is `invalid_shape`. `[Server] StrictArguments =
  false` checks top-level argument names only.
- **Protocol 2 over TCP.** A TCP client still sends the shared `[Remote MCP] Secret` first; after it the connection
  talks exactly as over the pipe, `hello` first. At most
  `[Server] MaxTcpConnections` (8) TCP connections at once, counted apart from the pipe's; the log records each TCP
  sign-in with its address.
- **`mod_info` `runtime.catalogue_drift` (new).** Argument names a tool's code read that its catalogue entry does not
  declare, per method; it should stay empty.
- **Python client library (new).** `clients/python` (`stationgod`, Python 3.12): connect to the pipe or TCP, call any
  method by its catalogue name with `fields`, `limit` and `output_file`, page through paged methods, run several calls
  at once, reconnect, and subscribe; it sends the shared secret over TCP.
- **The sidecar runs on a C# client library.** One connection to the game, kept open, with the agent's calls sent over
  it as they come; the tool list comes from the game's catalogue, and the agent is told when it changes. A reply over
  200 KB without `output_file` goes to a file on its own (`auto_output_file: true`; `--inline-limit-kb`). New option
  `--client` names the sidecar in `hello`. A call that never reached the game, or a read whose connection broke, is
  sent again once; a write that may have run is not.
- **Fair sharing of the game's frame.** Calls are sorted into a light and a heavy lane by what the method's recent
  calls cost per item (surveys, plans and building jobs are always heavy). Each frame runs light calls with clients
  taking turns, then at most one heavy call; a heavy call passed over 10 frames runs even over budget. New
  `[Performance]` settings `SubscriptionBudgetMs` (1.5), `HeavyThresholdMs` (1.0) and `HeavyMaxWaitFrames` (10).
- **Subscriptions (new, protocol 2).** `subscribe` with `read_devices`' `items`, `include` and `gateway_id` and an
  `interval_s` in game seconds (0.5 to 3600, 1 by default) answers the first reading, then pushes an `update` event
  only when a value other than the clock changed, with a `seq` that never skips; a client that falls behind gets the
  newest reading, not a backlog. Topic `world` pushes `world_changed` and `game_state`. A new world ends devices
  subscriptions (`subscription_ended`). Limits: one `read_devices` call's bounds per subscription, 64 subscriptions and
  8,192 values per connection, and a sampling load within the frame's subscription share; past them `subscribe` is
  refused `subscription_limit` and the client polls. `unsubscribe` ends one (`unknown_subscription` for an id the
  connection does not hold). welcome lists the `subscriptions` feature and the limits.
- **`sample_logic` runs in the game.** It keeps its arguments, limits and reply, and now takes each sample in the
  first frame it is due, on the real clock, instead of one round trip per sample; the call answers when its last
  sample is taken. Every wait for it, in the mod and the clients, grows by its `duration_seconds`.

## 1.10.0

2026-10-01. Performance, part 2: one read per tick. 91 tools.

- **Lint: floating in-line tanks.** `floating_run` now also checks in-line tanks (the small and big tanks that sit in a
  pipe run), which the game lets stand in air; it warns when one has a cell on no frame and no wall plane.

- **`read_devices` (new).** A control loop's whole read in one call, every item read in the same frame. Up to 128
  items, each a `reference_id` with any of: `logic` (logic types, read as `read_logic`), `slots` (`{index, logic}`, slot
  logic as a chip's `ls`; without `logic` every type the slot reads, by `inspect_slots`' names), `atmosphere` (compact:
  `{}` the id's own, `{of: "internal"}`, or `{port: n}` the pipe network at a device port, which follows rebuilds) and
  `reagents: true`; `include: ["clock"]` adds the game clock. Values are keyed by the string sent (`"280"` stays
  `"280"`). An id that names nothing fails its item; a part that cannot be read fails in the item's `errors`; a logic
  type that does not read fails in `logic_errors`, with the single tools' codes and messages. At most 1,024 values;
  unknown keys inside items are refused. It replaces a card's `read_logic_many`, one `inspect_slots` per slot, one
  `atmosphere_contents` per pipe line (and the `connections` call to find it), `reagents` and `game_clock`.
- **`thing_health` `network_id` (new form).** Every piece of one pipe, cable or chute network (`kind`, default pipe),
  worst first, paged; `damaged_only: true` lists only damaged and broken ones. Replaces listing a line's members and
  reading them 256 ids at a time.
- `tools/read_devices_equivalence.py`: a read-only check that `read_devices` answers what the single tools answer for
  the same ids.

## 1.9.1

2026-10-01. Performance, part 1: measure what the mod costs the game, and tidy what it leaves behind. 90 tools.

- **`mod_info` `runtime` (new).** What the mod has cost the game since it loaded. Per method called, most main-thread
  time first: the tool's main-thread time (`handler_ms`), the time to serialise its reply (`serialize_ms`, counted
  nowhere before), the wait for the main thread (`queue_wait_ms`) and the reply size (`reply_bytes`), each as total,
  mean and max. Per frame: requests answered and the time spent on them (`frames`), frames the request budget left
  work for the next one (`budget_stops`) and requests never reached before `game_timeout` (`expired`). The garbage
  collector's count and the Mono heap (`memory`), `uptime_s` and `world_epoch`. The counters are thread-safe now.
  `methods` is unchanged: its `mean_ms` and `max_ms` stay the tool's own time, without serialisation.
- **Request budget (new setting `[Performance] RequestBudgetMs`, default 4 ms, 0 = unlimited).** A frame stops
  answering requests once they have taken this long; the rest are answered the next frame, in order. The first request
  of every frame always runs. While a job holds the game tick the budget is at most 2 ms, so requests do not stretch the
  job's pause.
- **A new world forgets the last one.** Leaving a world (loading a save, starting a new game, going to the menu)
  clears everything the mod held about it: chips paused with `control_ic_execution` run again; finished and queued
  jobs are forgotten (`job_not_found`), with their `undo_job` snapshots and the gas hold; print provenance, rocket
  flight logs, queued `move_gas` moves and planet removals, the last blueprint paste, highlights and previews go.
  Reference ids repeat across loads of a save, so these could attach to the wrong things.
- **Fix: gas work that overran its 10 s limit.** A job settles and reads pipe gas on a pool thread while the main
  thread waits up to 10 s. Past that the job failed and let the game tick go while the work went on changing pipe
  atmospheres. Now, until that work ends, no job step, queued job or other gas work runs and the tick stays held;
  once it ends its error (if any) is logged, the tick is let go, and pipe jobs are held (`gas_check_failed`: the
  job's pipe contents were never checked) until a run acknowledges it (`acknowledge_gas_lost`) or the world is left.
  A run started meanwhile is queued with `wait: true`, else refused `tick_held`.
- **Less garbage per read.** Logic type, slot type, slot class and gas names are looked up once and remembered, gas
  display names are cleaned of rich text once, and replies are serialised by one shared serializer: the reply text is
  byte for byte the same.
- **Highlights cost nothing while idle.** Drawing allocates nothing per frame (each mark keeps its meshes, one batch
  buffer is reused) and the label overlay is switched off while no highlight is shown. A highlighted thing rebuilt to
  another build state meanwhile is drawn with the meshes it had when its highlight started.
- **Workshop change note.** The About.xml `ChangeLog` now covers every version since 1.0.0 (nothing has been published
  to the Workshop yet), one or a few lines each; the details stay here. A test keeps it under 8,000 characters and
  complete.

## 1.9.0

2026-10-01. Large replies to a file, slimmer defaults. 90 tools.

- **`output_file` and `fields` (new, sidecar).** Every tool that can answer a lot (all but 16 small ones) takes two
  arguments the sidecar answers itself, never sent to the game. `output_file: true` (or a plain file name) writes the
  whole reply as indented JSON to `%LOCALAPPDATA%\StationGodMCP\output` (or `--output-dir` /
  `STATIONGODMCP_OUTPUT_DIR`) and answers a pointer `{output_file, bytes, tool, counts, summary, in_file_only}`;
  files older than 7 days or beyond the newest 200 are deleted. `fields: [...]` keeps only the named keys in each
  entry of the reply's top-level lists; a name no entry has is listed in `fields_unmatched`. A failed write answers the
  reply inline with `output_file_error`.
- **`find_things` `location`** (`ground`, `player`, `stored`, `built`, `world`), as each thing reports it: 270 dirty
  ores came back as 112 KB with every built and stored thing's details.
- **`connections` filters.** On a network, `prefab_contains` and `open_ends_only` (members with an end of the network's
  kind with nothing attached; each lists `open_ends`) apply before paging. A chute network of plain straights was 32 KB.
- **Changed default: confirmed runs are brief.** A confirmed `place_*`, `remove_*`, `place_structure` or
  `remove_structure` run answers `job_id`, `status` and `preflight_summary` (`placed`, `changed`, `removed`, warning
  codes) instead of repeating the whole dry run (6 to 10 KB). `verbose: true` with the confirmed run gives it back; a
  dry run refuses `verbose`.
- **Changed default: network devices are counts.** In the run reports (`place_*`, `remove_*`, `plan_*_route`,
  `plan_removal`) `networks_before` and `networks_after` give `device_count` and leave each device list out (about
  10 KB on a big network); `include_network_devices: true` lists them.
- **Pipe clients are held to the argument names.** The mod refuses an argument a tool does not take
  (`invalid_argument`, naming the nearest one and every one it takes) for scripts that use its pipe directly, as the
  sidecar already did for MCP clients: `find_things {prefab: ...}` answered 277 KB of everything. The names come from
  the sidecar's schemas (`tool-arguments.json`, embedded in the DLL; a test keeps it current). Suggestions also find
  the name one word longer (`prefab` -> `prefab_contains`).
- **Rocket combustion rate.** `rocket_status` and `rocket_forecast` burn the fuel copy at Terraforming Reloaded's rate
  (`TerraformingReloaded.Patching.Rockets.CombustionRate()`, its per-world `RocketsBurnCompletely` option) when that mod
  is loaded, else at the game's 0.96, read by reflection; `combustion {rate, source, note}` says which.

## 1.8.0

2026-10-01. Rocket forecasting. 90 tools.

- **`rocket_status` (new).** Every rocket as the game holds it: state, node and target with their map codes, the hops
  left as the game's pathfinder will fly them, mass by part, fuel lines and tanks, engines, thrust, the auto-land
  confidence the Rocket Control screen shows, cargo slots, battery and per-device power, burn time. It sets the
  thrust the landing check assumes against the full-throttle thrust the fuel gives now, measured with the game's own
  combustion on a copy, and flags a check that is optimistic. `checks` compares the forecast's formulas with the
  game's own numbers on the live rocket.
- **`rocket_forecast` (new).** Flies a copy of the rocket by the game's rules, tick by tick: launch, space hops,
  re-entry and its confidence check, the landing autopilot, touchdown; fuel drawn and tanks refilling the pipe, the
  recorded thrust peak, power paid every tick. Per leg: Δv, time, burn, fuel, tank pressure, mass, battery, thrust,
  and the landing's confidence, lowest stop altitude and touchdown speed. Landing limits (heaviest landing, fuel range,
  survivable thrust loss, mass at a confidence floor), the landing at every re-entry profile, the least fuel for the
  whole plan, and anything in the landing column. A stop at a node (time, mining power, cargo) and the way home. What-ifs
  for fuel amount, temperature and mix, thrust, throttle, cargo, battery and load.
- **`rocket_flight_log` (new).** A recorder ticked by the mod: one sample per interval of game time into a bounded
  ring, optionally a CSV beside the save; read as a summary, state and target changes, and pages of rows.

## 1.7.0

2026-09-30. Smaller replies, controls that face the room, highlighting through walls, deep-miner spots, lint rules as
data. 87 tools.

- **`grid_survey` filters.** A survey of a 6 x 4 x 4 m box ran to 63 KB. `sections` (any of `cells`, `pieces`,
  `devices`, `networks`, `network_visibility`, `doors`) keeps only the parts named, the others left out of the reply;
  `network_ids` (a network id, or any cable, pipe or chute piece on it) keeps only the pieces on those networks, the
  devices with a port on one of them, and those networks; `compact: true` leaves out each cell's two 64-character
  strings (`small`, `support`) and the legend. Without them the reply is unchanged.
- **`get_ic_status` without the source.** `include_source: false` answers `source` null while `source_length` still
  gives its length, for polling a chip's log or state without a long Lua program in every reply. Default true.
- **`item_totals` holders.** `holders_limit` sets how many holders each item type lists (default 5, as before; 0 leaves
  `top_holders` out).
- **Changed default: job polls are brief.** Polling a `place_structure`, `remove_structure`, `place_*` or `remove_*`
  job with `job_id` answers its status and what it did (pieces, materials, verification, gas check, error) with
  `preflight` null and the held tick's `final_check` left out: both repeat the reports the real run already answered
  with. A refused job keeps `final_check`, which holds why. `verbose: true` gives the whole job as before.
- **Changed default: footprint cells.** Each `place_structure` layout preview gives `footprint.small_cells` as its
  count only and leaves `large_cells` out (a small in-line tank listed 36 cells, in the dry run, the job and every
  poll); `include_footprint_cells: true` lists them.
- **Changed default: run reports.** `place_*`, `remove_*`, `plan_*_route` and `plan_removal` give `links` as counts
  (`added_count`, `lost_count`, new) and leave out the tool's fixed `notes`; `include_links: true` lists every added
  and lost link (34 entries for 15 pipes), `include_notes: true` adds the notes. `limit: 0` lists no cells (the counts
  stay), also for the dry run a `plan_*_route` reply carries.
- **`highlight` (new): see things through walls.** Show things by id, a whole cable, pipe or chute network, or a far
  point, on your screen only and through walls, frames and terrain. Things are drawn with their own shape, tinted, the
  way the T-Ray lens draws pipes and cables, with the T-Ray's own material. A point gets a tall beam and a label with
  its distance, bearing and height; out of view, the label and an arrow sit at the edge of the screen on the side to
  turn to. Each target takes a colour, a label and an optional pulse. Shown for `seconds` (default 60); `keep` and
  `clear` work as in `show_preview`. Nothing in the world changes.
- **`show_preview` `xray: true`** draws its boxes through walls and frames, which used to hide them.
- **`deep_miner_spots` (new).** A deep miner takes the ore profile of the region it is built in. This tool asks the
  game the same question: the region and profile at a point (default where you stand), every profile of the world with
  what one dirty ore holds, and with `ores` (e.g. `["Cobalt"]`, or `["Gold", "Silver"]`) the nearest spots that give
  them, each with distance, compass bearing, the ground height and the miner's own terrain rule, plus `beacons` ready
  for `highlight`. It changes nothing.
- **Lint rules are data (`lint_layout`, new `lint_rules`).** The layout rules moved out of the code into
  `lint-rules.json`, shipped in the mod's folder. A `lint-rules.json` in a save's folder takes priority: a rule with
  the same id replaces the mod's, `"enabled": false` turns one off, `level` changes its level, new ids add rules.
  Rules are written in a small typed language (selects over pieces, devices, structures, ports, cells, networks,
  rooms or pairs; comparisons, `matches`, collection forms, explicit nulls) over one model of everything built, and
  a library of functions; a file is checked as it loads, every error with its rule, line and character, and a rule
  that cannot be worked out on one thing gives a `rule_error` finding instead of stopping the check. Every rule from
  before keeps its id, level and message; `controls_blocked` joins them, and ten general checks are new: storm-exposed
  solar panels that are not Reinforced (problem), shaded solar panels, cables lighter than their network's power,
  devices a chip batches by a name they do not carry, filtration outputs with no tank or regulator and no chip
  switching them, oxidiser vented outdoors through any upstream pump, valve, filter or mixer (problem), fuel and
  oxidiser above their ignition temperature, uninsulated outdoor liquid pipes at or below freezing, deep-miner drill
  columns, cables off the frames. The reply gains `rule_source` (the files used, what the save changed, what did not
  load), `elapsed_ms`, and `subject` per finding. `lint_rules` lists the rules in effect, validates a file (also one
  not yet saved), lists every field and function with its type, runs each rule's examples, and explains a finding
  with every value it read. Guide: docs/lint-rules.md.
- **Place and plan tools lint what they would build.** `place_cables`, `place_pipes`, `place_chutes`,
  `place_structure`, `plan_cable_route`, `plan_pipe_route` and `plan_chute_route` run the rules marked `dry_run` on
  the planned pieces and placements, in the world around them, and add each finding as a warning `lint_<rule id>`;
  nothing is refused for one.
- **Controls facing a wall.** `place_structure` (dry run and job checks), `orient` and `find_spot` now know which side
  of a device carries its slots, buttons and switches, read from the game's own interactables on the prefab, and warn
  `controls_blocked` when that side faces another device, a frame, or a wall panel right in front of it. `orient`
  avoids such turns and aims `controls_toward` at that side; `find_spot` keeps that side clear. `describe_prefab`
  reports it as `controls` (with `fallback: true` where no control sits clearly on one side and the device's forward
  stands in; the warning is then only information).
- **Fix: `describe_prefab` no longer claims every prefab's top is checked.** `visual_up` said local +y, verified, for
  any prefab without an entry of its own. That is now verified only where the game forces it (the placement cursor
  turns the prefab about y alone, so it always stands +y up); anything a player can build any way up reads
  `verified: false` with the source `ASSUMED`. The modded Compact Filtration (plain and Mirror) gets an entry: its
  top is local -y (two units built +y up under a ceiling read upside down), and it is built on its side as often, so
  `not_upright` is only information for it and `orient` no longer turns it +y up.

## 1.6.2

2026-09-30. Fix: frame removal gives the cell back to the air as hand deconstruction does. 84 tools.

- **A removed frame no longer leaves outdoor air behind.** A finished frame fills its cell, which then holds no
  atmosphere. The game's last deconstruction step sets the frame's build state to -1 before destroying it
  (`Structure.AttackWith`), so as it leaves the grid it lets air pass and its cell is released
  (`AtmosphericEventInstance.StructureReleaseGrid`): the cell gets an atmosphere of its own, empty unless one of its
  open neighbours is outdoors with no air of its own and none belongs to a room. `remove_structure` destroyed the frame
  at its finished state, so the game queued a blocking event instead, which does nothing in a cell without air; the
  cell stayed without an atmosphere, which the game reads and mixes as planet air. A block of frames hollowed out from
  inside a vacuum room filled with outdoor air, even a cell boxed in by frames on every side. Now the frame's build
  state goes to -1 through the game's setter and the game's own air checks release the cell before it is destroyed,
  and each release is applied at once, as the ticks between a player's steps apply it: in a request of many frames
  each cell is judged with the cells removed before it already holding air and the later ones still filled, as by
  hand. Walls, devices and pieces are removed as before.

## 1.6.1

2026-09-30. Fix: chutes join rocket chute umbilicals. 84 tools.

- **A chute umbilical's port carries items both ways.** `place_chutes` refused the piece joining a chute umbilical's
  port with `flow_conflict`, and `plan_chute_route` refused it as a `from`, because the port's role reads Input. In
  the game it is two-way: a chute pushes items into the umbilical through it (a chute feeds any chute device whose
  end there is not an Output), and the partner umbilical pushes its item out into the chute at this port
  (`RocketChuteUmbilicalMale` and `RocketChuteUmbilicalFemale` `OnServerTick`). The flow checks, route ends,
  `describe_prefab` and the placement port checks now treat the port of the male, the socket and the socket angle as
  fixing no direction (`flow` null). Every other guard stays: a line between the umbilical and a device port still
  follows that port's direction. The other chute devices' ports were checked against their code and prefabs and move
  items the way their roles say.

## 1.6.0

2026-09-30. Rockets: the build tools build and edit them as a player does. 84 tools.

- **`place_structure` builds rocket parts.** Launch mount, engine fuselage, fuselage pieces, nose cone, and the
  internals (engines, tanks, batteries, avionics, miner, scanner, cargo bays, downlink, umbilical sockets...) were
  refused as "a rocket part". They are now placed through the same cursor check as everything else, which is where the
  game keeps every rocket rule (the fuselage on a fully built launch mount or on another fuselage, never beside another
  rocket; an engine in an engine fuselage; each internal cell taking only its kind; a male umbilical in a Rocket Tower;
  the launch mount on four support frames), so a placement the game would refuse is refused with the game's reason.
  The piece is built as a kit builds it and joins the rocket the way a hand-built one does (its network, internals,
  mass and save data are the game's own doing). `describe_prefab` describes them too.
- **A rocket in one request.** Placements that wait for an earlier one of the same request (the pillar frames, the
  mount or fuselage below, the fuselage whose cells take an internal, the tower) get `supported_by_placement` and are
  checked again by the job once that stands, as a frame below already was.
- **Replacing a fuselage piece.** A fuselage piece placed where another of its family stands replaces it, as a player
  with an angle grinder in the other hand does: `replaces_fuselage`; the old piece gives nothing back and no kit is
  taken for the new one. Only where a merge kit builds the prefab.
- **Pieces inside rockets.** `place_cables`, `place_pipes` and `place_chutes` (and the route planners) no longer treat
  every rocket cell as blocked: a cell takes a piece when its fuselage made it a cell of that kind, and a free cell
  right above or below a rocket's cell takes none, as in the game. Such cells count as held up (no `through_air`).
- **Taking rockets apart.** `remove_structure`, `remove_cables`, `remove_pipes` and `remove_chutes` no longer refuse
  rocket parts. A fuselage piece is judged as its last deconstruction step would be (nothing on top of it, no
  internals left in its cells), both unless the same request removes them; a request's fuselage pieces go last, from
  the top down, so a whole rocket goes in one request. The `rocket` refusal code is gone; `rocket_moving` refuses
  parts of a rocket that is launching or landing, the tools' own rule (its parts move with it then).
- **Umbilical pairing.** `describe_device` and `grid_survey` devices report `umbilical` for rocket umbilicals: the
  partner the game holds, `partner_distance`, and the game's partner search replayed (`found`, `how`, and per column
  why it stopped). `describe_device` also reports a rocket device's `rocket` (network, name, state, dry mass, hull
  pieces, internals).
- The clean and upgrade tools still leave rocket pieces alone.

## 1.5.0

2026-09-29. Fixes from a twelve-round live test of 1.4.4 on a dedicated server, the player-placement
rule, and new controls over refunds and the gas hold. 84 tools.

- **A job that takes nothing needs no player (live test round 11).** On a dedicated server with no `from_id`, the
  clean, upgrade and replace tools asked for one even when they took no coils or materials: `clean_cables`
  `remove_dead_ends` and `merge_straights`, a `replace_walls` swap that charges nothing. Only a charge or `refund_to`
  `"source"` needs one now; the refund follows the chain, the ground where the first piece stood at the end.
- **Refund skips say why.** `storage` with a `from_id` that has no slots (a cable piece) is skipped with
  `refund_target_skipped` as `source` is; the skip text tells no `from_id` from one that names no thing. A `from_id`
  the same request removes is refused (`refund_holder_removed`) when `refund_to` gives into it on the remove, place,
  clean, upgrade and replace tools too, as on `remove_structure`.
- **A lone in-line tank keeps its network's id.** `remove_structure` of an in-line tank or passive vent that leaves
  its network in one piece takes it out of the network first, as with pipe pieces, so the network keeps its id and
  `will_burst` names the network that stays. `allow_burst` also lifts `would_burst` for pipe pieces alone; documented.
- **`gas_hold` on every poll.** A run that acknowledged a gas loss repeats its `gas_hold` in every `job_id` poll, the
  finished job's too. An empty `acknowledge_gas_lost` is refused (`invalid_argument`) instead of read as left out.
- **Traders.** `trader_buy`'s real run reports `credits_spent` signed, as the dry run does (a negative-price line was
  +1.0 real and -1.0 dry). A stock refusal says "after the earlier lines" only when an earlier line bought from that
  entry. `trade_failed` drops the game's colour tags. `no_credit_card` says when there is no local player at all.
  `have` is documented as not capped by `wanted`; `get_ic_status` documents `error_line` as a string.

- **Choose where refunds go (`refund_to` on every tool that refunds).** The place tools with `remove_ids`, the remove,
  upgrade, clean and replace tools, `remove_structure`, `undo_job` and `plan_removal` take `refund_to`: a list of
  targets tried in turn per item until it fits, `inventory` (the player's), `source` (top up the `from_id` stack),
  `storage` (`from_id`'s slots, then its container's), a container's reference id, `ground`. The default is
  `["inventory", "source", "storage", "ground"]`; what fits no target goes on the ground in front of the holder.
  One word keeps its old meaning (`source`, `ground`, `none`; `refund: false` is `none`). Dry runs show `refund_plan`
  with each item's destinations; the job's refunded entries name their `target`. On a dedicated server the default
  skips the inventory, so a removal no longer needs `from_id` there.
- **`trader_inventory` `have` is what the trader would take from you.** It counts the goods on the pad network's
  vending machines and in the card holder's inventory that meet the trader's conditions, as `trader_sell` takes them
  (a "Box of ..." line counts only the boxes whose contents it accepts), and gas lines now count the pad network's gas
  in units. Before, it counted every item of the prefab in the world, conditions ignored. The pad is the one the
  trader is called to, else every landing pad's network; new optional `credit_card_id` picks the card holder
  (default you). `have` is now a whole number, never null.
- **`landing_pads` drops `obstructed`.** It reported the game's `LandingPadCenter.IsObstructed`, which nothing in the
  game calls, so it never decided a landing.
- **Only what a player could build.** One placement rule, the game's own cursor checks, now guards every tool that
  creates a structure. `free: true` waives materials, never the rule.
  - `check_replaceable` (new): for up to 1024 things, could a player place each again exactly where it stands, with
    its neighbours present; `replaceable` true/false/null with a `rule` (support, mount, host, location, adjacent,
    collision, rotation, no_kit, off_grid) and the game's reason. For checking what BlueprintMod pasted, which skips
    every placement check.
  - `lint_layout`: `not_replaceable` (problem) and `replaceable_unchecked` (info) on every piece, device and 2 m
    structure in the area; `structures` counts the 2 m ones.
  - `replace_walls`, `replace_frames`: `cannot_place` when a player could not place the new piece where the old one
    stands, including when the old piece stands off the cursor's grid or at a turn the cursor never gives.
  - `place_cables`, `place_pipes`, `place_chutes`: each piece's own rule too (no end entering an umbilical the way it
    faces; only a straight pipe along a pipe-mounted device, of its content), as `cell_blocked`. A pipe into an
    in-line tank's or passive vent's cell is refused by the planner first (`cannot_change`, `no_kit` or
    `long_piece`).
  - The game's frame cursor does not look at small-grid devices, so a frame can go around a station battery (a player
    can do it too); the battery then fails `check_replaceable` (`support`). Documented.
- **Names in messages.** A thing whose prefab has no English name (the game shows `<N:EN:StructureCrewUmbilicalDoor>`)
  is named by its prefab name in every message, in the game's own texts too ("Placement is blocked by
  StructureCrewUmbilicalDoor.", which lost the name before), and in every `display_name` field.
- **Acknowledging a gas loss lifts the gas hold.** After a pipe job ends `gas_lost`, pipe jobs no longer stay refused
  until the world is reloaded: a real run of `place_pipes`, `remove_pipes`, `upgrade_pipes`, `clean_pipes`,
  `place_structure`, `remove_structure` or `undo_job` with `acknowledge_gas_lost` naming the job that set the hold
  lifts it and goes on; the reply's `gas_hold` repeats the loss (job, networks, missing mol). Another job's id is
  refused (`gas_hold_mismatch`). Dry runs report `gas_hold` without lifting it. A later loss holds pipe jobs again.
  Agents must ask the user before acknowledging.
- **`remove_structure` `allow_burst`.** Removing an in-line tank or passive vent that squeezes the network left past
  its weakest pipe is still refused (`would_burst`) by default; `allow_burst: true` lets it go ahead where a burst is
  acceptable, e.g. outdoors. The reply warns `will_burst` for each such network, and its `will_burst` list gives the
  forecast pressure and rating, the pipes expected to burst, where each leaks (a room id or `outdoors`) and the gases
  and moles expected out. The job's gas check expects that release (`planned_release_mol`): it is never put back and
  never ends the job `gas_lost`.
- **`trader_buy` dry runs add the lines up.** Each line is checked against the credits, stock and empty slots the
  lines before it would leave, so the dry run refuses the lines the real run would (`insufficient_credits` and the
  rest) and `credits_after` no longer goes below 0. A line that runs out of room part way shows the part it would buy.
- **`created_by_part` `pieces`.** Pieces laid with the `pieces` form of `place_cables`, `place_pipes` and
  `place_chutes` (and `undo_job`'s rebuilds) are listed under `pieces`, no longer under `run`.
- **`undo_job` knows a job it already undid:** the plan says it was already undone and lists the undo's jobs in
  `plan.undone_by`, instead of reporting the world as diverged.
- **Arguments are checked against each tool's schema.** The sidecar holds every call to the input schema `tools/list`
  publishes before it reaches the game: a property the tool does not declare (named, with the nearest declared name),
  a value of the wrong JSON type (ids sent as numbers included: ids are strings), a missing or null required
  argument, an array outside its size, an enum value not listed, a number past a double's range and a key given
  twice are `invalid_argument`. JSON null is an omitted argument; integers written `3.0` or `1e2` are accepted.
  `min_moles` (`water_sources`) and `min_ratio` (`thing_health`) stay as deprecated aliases. An enum argument names
  exactly one member (`"Error,PressureInternal"` was ORed into `Setting` and written there). Pipe clients such as
  the dashboard stay lenient.
- **One error envelope.** Every tool error is `{code, message}` as both the text and `structuredContent`; a line
  that is not JSON gets -32700 with the id where it can be recovered; `game_unavailable` says whether no pipe
  answered within 3 s or the game took the request and did not reply within 35 s (it may still have run).
- **No item lost in a hidden slot.** `move_item`, refunds and `vault_withdraw` skip slots a player cannot click
  (the game's `HandleSwitch` rule) and a stack's own slot (a cable coil destroyed what was put there); moving out of
  a vending machine's store is one-way. Refunds top up the `from_id` stack itself first, walk a stored source's
  holders level by level, and put what is left on the ground in front of the outermost holder, not at the world
  origin.
- **Growers.** A seed or plant moved into a grower's plant slot is planted as a player plants it (one unit, a new
  plant with its genes); a fertiliser slot takes only fertiliser, one unit into an empty slot; `auto` puts each kind
  only into its own slot and never takes out a growing plant.
- **Gas kept through pipe jobs.**
  - `clean_pipes` `split_long_straights` no longer leaves a copy of a network's gas on a network the game no longer
    lists; the gas check reads such orphans, so a duplicate fails it.
  - The gas check links networks by the pipes and the cells they fill, not only by pipe id: a long straight swapped
    for its singles is one family, not a false `gas_lost` that held every pipe job in the world.
  - Changing the only pipe of a gas network (straight to tee, a run ending on a lone single), or joining the middle
    of a gas-filled long straight, keeps the network's id and gas without a refill.
  - A refill never takes a network over its weakest pipe (`gas_check.withheld`; the job ends `gas_lost` instead of
    bursting pipes), and gas a `remove_structure` plan deletes on purpose (`allow_contents`) is expected gone
    (`planned_loss_mol`) instead of being put back into the parts left.
  - The gas check and gas hold apply to `place_structure` / `remove_structure` only when they touch a pipe network.
  - `remove_redundant` never empties a network that holds contents and keeps in-line tanks and passive vents joined.
- **`remove_structure` and pipe networks.** An in-line tank or passive vent whose removal empties its network is
  `holds_gas`; one that splits a network holding gas or liquid is `contents_would_move` unless `allow_contents`, as
  `remove_pipes` refuses the split; one that squeezes the gas left past the weakest pipe is `would_burst`, naming
  the forecast pressure. A network the request takes pieces from is modelled in the job's own order.
- **The power overload guard.** `would_overload` priced every device output port as its input (the test was always
  false), so a fresh run from a battery or transformer output burnt cables. Ports are now priced by the game's power
  roles and on/off/error checks per device (a data port carries nothing), a network the edit removes whole keeps
  its load, and each newly joined port brings its device's own supply or demand. New `would_overload_when_on`
  warning: the same count with every device that is off switched on, at the game's ceilings, passed on through
  APCs, transformers and power transmitters up to 8 deep. The job is not refused for it.
- **`trader_sell` sold one stack for several lines.** Five lines of 1 iron paid 5 and destroyed 1 (the game leaves
  a destroyed stack in its slot until the end of the frame). Lines now add up against what earlier lines claimed and
  one entry sells in one game call; a sale that would take a thing twice is refused `sell_separately`. A card not
  held by a player or a vending machine is `card_not_usable`; `insufficient_available` counts the card holder's
  inventory; credits are rounded to the cent; a dry run's `credits_after` is the predicted balance.
- **Cables, pipes and chutes.**
  - A run end at a device port, standing on a piece or joining an open end no longer joins the piece straight ahead
    (it bridged an APC and a transformer).
  - `would_split` roots per fed network (a battery or APC input is no root of the network that feeds it); `root`
    must be a device on a touched network.
  - `remove_loops` no longer fails with `internal_error` on the game's runtime; `remove_redundant` lists every
    candidate it keeps with its reason.
  - Burnt cables can be removed (`remove_cables`, `plan_removal`, `remove_ids`); they refund nothing and are never
    built again by `undo_job`.
  - `undo_job` reuses the job's own `from_id` and refund choice, and removes the job's pieces inside the run that
    builds the old ones back, so undoing a tee on a trunk no longer cuts the network.
  - `plan_*_route` never ends in a blocked cell; `avoid_networks` takes network handles; `plan_chute_route` refuses
    ends that push or take items the wrong way and leaves a chute only by an end items leave by.
  - Upgrade and clean verification follow a renumbered network (`renumbered_from`); `upgrade_pipes` and
    `clean_pipes` see a queued `move_gas` (`atmosphere_busy`).
- **Structures.** Placements of one request are checked against each other; a piece that needs a frame may stand on
  a frame an earlier placement of the request puts there (`supported_by_placement`); `above_floor_m` never invents
  a floor; `has_mounted` for a device held only by the removed piece; a breach is reported once per opening;
  `crosses_section_seam` only for pieces that could fit one section, never for runs or in-line tanks; `find_spot`
  searches nearest first and says why spots were ruled out; `paste_blueprint` refuses a paste while another still
  places; the crosshair tools answer `no_camera` without a player camera.
- **Devices and chips.** `read_memory` / `write_memory` refuse a chipless housing (`no_programmable_chip`) and a
  range past the stack; `set_ic_source` stores IC10 as a save keeps it (CRLF and lone CR to LF, non-ASCII to `?`,
  with warnings naming every line over the editor's limits); `compile_error_line` / `compile_error_type`; plain-text
  `error_code`; a refused step no longer leaves the chip paused; `resolve_ic_selectors` counts over the holder's
  batch list (`reachable`, `unique`, `batch_device_count`, no `ic10_example` for an unreachable device);
  `paint`'s `previous_color` reads a display's shown colour; failed `*_logic_many` entries name what they asked for;
  a `logic_type` given as a number gets the range message; the gateway prefab has its footprint.
- **Air, solar and the rest.** A `move_gas` `transfer_id` being applied reads `queued`; a queued move with nothing to
  move fails `nothing_to_move`; a room refuses liquid it would freeze out or cannot boil (a 0.5 K margin over
  freezing); `water_sources` lists networks made while paused; `plant_genes` refuses a non-number gene before
  writing; burst pipes and burnt cables are `is_broken` / `broken` everywhere; a stored item's position is its
  outermost holder's. `dish_aim` turns the small dish and measures in double precision; `solar_aim` answers the
  pose nearer the panel's aim; dishes report `finished`, `powered`, `on` and `can_rotate`.

## 1.4.4

Fixes from the first live test of 1.4.3.

- **Meshes, not only cells.** A device's mesh can reach well past the small cells the game registers it in: the
  3x3 console "Coolant Monitor" registers 1 x 1 m and draws about 1.5 x 1.5 m. The mesh box now decides:
  - `visual_overlap` (`place_structure`) and `device_visual_overlap` (`lint_layout`): two mesh boxes running more
    than 0.1 m into each other, or one inside the other, clash. A small device placed under a console's overhang
    clashes; neighbours flush on one wall only touch, or overlap by a rim, and still do not.
  - `find_spot` drops spots whose mesh clashes with another thing's before any cursor check (with
    `no_visual_overlap`, the default), and reads `one_section` from the mesh: it no longer offers the spots over the
    console's frame.
  - Wall sections and seams (`crosses_section_seam`, `layout.sections`, `mount`, `device_crosses_seam`) come from the
    mesh box's rectangle; a rim 0.1 m or less past a seam does not count.
  - `wall_map` keys every cell a device's mesh covers, so the console shows as 3 x 3 and `free_rects` avoids it.
- **`undo_job` restores network pieces through their place tools.** Cable, pipe and chute pieces come back through
  `place_cables`, `place_pipes` and `place_chutes` (one call per tool and grade, each piece with the ends it had),
  so `would_bridge`, `would_split`, the burst and the gas guards apply; `place_structure` builds only the rest. A
  network piece no coil or kit lays is refused. New `allow_bridge` passes on to those calls.
- **`undo_job`'s dry run is ready only when every step is:** the removal's dry run, the piece runs' dry runs (checked
  as if the removal were done) and `place_structure`'s dry run when nothing is removed first. A real run makes the
  same checks first.
- **New `pieces` form** on `place_cables`, `place_pipes` and `place_chutes`: up to 256 separate pieces in one job,
  each as `piece` lays it.
- **`assume_removed` behind a queue:** a real run queued with `wait` behind another job is checked for things still
  standing when it starts, not when it is queued, so the job ahead may remove them; a run that is not queued is
  refused as before.
- **`bridging`** in a run's `networks_after` devices is true only for a port the edit joins to another port of its
  device; a port whose network does not change (a force field's two ports already on one network) is not.
- `wall_map`'s `top_left` is the world point on the plane (it read `z: 0`).
- `looking_at`'s `hit.face_plane` names the plane within 0.3 m of it, so a hit on a floor plate's top (0.13 m up)
  reads `y=...` instead of null.
- `lint_layout`: `pipe_along_door` is now `run_along_door` (it fires for cables and chutes too); `floating_run`
  leaves in-line tanks and passive vents alone (they are not runs).
- `move_gas`'s description says plainly that it is a cheat that bypasses the game's physics. Its behaviour is
  unchanged.

## 1.4.3

Placement and layout tools: doors and windows everywhere.

- **Doors keep their doorway.** A door's face (jambs, top edge, threshold) and a band either side of it inside the
  door's rectangle is its keep-out: new mod setting `[Layout] DoorKeepOutBand`, 0 to 2 m in 0.5 m steps, default
  0.5 m. Every door counts: doors, airlocks, blast and hangar doors, hatches, roll covers, robot arm doors, the
  Force-Field Door mod's 1x1, 2x1 and 4x2 doors (their faces from the door's own registered face points). A piece
  hidden inside the floor slab under a threshold is not in it, and a door's own port cells are released.
- **Route planners** (`plan_cable_route`, `plan_pipe_route`, `plan_chute_route`) never route through a keep-out
  unless `allow_door_keepout: true` (the route's own ends are released, with a note). A door's face no longer counts
  as a wall that holds pieces up, which drew routes onto door jambs and top edges.
- **Place tools** (`place_cables`, `place_pipes`, `place_chutes`, `place_structure`) refuse new pieces in a keep-out
  with `in_door_keepout` (`allow_door_keepout: true` makes it a warning).
- **Windows** (glass, composite, padded and shuttered windows, window shutters; not floor gratings): a run across a
  window's face costs the planners extra and warns `crosses_window`; so does a device standing on one. Never a
  refusal.
- **`looking_at` v2:** `view` (eye, forward/right/up, yaw and pitch, the world axes nearest your level forward and
  right, `ambiguous` near a diagonal, third person and seated), `hit` (the surface the look ray meets up to
  `max_distance_m`, default 10 m: point, normal, face, face plane, 2 m cell, small cell, support character, what was
  hit, the point in the target's frame), and for a structure `target.body` (render box, its offset from the origin,
  the small-grid footprint box) and `facing_me`.
- **`place_structure` layout preview:** each placement's dry run has `layout`: `footprint` (the small cells the game
  would register it in, the render and footprint boxes, the face plane it rests on and the rectangle it covers),
  `sections` (the 2 m wall sections it spans, `crosses_seam`), `conflicts` (`visual_overlap`,
  `crosses_section_seam`, `in_door_keepout`, `crosses_window`, `blocks_route_cells`, `front_blocked`,
  `faces_out_of_room`, `not_upright`) and `port_checks` (what stands in each port's joining cell, whether it joins on
  build and which network, flow direction, door keep-out). Warnings only, except the door keep-out.
- **Place by intent:** `place_structure`'s `orient` {`mount`, `upright`, `controls_toward`, `ports`, `flow`} tries
  every turn the cursor allows, scores each with the layout preview and uses the best; the reply echoes the choice,
  its reasons and the next three. A turbo volume pump is also scored with its flow reversed (`mode_flip`: write
  `Mode` 1).
- **Relative addressing:** `place_structure`'s `at` takes `{crosshair}`, `{relative_to: player|crosshair|id, frame
  player|world|target, right_m, up_m, forward_m, from origin|top|bottom|left|right|front|back}` and
  `{on_face_i_look_at, along_right_m, along_up_m}`; `facing` takes `toward_player`, `away_from_player`,
  `out_of_face`, `into_room`; `above_floor_m` sets the footprint's height over the floor. The reply echoes
  `resolved` (the point and facing, and how they were read); `ambiguous_axis` near a diagonal.
- **New `describe_prefab`:** a prefab in its own frame: placement, allowed turns, small cells and boxes from its
  origin, ports (joining cell offset, outward direction, flow), `visual_up` (with its source; a small table of live
  facts, guesses marked) and a Mode that reverses its flow.
- **New `wall_map`:** a text elevation of a wall plane as seen from one side (seams, W/G/D/F faces, devices by key,
  runs, door keep-out), its sections and things, and `free_rects` for a w x h rectangle.
- **New `find_spot`:** ranked spots for a prefab on a plane or a room's walls near a point: geometric filters first
  (`one_section`, `min_bottom_above_floor_m`, `avoid_doors`, `front_clear_m`), then capped cursor checks and the
  layout preview (`no_visual_overlap`, `ports_reachable`), each with ready `place_arguments`.
- **New `lint_layout`:** a room or box against the layout rules: `run_in_door_keepout`, `port_into_doorway`,
  `port_cell_foreign_network`, `floating_run`, `run_crosses_window`, `device_visual_overlap`,
  `mounted_faces_out_of_room`, `device_crosses_seam` (warnings), `pipe_along_door`, `controls_not_on_wall` (info).
- **New `undo_job`:** undoes a finished place or remove job: removes what it built and builds again what it removed,
  as it stood (a snapshot is taken when each job starts); refused when the world diverged. Dry run by default.
- **Print provenance:** items a machine makes are recorded as they are made (split stacks keep the record);
  `find_things` reports `made` and filters with `made_by` and `made_since`.
- **New `show_preview`:** timed wire boxes in your game for a placement's footprint, body and ports, or any cells and
  boxes; never the game's construction cursor, nothing built. 83 tools.
- **`grid_survey`** marks keep-out cells `x` and window cells `g` in `support`, names each face structure's `kind`
  (wall, window, door) and lists `doors` with their faces, plane, band and port cells.

## 1.4.2

Broken structures: find them, and remove them as the game does.

- **What broken means.** When a structure with a broken model (a vent, a pipe, many devices) reaches full damage, the
  game does not destroy it: it swaps in the broken model and heals the damage, so the wreck reads 0 damage and 100 %
  health, still takes its place, and cannot be repaired; the game only lets it be
  deconstructed, and that gives nothing back.
- **`remove_structure` `allow_broken`.** Removes broken structures as the game's deconstruction of a broken thing does:
  no refund, and the game's own deconstruct refusal is not asked (the game does not ask it there). Every other guard
  still applies (items or gas inside, a mounted device, a breach, network splits, the gas check). Without the flag a
  broken piece is refused as before, and the refusal now says to pass `allow_broken` instead of "repair it first",
  which the game cannot do.
- **`find_things`:** every thing reports `is_broken` and `condition` (`broken`, `damaged`, `intact`,
  `indestructible`, `none`); the new `broken` filter finds every wreck (`broken: true`) or leaves them out.
- **`thing_health`:** the scan now lists broken things (it missed them, since they read 0 damage), broken first;
  `broken_only: true` lists only them. Each thing reports `condition`, and structures `broken_build_state`,
  `custom_name` and the networks they are on (`networks`).
- `place_structure` onto the place of a broken structure stays refused (`cannot_place`), and the refusal now names the
  broken structure and how to remove it. `replace_walls` / `replace_frames` no longer say "repair it first" for one.

## 1.4.1

Fix: pipe jobs lost gas when one job merged pipe networks more than once.

- **The cause.** The game moves a merged network's gas to the survivor through a queued event, applied only at the
  start of the next game tick. A job holds the tick and builds a whole run in one frame, so a run that joined a
  gas-holding network and also joined a second network (a branch, an extra end, a loop closed) merged twice in one
  tick: the second merge copied a survivor that had not yet received the first merge's gas, and that gas then landed
  in a network with no pipes left. The same happened at an in-line tank's port: the tank network's gas ended up in a
  pipeless network its devices still read, while the tank's own network read 0 mol. Both jobs reported success.
- **The fix.** Every job that can change pipe networks (`place_pipes`, `remove_pipes`, `upgrade_pipes`,
  `clean_pipes`, `place_structure`, `remove_structure`) applies the game's queued gas changes right after each piece
  it builds, where the tick would apply them, so every merge and split sees the contents the one before left.
- **`gas_check`.** The same jobs read every pipe network before and after and compare each family of networks they
  changed, moles and energy: `gas_check {checked, ok, summary, families, ghosts, recovered, ghosts_cleared,
  old_ghosts}`. A family short of gas gets what it lacks put back (`recovered`) and pipeless networks left holding a
  copy are emptied and dropped (`ghosts_cleared`). If anything is still missing the job ends `gas_lost`, not
  `applied`, and every later pipe job is refused (`gas_check_failed`) until the world is loaded again.
- Removing a network's last pipes with `remove_structure` still deletes its contents as the game does (only with
  its `allow_contents`; `remove_pipes` has no such argument and refuses with `holds_contents`); the check reports
  that family as `emptied`, not as a loss.

## 1.4.0

Ingot Vault tools (needs the Ingot Vault mod, Workshop 3749011679; without it they answer
`ingot_vault_mod_required`).

- **`vault_contents`:** what each vault stores, from the vault's own store and exact to 1e-6: ingots as grams of their
  reagent (with the ingot a vend makes), ores and ices as counts; every Remote Vault and the vault it reaches.
- **`vault_deposit`:** ingots, ores and ices go straight into a vault's store from wherever they are (a player at any
  depth, a container, the ground), whole or part of a stack, with the vault's import bookkeeping (reagents times grams,
  or the ore count), the item destroyed as the import destroys it. By ids (`items`, `reference_ids`) or a
  `find_items`-style filter plus `kind` (ingot, ore, ice). The vault's own rule refuses anything else
  (`not_vault_material`). Reports each stock line before, change and after.
- **`vault_withdraw`:** an amount of one stored thing, taken off the store as the vault's vend takes it and made
  straight into a holder's slots (default the local player, `to_slot` auto: matching stacks first, then empty slots,
  never more than a full stack each). What does not fit is refused unless `allow_ground`.
- Both write tools are dry runs until `dry_run: false, confirm: true`, need the vault on and powered, host only, and
  take a Remote Vault id as the vault it reaches.
- **`move_item`** refuses an Ingot Vault's or Remote Vault's display slots (index 2 and up; `vault_display_slot`),
  and `to_slot: "auto"` skips them: an item put there was lost when the vault rebuilt its slots.

## 1.3.5

Layout helpers found missing during a live relayout.

- **Rotation readout.** `grid_survey` devices, `find_things` and `looking_at` for structures, and `connections` report
  `rotation {facing, up, euler {x, y, z}}` in the forms `place_structure` takes: `facing` (the front) with `up`, or
  `euler` as quarter turns for `rotation`. Either re-places a device as it stands; `facing` reversed turns it 180
  degrees. A piece off the grid's axes has `facing` and `up` null. `place_structure`'s own `orientation.euler` now
  gives the same quarter turns.
- **Port preview.** `place_structure`'s dry run lists, for a device (or an in-line tank, a passive vent), `ports`
  `[{index, at, toward, type, role, network_id}]` where they would land at the requested position and turn, in
  `grid_survey`'s shape (`network_id` null).
- **Route ends at in-line tanks and passive vents.** `plan_pipe_route` (and the other planners, for their kind) take
  `{reference_id}` of a pipe thing with its own ends that is neither a pipe piece nor a device as `from` or `to`: the
  cell beyond its free end, with the pipe there given an end toward it. `port` names the end when several are free;
  a joined or unknown end is refused with the free ends listed.
- **Reserved cells.** `plan_*_route` take `reserve_cells [[x, y, z], ...]` and `reserve_ports [{reference_id, port}]`:
  cells the search treats as blocked (a port's being the cell a piece joining it stands in), so one run cannot take
  another port's cell. A reserved cell that is one of the route's own ends is released; `notes` report both.
- **`move_gas` `dry_run: true`:** the same prediction after the same checks, nothing queued (`status: dry_run`,
  `transfer_id` null). Not with `from: "planet"`.
- **`label` on in-line tanks.** The pipe-size in-line tanks (class `InLineTank`) are refused with their own reason: the
  game's Labeller has no rename for that class, and StationGod keeps no names of its own. The big in-line tanks
  (`StructureInLineTank`) take a label as before; `find_things`' `labelable` already told them apart.

## 1.3.4

Rooms in move_gas.

- **`move_gas` takes a room as `from` or `to`:** `{"room_id": "<id>"}` (as `rooms` reports it) or
  `{"room_of": "<reference id>"}` (the room that thing is in). The room is every cell of it with air of its own. From a
  room, each named gas is taken from every cell in proportion to what the cell holds (`amount_mol` caps the room's
  total), with its share of heat, in one atmospherics tick; `gases` is required, so a room's air is never emptied by
  omission. Into a room, each gas is spread over the cells by volume, so no single cell spikes. The side reports
  `room {room_id, room_type, cell_count, cells_with_air, volume_l}` and the room's pressure before and after in
  `total`; room sides list no per-cell `members`. Every side now carries `room` (null for an atmosphere). The tank or
  network on the other side keeps every burst and matter check. New errors `room_not_found`, `not_in_room`.

## 1.3.3

Planet gas removal.

- **`move_gas from: "planet"`** with `delete: true` and named `gases` takes those gases out of the planet's own
  air, `PlanetaryAtmosphereSimulation._globalGasMix` (what Terraforming Reloaded reads through `GetGlobalGasMix`), and
  out of its liquid clouds, ice clouds and ice caps, under the game's `GlobalInteraction` lock on the atmospherics
  thread. Without `amount_mol` it repeats for 30 ticks, since outdoor cells hand a residual back. Needs Terraforming
  Reloaded (`terraforming_mod_required`): the stock game keeps the planet read-only. Refused without `gases`.

## 1.3.2

Landing pad atmospheres in the gas tools, and move_gas checks the receiving side by the game's matter rules.

- **Landing pads.** Every piece of a landing pad shares one atmosphere, the pad network's (the pad's gas storage
  tanks give it 500 L each). `atmosphere_contents` now reports it for any pad piece or the pad network's id
  (`source: landing_pad_network`), `find_things has_atmosphere` counts pad pieces, and `move_gas` takes a pad piece,
  the pad network or its atmosphere id as `from` or `to` (owner `kind: landing_pad_network`). Before, they were
  refused `no_atmosphere`. The pad's burst rating is the gas pipe rating, at every piece; its gas storage is damaged
  already at the rating. The pad holds liquids as liquids: its atmosphere never changes state.
- **The receiving side's matter rules.** `move_gas` is refused `would_burst` when the move would make the target
  worse by one of the game's own rules: liquid filling over 2% of a gas pipe network's volume (spread over the members
  joined for liquids), gas or liquid freezing in a network at the settled temperature, or the pressure once arriving
  liquid has boiled where the atmosphere changes state (each liquid turned into its gas, paying its latent heat).
  `force` still skips every check.
- **`total.after_boiling`** in `move_gas` replies: the pooled state once every liquid that would boil has, null when
  none would or the atmosphere never changes state.

## 1.3.1

Fixes from the first live run of 1.3.0 on a dedicated server.

- **`place_structure` places ordinary devices again.** Batteries, small transformers, passive vents, pipes, small
  tanks, radiators, gas tank storage, valves and portables connectors were refused as "a rocket part", because they
  may also be fitted in a rocket. Now only what the game places solely in a rocket (strictly internal pieces), the
  fuselage and the launch mount are refused, plus any placement into a rocket's cells. `remove_structure` had the same
  mistake: its `rocket` refusal now means a piece that is part of a rocket.
- **Walls back to back in one request.** Two plates on one face, one facing into each cell, were refused
  `overlaps_placement`. A face holds one wall per side, as in the game.
- **Devices aimed at a cell's centre stand on its floor.** A 0.5 m-grid device (a battery, a valve) given at a
  point inside a cell stayed in the air there and was refused "requires a Frame below". When the point as given cannot
  be built, the device is now set down on the surface behind it, as the placement cursor's ray lands on a surface: the
  floor plane below a standing device, the face at the back of a mounted one (a transformer facing up sits on the
  floor). A point as given that can be built is kept.
- **Positions in messages are in metres.** Problems and warnings printed cells ten times too large
  ("Cell (-13060, 2200, -7075)" for (-1306, 220, -707.5)).
- **`plan_removal` on a dedicated server.** With no local player and no `from_id` it reported a `no_local_player`
  problem; it only prices the refund, so that is now a warning.
- **Smaller fixes.** A tap's changed trunk piece is listed under `created_by_part` `joined`, not `run`; a plan lists
  the network `to` names once in `resolved_networks`, not as both `to` and `to.network_id`; two plates back to back
  removed together report their breach once.

## 1.3.0

Tools for refactoring a whole network, each replacing a step that had to be done by hand in a live cable refactor.

- **Splits name the devices cut off.** `would_split` (place, remove, `plan_removal`, `remove_structure`) now lists
  each network a split leaves with its devices (`components`), the devices that feed it (`root`: the request's
  `root`, else every supplier on it: an APC's, transformer's or battery's output, a generator, a solar panel) and
  `cut_off`, the devices no root reaches afterwards. The problem message names them too.
- **New clean operation `remove_redundant`** (`clean_cables`, `clean_pipes`; never by default): removes every piece
  no device needs, oldest first, keeping every remaining piece joined, so each device stays on the network with its
  root. `keep_ids` never go (for example a new run's `created_ids`); `only_ids` and `older_than_id` narrow the
  candidates; a piece joined to a device port never goes. It finds the loops `remove_loops` cannot: an old feed and
  a new drop meeting at a device's port piece. The report says why each candidate stays and which devices need it.
- **Tap check.** A run end that stops next to, or one free cell short of, a piece of another network warns
  `not_joined`. `join_to` names the network a run must end up on, `join_trunk: true` adds the missing tap
  (`tap_added`). The route planners set `join_to` from `to` and pass it on in `place_arguments`, so a saved plan that
  ends one cell short of its trunk is caught when it is built.
- **Network handles.** Every `network_id` (and `to: {network_id}`, `join_to`, `allow_bridge` entries) also takes the
  reference id of a piece or device on the network, or `{reference_id, port}` of a device port, resolved to the
  current id when the call runs. Replies list them in `resolved_networks`.
- **Busy job slot.** A real run that finds another job running answers status `busy` with `running_job_id` instead
  of a refusal; `wait: true` queues it (up to 8) and starts it once the slot is free, checked again from scratch.
- **Created ids.** A run job's log lists `created_ids` and `created_by_part` (run, each branch, joined neighbours).
- **Fix: `remove_structure`'s breach check.** It follows the game's air rule and judges the whole request at once.
  A wall plate on the face of a finished frame no longer counts as a breach (the frame still seals the face; 185
  false alarms on one base), and two plates back to back between rooms are flagged when both are removed together
  (38 missed before, each checked alone while the other still stood).

## 1.2.0

- **Plan as if old pieces were gone.** `assume_removed: [ids]` on `plan_cable_route`, `plan_pipe_route` and
  `plan_chute_route` plans through and beside pieces that are about to be removed: their cells are free and their
  links gone. The kind's own pieces among them go into the plan's `remove_ids`, so one job builds the new run and
  removes the old one, and the dry run's guards see the result. `route.assumed_removed.in_the_way` lists the pieces the
  new route needs gone. The place tools take `assume_removed` too, for a dry run of a run whose old pieces go in
  another job; a real run is refused (`assumed_present`) while any of them still stands.
- **Least visible routes.** `prefer: hidden` grades every cell by how much of a cable shows there: inside a frame
  costs 1, on a frame's surface 3, on a wall's plane 5, in air 9. Where `inside_frames` gives no route, this gives the
  least visible one. Every route now reports its new cells by class (`route.visibility`).
- **A trunk and its drops in one job.** `trunk: {waypoints}` instead of `to` lays that trunk as given and branches
  every start from it with junctions, so a bus that is not built yet can be planned, checked and built with all its
  drops at once.
- **16 starts.** A plan takes up to 16 starts (was 8), enough for a generator network's ports.
- **grid_survey:** a new support class `i` for cells inside a frame (`f` is now only a frame's face), and
  `network_visibility`: each network's cells by class with the floating ones listed. `include_refund` adds what
  removing each piece would give back.
- **New `feed_paths` tool.** From a root device such as an APC, the path to every device on its network and the rooms
  it crosses; devices fed through another room (daisy chains) and rooms fed at more than one place are flagged.
- **New `plan_removal` tool.** The dry run of a removal, refund and `would_split` included, as a read-only tool; it
  also takes a whole `network_id`. Plans report `removal_refund` for the pieces they remove. 74 tools now.
- **Fix: refunds no longer hit the player.** Every tool that gives materials back (`replace_walls`, `replace_frames`,
  `upgrade_*`, `clean_*`, `place_*`, `remove_*`, `remove_structure`) made the items at the player's position, so they
  were pushed out of the player's body and damaged the suit. They now go straight into the inventory: onto matching
  stacks anywhere in it first, then into empty slots that take them, and only what does not fit goes on the ground
  a metre in front of the player, at rest. Each part is reported as `merged`, `slot` or `ground`.

## 1.1.1

- **`inside_frames` accepts beam tops.** The route rule now judges a cell by every frame it sits in or on, the same
  way `frames_first` and `prefer: frame_edges` do, so the top of a frame beam and the outer faces of frames count as
  on the frame. It used to judge the top of a beam by the empty cell above and refuse it.
- **Reroute between an APC and its network.** `reroute: {between: [...]}` failed with `not_on_one_network` when an end
  was a device on several networks of the kind, such as an APC's input and output. It now uses the one network both
  ends share, and an end may name a device port as `{reference_id, port}`. When the ends share no network, or
  several (`ambiguous_port`), the error lists each end's ports and their networks.

## 1.1.0

- **Paste blueprints without a player.** With BlueprintMod loaded, the new `paste_blueprint` tool pastes a blueprint
  at a position and quarter turn you give, as the D.B.P.U. does, so pieces land on the grid. It works on a dedicated
  server, where the console's `bppaste` cannot (it needs a local player). It also reports how the paste went and
  undoes it. 72 tools now.
- **Choose the pipe name.** New setting `[Pipe] Name` (default `StationGodMCP`, or the environment variable
  `STATIONGODMCP_PIPE_NAME`) lets a second game or a test server on the same machine listen on its own pipe instead
  of racing the first for it. The sidecar takes the same variable when `--pipe` is not given, and `mod_info` now
  reports `pipe_name`. Restart the game after changing it.

## 1.0.0

- **First release.** An MCP server for Stationeers: an AI agent such as Claude Code or Codex reads and operates the
  running game through 71 tools.
- **Devices, logic and chips.** Find any device in the world, read and write logic values, slots and memory in bulk,
  record changes over time; read, write, compile, pause, step and restart IC10 programs (suit chips included) and,
  with StationeersLua, Lua chips on consoles, computers, tablets and visors; set IC Housing pins.
- **The base and the planet.** Rooms and their air, the planet's atmosphere and weather, plants and genes, damage,
  fire risk, water, food, vitals, the game clock and what the player is looking at.
- **Items, gas, solar and traders.** Find, count and move items, label and paint, move gas between canisters, tanks
  and pipe networks, aim solar panels and dishes, check landing pads, buy and sell with a landed trader.
- **Building.** Plan, lay, remove and reroute cable, pipe and chute runs; upgrade cable and pipe networks in place;
  clean up junctions, long straights, loops and dead ends; swap walls, windows and frames without opening a room;
  place and remove any kit-built structure. Each has a dry run, holds the game tick for the real run, charges and
  refunds as the game does, and checks the result.
- **Local and remote.** A named pipe for a local hosting game; authenticated TCP for dedicated servers.

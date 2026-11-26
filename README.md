# RoguelikeTest — ARCHIVE, as found

**Status: archived exactly as recovered. Not converted to a modern Unity.**

## Provenance

Recovered from Adam Bailey's Box account (`Unity Projects/RoguelikeTest`) on
2026-11-26 and uploaded file-for-file. Every file's SHA was verified against
the downloaded copy after the push. The first commit in this repo is the
project exactly as it sat in Box; this README arrived in the second commit
and is the only file here that isn't original.

## Dating

Unity 4.x era, by the project's own evidence:

- `Physics2DSettings.asset` is present — Physics2D arrived in Unity 4.3 (2013)
- Standard Assets scripts are UnityScript (`.js`) — UnityScript was
  discontinued in 2018
- The solution file is in Visual Studio 2008 format
- No `ProjectVersion.txt` — this project predates that bookkeeping

## What it is

Procedural dungeon generation, learned and then aimed:

- `PerlinTest.cs` is the classic Unity-docs exercise — fill a texture with
  Perlin noise — the tutorial step.
- `Generator.cs` puts the noise to work: it samples Perlin noise across a
  24×24 grid and stamps a cube wherever the sample passes a threshold,
  with room and hallway counts tracked alongside. Its own comment states
  the intent: "for now use the tiles as rooms. Change them to a robust
  set of rooms later."
- `Generator2.cs` is that robust set, designed in its comments before it
  was built: a starting room, a random number of exits, hallways that
  extend, branch, and open doors into more rooms, recursively, until a
  preset room count is reached. `MakeRoom` is implemented; `MakeHalls`
  is still an empty method waiting its turn.
- A `3DTiles` set of numbered block models and prefabs stands ready for
  the generator to place, beside two test scenes.

242 files, ~48 MB.

## What was left behind

Regenerable bulk was not archived: `Library/`, `Temp/`, `obj/`, and a
duplicate `Temp (nomadthegrey@yahoo.com)` folder Box Sync had made.
The `.csproj` and `.sln` files ARE committed, deliberately — they're part
of the as-found state. A standard Unity `.gitignore` rides along in the
second commit for any future work.

## Conversion

Not attempted. Opening this in a modern Unity would auto-upgrade the
project format, but the UnityScript files would need rewriting in C#
by hand. That is a separate project, for another day.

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

## What it appears to be

Procedural-generation experiments toward a roguelike: `Generator.cs`,
`Generator2.cs` and `PerlinTest.cs` at the Assets root, a `3DTiles` set of
numbered block models and prefabs for the generator to place, and two test
scenes (`TestScene1`, `TestScene2`), all sitting on Unity's Standard Assets
(character controllers, skyboxes, legacy particles).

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

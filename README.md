# Warsha

A Giza neighborhood and Egyptian café in 2006. Explore the street, order shai, play dominoes, try the cyber room and send simulated SMS invitations.

## Run the project

Install Git with Git LFS and Unity **6000.7.1f1** (6.7 LTS). Use a normal clone so Unity receives the binary assets.

```sh
git lfs install
git clone https://github.com/Ziad-7/warsha.git
cd warsha
git lfs pull
git lfs fsck
```

1. Add the cloned folder in Unity Hub. Select the directory containing Assets, Packages and ProjectSettings.
2. Open with the exact editor version above. Allow time for package resolution, asset import and shader compilation.
3. Open **Assets/Ahwa2006.unity** and press Play. In a standalone build, press Enter at the menu.
4. See [controls](PLAY.md). Press P and try 1 → 1 → 2 to invite Karim to the cyber room. Offline messages are simulated. In a LAN room, messages go to the selected player through the host.

The project includes the generated scene, meshes, textures and sounds. You do not need the original browser or Unreal projects. Tools/convert.py and Tools/mix.py are optional re-import utilities that require external source material. Leave them alone during normal development. With Python 3 installed, run `python Tools/check.py` to validate the mesh archive and seating layout.

## Integrated Windows game

Select **Warsha → Build integrated Windows game**, then run **Play-Multiplayer.cmd** or **BuildPhase4B/Warsha.exe**. This includes the café, the neighborhood and the gameplay scene. See [Internet and LAN setup, wallet, voice and test controls](PHASE4B.md) and [art, animation and review tools](PHASE4A.md). Both developers should build from the same commit. Use the same executable on both PCs.

The separate **Build Windows neighborhood preview** command is for environment review. It omits the gameplay scene.

## Work together

With Unity closed, update main and start a short-lived branch.

```sh
git switch main
git pull --ff-only
git switch -c feature/my-change
```

Keep Unity .meta files with their assets. Move assets in the editor so references survive. Coordinate edits to Ahwa2006.unity and the generated meshes. Prefer separate prefabs for independent work. Check Play mode, then stage your changed files, inspect the diff and push your branch.

```sh
git status
git add Assets
git diff --cached --stat
git commit -m "Describe the change"
git push -u origin HEAD
```

Open a pull request to main. If you lack write access, fork the repository and push to your fork. Keep Library, Temp, Logs, local save files and player builds out of Git.

## Windows build

Install Windows build support for the editor. Close the project and run the following in PowerShell from the repo root, substituting your Unity.exe path.

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -quit -projectPath "$PWD" -executeMethod ExportWindows.Make -logFile "$PWD/build.log"
```

Run BuildPhase2/Warsha.exe with its supporting files. The optional `-checkVisit` argument runs a scripted gameplay check and exits. It writes captures inside the player data directory.

[Character credits](CREDITS.md)

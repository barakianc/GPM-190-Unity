# GPM-190 Starter Setup Guide

## Choose a host or package path

The checked-in course project `UnityProject/` is pinned to Unity `6000.7.0f1`. The package is tested on `6000.3.30f1` and `6000.7.0f1`; the separate `UnityProject-6.3/` host is for 6.3 authoring and package validation. Never open either host in the other editor. See the [compatibility matrix](Compatibility_Matrix.md) for actual resolved packages and remaining blockers.

The hosts enable both the legacy Input Manager and Input System. Starter input actions are package-owned and do not replace student action maps.

## Existing GPM 110 project: backup and preflight first

1. Make a separate backup or clone and open that copy in the intended editor.
2. Before installation, inspect `Packages/manifest.json`, `Packages/packages-lock.json`, Graphics and Quality render-pipeline settings, Active Input Handling, and current Cinemachine/Input System versions.
3. Compare actual dependencies with the [compatibility matrix](Compatibility_Matrix.md). Resolve URP, input, and package conflicts manually before installing.
4. Do not proceed if required packages cannot resolve. Unity Package Manager can alter the lockfile while resolving dependencies before the GPM-190 editor audit can run; the audit is post-install and is not a side-effect-free preflight.
5. Expect these changes when the UPM package is installed. They were measured on disposable projects using the built-in render pipeline and the old Input Manager:
   - Package Manager adds URP, ProBuilder, AI Navigation and Unity UI. On 6.3 it raised Cinemachine `2.10.3` to `3.1.3` and Input System `1.7.0` to `1.20.1`. Cinemachine 3 renamed its components and API, so scripts and scenes built on Cinemachine 2 need migrating.
   - Unity updates `GraphicsSettings.asset`, adds Shader Graph and ProBuilder settings files, and on 6.3 adds debug entries to `InputManager.asset`. Student files were unchanged.
   - Unity does not switch the project to URP or the Input System. Until you assign a URP asset, the grid materials do not render correctly. Until **Active Input Handling** is **Input System** or **Both**, the starter controls do nothing. The audit reports both settings.
6. Preserve existing assets, settings, and packages. The audit reports registered package versions and creates only missing `Assets/StudentWork/` folders; it does not upgrade render settings, replace action maps, or remove packages.

## Install exactly one distribution form

Never install the UPM package and its standalone `.unitypackage` in the same project.

### Git URL

Use:

```text
https://github.com/barakianc/GPM-190-Unity.git?path=/Packages/com.ecc.gpm190.starter#v1.0.0
```

In Package Manager choose **Add package from git URL**, then import **2D & 3D Spatial Metrics Gyms** from the package Samples section. A Git install requires Git. Install Git LFS and ensure LFS assets are checked out when cloning source that uses LFS.

### Local folder

In Package Manager choose **Add package from disk** and select `Packages/com.ecc.gpm190.starter/package.json` in your local repository copy. Import the package Samples to create editable copies under `Assets/Samples/`.

### `.tgz` tarball

Run `Tools/build-upm-tarball.sh` to build and validate `Artifacts/com.ecc.gpm190.starter-1.0.0.tgz` from the canonical package; the builder refuses to replace an existing output unless `--force` is supplied. The archive uses the npm-compatible `package/package.json` layout and was imported from clean projects on both pinned editors. In Package Manager choose **Add package from tarball** and select that file.

The archive is not signed. Unity 6.3 and later warn that it is missing a signature, and Unity 6.7's default package security setting blocks it with "your security settings don't allow these packages". To install it, set **Edit > Project Settings > Package Manager** to **Accept any package** and choose **Install Anyway**. Students should normally use the Git URL or the starter project instead; neither was blocked when tested in the editor. Signing would not remove the block for students, because the default setting accepts only packages signed by an organization the user belongs to.

Published archives should be attached as GitHub release assets, not stored as Git LFS pointers; the local artifact is not a published release.

### Standalone `.unitypackage`

The complete `Artifacts/GPM190_Starter-1.0.0.unitypackage` export is generated from isolated Unity 6.3 staging and imported in clean 6.3 and 6.7 validation projects. It includes starter scripts, editor tools, samples, prefabs, materials, shaders, and metadata; external Unity packages are prerequisites and are not bundled. Before importing, add **Universal RP**, **Cinemachine**, **Input System**, **ProBuilder**, **AI Navigation** and **Unity UI** from the Package Manager's Unity Registry; the minimum versions are in the [compatibility matrix](Compatibility_Matrix.md). If any is missing, the starter scripts fail to compile; Cinemachine is the one most often missed. In a clean project, use **Assets > Import Package > Custom Package** and select the archive.

Back up existing projects and review namespace/GUID collisions first. Never import this archive into a project that has the UPM form installed. Switching is safest in a new clean project: removing a package does not remove UPM-imported sample copies or student edits, so do not delete or overwrite them automatically. Migrate only the student work you intend to keep after reviewing its references.

## First use and workspace audit

1. Resolve the package in the intended editor and compare the actual versions to the compatibility matrix.
2. Import **2D & 3D Spatial Metrics Gyms** from Package Manager for UPM installs; the standalone archive places editable sample scenes under `Assets/GPM190Starter/Samples/`.
3. Open **GPM-190 > Project Setup & Audit**. UPM installs report dependency declarations from Unity's registered starter package; standalone installs use the requirements metadata bundled with the export and compare it with registered package versions. The standalone export does not install dependencies, and missing or invalid embedded metadata is reported as unknown rather than guessed. Version differences and unresolved packages require manual review.
4. If both forms are installed, Unity stops compiling and the **GPM-190** menu is unavailable, so the audit cannot warn you. The Console shows `Assembly with name 'ECC.GPM190.Starter.Runtime' already exists`. To recover:
   1. Back up the project and quit Unity.
   2. To keep the UPM form, move `Assets/GPM190Starter` and its `.meta` file out of the project. Keep your own edited scenes from that folder in the backup.
   3. Delete the project's `Library` folder. Unity rebuilds it. Skipping this leaves scenes with missing scripts.
   4. Reopen the project. If a sample was imported while the project was broken, move that sample out of `Assets/Samples` and import it again.
5. The audit is post-install: it cannot prevent UPM from changing the lockfile while resolving dependencies.
6. Use **Create missing StudentWork folders** only when desired. It creates `Assets/StudentWork/{Art,Audio,Materials,Prefabs,Scenes}` idempotently and does not change settings or student files.

For course design, use the [LDD](Templates/LDD_Template.md), [beat chart](Templates/Beat_Chart_Template.md), [bubble map](Templates/Bubble_Map_Template.md), and [playtest/fix log](Templates/Playtest_Fix_Log_Template.md) templates.

# GPM-190 Level Design Starter Kit

Unity starter kit for El Camino College's GPM-190 Level Design course: 2D and 3D player rigs, greybox blocks with a 1 m grid, puzzle switches and doors, checkpoints, a debug HUD, two spatial metrics gyms and a sandbox.

Tested with Unity `6000.3.30f1` and `6000.7.0f1` on macOS.

## Get started

Pick **one** of these. Never install the package and the `.unitypackage` in the same project.

- **Starter project (easiest):** download `GPM190_StarterProject-<version>.zip` from [Releases](https://github.com/barakianc/GPM-190-Unity/releases), unzip it, and open the folder in Unity 6.7.
- **Add to your own project with Git:** in Package Manager choose **Add package from git URL** and paste
  `https://github.com/barakianc/GPM-190-Unity.git?path=/Packages/com.ecc.gpm190.starter#v1.0.0`
  then import **2D & 3D Spatial Metrics Gyms** from the package's Samples tab.
- **Classic import:** download the `.unitypackage` from Releases. It does not install other packages, so first add these in Package Manager (**Unity Registry** tab): **Universal RP**, **Cinemachine**, **Input System**, **ProBuilder**, **AI Navigation** and **Unity UI**. Without them, especially Cinemachine, the scripts won't compile. Then use **Assets > Import Package > Custom Package**.
- **Add from a file (advanced):** the `.tgz` package isn't signed, and Unity 6.7 blocks unsigned packages by default. To use it, set **Edit > Project Settings > Package Manager** to **Accept any package**, then choose **Add package from tarball** and **Install Anyway**. Prefer the Git link above.

Back up an existing project before adding the kit. The [setup guide](Docs/Setup_Guide.md) explains what changes and how to recover from mistakes.

## What's here

- `Packages/com.ecc.gpm190.starter`: the starter package.
- `UnityProject`: the Unity 6.7 course project.
- `Docs`: the setup guide, compatibility notes and course templates (LDD, beat chart, bubble map, play-test log).

## Licence

MIT, see [LICENSE](LICENSE). Copyright (c) 2026 Christopher Barakian.

# Compatibility and Validation Matrix

## Pinned editors and package resolution

| Component | Unity 6.3 authoring host | Unity 6.7 course host | Package manifest constraint |
| --- | --- | --- | --- |
| Editor | `6000.3.30f1` | `6000.7.0f1` | Package declares `6000.3` minimum; release checks remain open |
| URP | `17.3.0` (editor built-in) | `17.7.0` (editor built-in) | `17.3.0` minimum |
| Cinemachine | `3.1.3` (registry) | `6.7.0` (editor built-in) | `3.1.3` minimum |
| Input System | `1.20.1` (registry) | `6.7.0` (editor built-in) | `1.11.2` minimum |
| Physics 2D module | `1.0.0` (editor built-in) | `1.0.0` (editor built-in) | `1.0.0` |
| ProBuilder | `6.1.4` (registry) | `6.1.4` (registry) | `6.1.4` minimum |
| AI Navigation | `2.0.17` (registry) | `2.0.17` (registry) | `2.0.17` minimum |
| Unity UI (uGUI) | `2.0.0` (editor built-in) | `2.7.0` (editor built-in) | `2.0.0` minimum; used by the station signs |
| Unity Test Framework | `1.6.0` (registry) | `1.9.0` (editor built-in) | Host manifests request `1.4.5` and `1.4.6`, respectively |

The host `packages-lock.json` files are the record of actual package resolution. Unity’s built-in packages override the compatible minimum constraints on 6.7; do not copy 6.3 lockfile versions into the 6.7 host. Resolve again after intentional manifest changes and commit the updated lockfile.

## Verification state

- Unity CLI `1.4.0` completed isolated EditMode and PlayMode runs on both pinned editors, locally and on the Mac mini runner through the Validate workflow. Each passed EditMode `29/29` and PlayMode `42/42`; local reports and logs are under `Artifacts/cli-tests/20261224T070721Z-91228/`. PlayMode drives the shipped prefabs and sample scenes with simulated input, including a full run of the 2D course.
- The repeatable build entry point completed `StandaloneOSX` builds on both isolated hosts. Provenance, Editor logs, and CLI logs are under `Artifacts/cli-builds/20261219T215913Z-38122/`. The 6.7 run used an isolated validation copy, and the instructor launched and accepted both players on 2026-12-19.
- The canonical tarball was rebuilt after the Step 2 fixes. It resolves as `LocalTarball` on both editors and imports all three sample scenes with no missing scripts. Evidence is under `Artifacts/upm-tarball-validation-20261220T010216Z-65596/`.
- The `.unitypackage` was rebuilt after the Step 2 fixes and imported into clean projects on both editors. Scene, missing-script, prefab, material and shader checks passed; import logs are under `Artifacts/unitypackage-validation-20261220T004552Z-48742/`.
- Local-folder, Git URL (a local `file://` repository tagged `v1.0.0`) and fresh-clone installs passed on both editors. Installing into a project with the built-in pipeline and old Input Manager also compiled and left student files unchanged, with the package and settings changes listed in the [setup guide](Setup_Guide.md). Installing both forms together stops compilation; the documented recovery was tested on both editors. Logs are under `Artifacts/step3-install-evidence-20261219/`.
- The instructor tested the `v1.0.0-rc.2` pre-release through the editor window (2026-12-25). The Git URL, the starter-project zip and the `.unitypackage` worked; the `.unitypackage` needed its prerequisite packages, including Cinemachine, installed first. The `.tgz` installed with **Add package from tarball** was blocked by Unity 6.7's package security setting because it is unsigned. The automated tarball checks list the file in `manifest.json` directly, which bypasses that check, so they cannot catch it.
- 6.7 host URP assets were generated and compiled in an isolated 6.7 copy; desktop and WebGL quality references are configured; only desktop is supported.
- Both hosts enable legacy and Input System backends. The package owns its input actions and does not replace course or student action maps.
- The grid materials use Shader Graph (`TriplanarGrid`, `TriplanarGridTransparent`, and the shared `TriplanarGridLines` sub graph) in place of the earlier HLSL shaders. Fixed-view renders matched the HLSL version on 6.3 and matched between 6.3 and 6.7 pixel for pixel; images are under `Artifacts/step2-renders-20261219/`. The transparent material was compared on 6.3 only.
- The 6.3 host now has its own URP assets. It previously had none, so the grid-shaded geometry did not render there.
- Unity 6.7 rewrites the package's material files (a URP version number) when it opens the linked package. Use a disposable copy for 6.7 editing so the 6.3-authored files stay unchanged.
- The instructor play-tested both editors and both desktop players and reported that all work as expected; recorded in the development repository's Step 2 checklist.
- Version 1.0 targets macOS desktop. WebGL is not supported, not tested, and not a release requirement.
- The optional Pipeline package version and authentication remain unverified; no Pipeline package was installed and no live editor session was started.
- The real public Git URL and a Git LFS checkout are not verified because this repository has no commits and no authorized public GitHub destination. No release was published. Do not claim a public dual-version release is ready.

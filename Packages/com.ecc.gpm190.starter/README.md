# GPM-190 Level Design Starter Kit

`com.ecc.gpm190.starter` `1.0.0` is the canonical UPM source for the GPM-190 course starter. It provides 2D and 3D controller examples, puzzle and checkpoint mechanics, QA tools, greybox assets, and editable MetricsGyms sample scenes.

## Supported editors and dependencies

The package is tested on the exact locally validated editor patches `6000.3.30f1` and `6000.7.0f1`. The checked-in course reference project itself requires Unity `6000.7.0f1`. See the repository [compatibility matrix](../../Docs/Compatibility_Matrix.md) for declared versus resolved dependency versions; editor-provided packages can have versions that differ from the package's minimum requirement, and a mismatch is a manual compatibility review—not an automatic compatibility guarantee.

The package depends on URP, Cinemachine, Input System, ProBuilder, AI Navigation, Unity UI, and Unity's 2D physics module. UPM resolves the versions declared in `package.json` subject to each editor's built-in package versions. Do not copy one editor's lockfile into another project.

## Install and import the sample

Choose exactly one distribution form for a project:

- Add this folder using **Package Manager > Add package from disk** and select `package.json`.
- Add a published Git URL or `.tgz` using Package Manager after confirming its tag and package version match.
- Import the complete standalone `.unitypackage` only when the UPM form is absent.

After installing the UPM package, use **Package Manager > In Project > GPM-190 Level Design Starter Kit > Samples** to import **2D & 3D Spatial Metrics Gyms**. The resulting copies under `Assets/Samples/` are editable and are not overwritten by package updates.

Before adding the starter to an existing project, make a backup and inspect `Packages/manifest.json`, `Packages/packages-lock.json`, the active render pipeline, and Active Input Handling. UPM may resolve dependencies and change the lockfile before the editor audit can run. With UPM installed, the audit reports dependency declarations from Unity's registered starter package and compares them with registered versions. In standalone `.unitypackage` mode, it reads the included dependency requirements metadata and reports available registered versions; the export does not install those packages, and missing metadata is reported as unknown. Version differences and unresolved requirements require manual review. The audit is post-install and creates only missing `Assets/StudentWork/` folders; it does not upgrade project settings or replace student action maps.

Use exactly one form. Installing both stops Unity compiling with `Assembly with name 'ECC.GPM190.Starter.Runtime' already exists`, so the audit cannot warn you; follow the recovery steps in the repository's `Docs/Setup_Guide.md`. Sample locations differ: the standalone samples are under `Assets/GPM190Starter/Samples/`, while UPM samples are imported through Package Manager. The audit cannot prevent dependency resolution or lockfile changes that happen before it runs.

Do not install the UPM package and `.unitypackage` together. Review the repository [setup guide](../../Docs/Setup_Guide.md) before installing or switching formats.

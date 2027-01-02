# Android dependency review

These dependencies are declared for the native Compose app. No dependency was downloaded or installed during this step.

| Component | Pin | License basis | Review status |
|---|---:|---|---|
| Android Gradle Plugin | 8.13.2 | Apache-2.0 (Google Android build tooling) | Declared; exact Maven coordinate queried against OSV (0 advisories) |
| Kotlin Android + Compose compiler plugins | 2.5.0 | Apache-2.0 | Declared; exact Maven coordinate queried against OSV (0 advisories); official compatibility range covers AGP 8.13.2 and Gradle 8.14.4 |
| Jetpack Compose BOM | 2026.03.01 | Apache-2.0 (AndroidX) | Declared; exact Maven coordinate queried against OSV (0 advisories); BOM aligns Compose library versions |
| Activity Compose | 1.13.0 | Apache-2.0 (AndroidX) | Declared; exact Maven coordinate queried against OSV (0 advisories) |

These direct coordinates had no matching OSV advisories when queried on 2026-12-28. This does not audit every transitive artifact or replace future lockfile/SBOM scanning. No third-party UI, icon, network, or AI SDK is included.

Sources:

- [Android Gradle Plugin compatibility table](https://developer.android.com/build/releases/about-agp)
- [Compose BOM guidance](https://developer.android.com/develop/ui/compose/bom)
- [Compose compiler setup](https://developer.android.com/develop/ui/compose/setup-compose-dependencies-and-compiler)
- [Kotlin release history](https://kotlinlang.org/releases.html)

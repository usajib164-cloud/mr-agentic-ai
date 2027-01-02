# MR.Agentic AI — License Registry

> **বাংলা সারসংক্ষেপ:** এই নথিতে প্রকল্পের নিজস্ব লাইসেন্স ও প্রতিটি Third-party Dependency/Asset-এর লাইসেন্স ও যাচাইয়ের অবস্থা রাখা হয়। License Audit ছাড়া কোনো Dependency "Approved" নয়। Phase 0-তে প্রথম অ্যাপ Dependency সেট যোগ হয়েছে (Python Backend, Desktop React/Tauri, Android Compose); সব Direct Dependency অনুমোদিত Permissive লাইসেন্সের (MIT / Apache-2.0 / BSD / ISC) এবং Lockfile-এ Pinned। Transitive Dependency-তে অল্প কিছু MPL-2.0 ও Build-time ডেটা (CC-BY-4.0) আছে — সেগুলো নিচে আলাদা করে উল্লেখ করা হয়েছে। চারটি অনলাইন AI provider বাহ্যিক সেবা (কোড বিতরণ করা হয় না) — এগুলোর Terms আলাদাভাবে যাচাই করতে হবে। `assets/` ফোল্ডারে কোনো মিডিয়া এখনো Git-এ যোগ হয়নি।

Last updated: 2026-12-27

## 1. Project License

| Field | Value |
|---|---|
| Project | MR.Agentic AI |
| Main license | **Apache License, Version 2.0** |
| Copyright holder | **MR.Agentic AI** |
| Copyright line | `Copyright 2026 MR.Agentic AI` |
| License file | `LICENSE` (official Apache-2.0 text, copyright line applied) |
| Obligations | Include license text; preserve notices; state significant changes; include NOTICE file if one exists (planned `THIRD_PARTY_NOTICES.md`) |

## 2. Third-party dependencies currently in the repository (Phase 0 + Phase 1)

All versions below are pinned by lockfiles in Git: `backend/requirements.lock`, `apps/desktop/pnpm-lock.yaml`, `apps/desktop/src-tauri/Cargo.lock`, `apps/android/gradle/libs.versions.toml` (+ Gradle wrapper). Licenses were read from installed package metadata (`package.json` / `METADATA` / `Cargo.lock` license fields / POM metadata) on 2026-12-26, and for the Phase 1 backend additions (SQLAlchemy, Alembic, PyYAML, Mako, MarkupSafe) on 2026-12-27 — metadata-level audit, not a legal opinion. No GPL/AGPL dependency is required by the app; no non-commercial-only dependency is present.

### 2.1 Backend — Python 3.12 (installed in local Git-ignored `backend/.venv`)

| Package | Version | License (metadata) | Scope |
|---|---|---|---|
| fastapi | 0.168.5 | MIT | runtime |
| uvicorn | 0.58.0 | BSD-3-Clause | runtime |
| pydantic | 2.14.4 | MIT | runtime |
| pydantic-settings | 2.16.4 | MIT | runtime |
| SQLAlchemy | 2.1.10 | MIT | runtime (Phase 1, D-031) |
| alembic | 1.20.1 | MIT | runtime (Phase 1, D-031) |
| PyYAML | 6.0.5 | MIT | runtime — contract export to YAML (Phase 1, D-031) |
| pytest | 9.2.0 | MIT | dev/test |
| httpx | 0.29.0 | BSD-3-Clause | dev/test |
| ruff | 0.17.8 | MIT | dev/lint |

Transitive packages in `requirements.lock` (metadata read from installed distributions):

| License | Packages |
|---|---|
| MIT | annotated-doc 0.0.7, annotated-types 0.8.0, anyio 4.16.0, h11 0.16.0, iniconfig 2.3.1, Mako 1.4.3 (via Alembic, Phase 1), pluggy 1.7.0, pydantic_core 2.50.5, typing-inspection 0.4.5, pip 25.0.1 |
| BSD-3-Clause | click 8.5.1, colorama 0.4.6, httpcore 1.0.9, idna 3.22, MarkupSafe 3.0.4 (via Alembic/Mako, Phase 1), python-dotenv 1.2.5, starlette 1.11.2 |
| BSD-2-Clause | Pygments 2.21.1 |
| Apache-2.0 | opentelemetry-api 1.46.2 |
| Apache-2.0 OR BSD-2-Clause | packaging 26.4 |
| PSF-2.0 | typing_extensions 4.16.0 |
| MPL-2.0 | certifi 2026.11.20 (transitive via httpx; file-level copyleft, not GPL/AGPL; unmodified library) |

Phase 1 security check (2026-12-27): OSV.dev queries (`https://api.osv.dev/v1/query`, exact version) for SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5, Mako 1.4.3 and MarkupSafe 3.0.4 returned no advisories. Recorded in D-031 and in the audit log below.

### 2.2 Desktop frontend — npm packages via pnpm (`apps/desktop`)

Direct dependencies:

| Package | Version | License (metadata) | Scope |
|---|---|---|---|
| react | 19.3.1 | MIT | runtime |
| react-dom | 19.3.1 | MIT | runtime |
| @tanstack/react-query | 5.108.10 | MIT | runtime |
| zustand | 5.1.1 | MIT | runtime |
| lucide-react | 1.96.0 | ISC | runtime (icons) |
| @radix-ui/react-slot | 1.5.5 | MIT | runtime |
| @radix-ui/react-tooltip | 1.5.2 | MIT | runtime |
| class-variance-authority | 0.7.1 | Apache-2.0 | runtime |
| clsx | 2.1.1 | MIT | runtime |
| tailwind-merge | 3.7.3 | MIT | runtime |
| @tauri-apps/api | 2.13.0 | Apache-2.0 OR MIT | runtime (desktop bridge) |
| vite | 8.4.6 | MIT | dev/build |
| @vitejs/plugin-react | 6.4.0 | MIT | dev/build |
| typescript | 6.0.3 | Apache-2.0 | dev/build |
| tailwindcss | 4.3.5 | MIT | dev/build |
| @tailwindcss/vite | 4.3.5 | MIT | dev/build |
| @tauri-apps/cli | 2.13.1 | Apache-2.0 OR MIT | dev/build |
| vitest | 5.1.2 | MIT | dev/test |
| jsdom | 31.3.0 | MIT | dev/test |
| @testing-library/react | 16.3.3 | MIT | dev/test |
| @testing-library/dom | 10.4.2 | MIT | dev/test |
| @testing-library/jest-dom | 8.0.0 | MIT | dev/test |
| eslint | 10.17.0 | MIT | dev/lint |
| @eslint/js | 10.0.1 | MIT | dev/lint |
| typescript-eslint | 8.77.0 | MIT | dev/lint |
| eslint-plugin-react-hooks | 7.1.1 | MIT | dev/lint |
| eslint-plugin-react-refresh | 0.5.8 | MIT | dev/lint |
| globals | 17.15.1 | MIT | dev/lint |
| @types/react | 19.3.4 | MIT | dev/types |
| @types/react-dom | 19.3.0 | MIT | dev/types |
| @types/node | 26.6.12 | MIT | dev/types |

Transitive packages (`pnpm licenses list --json`, 2026-12-26; 262 listed entries):

| License | Count | Notes |
|---|---|---|
| MIT | 213 | permissive |
| Apache-2.0 | 18 | includes ESLint internals, `@tauri-apps/cli` platform binaries (dual-licensed) |
| ISC | 11 | permissive |
| BSD-2-Clause | 7 | permissive |
| BlueOak-1.0.0 | 4 | permissive (OSI-approved) |
| Apache-2.0 OR MIT | 3 | dual permissive |
| BSD-3-Clause | 3 | permissive |
| MPL-2.0 | 2 | `lightningcss@1.33.0` and its `win32-x64-msvc` binary — build-time CSS tooling, not bundled in the frontend `dist/` |
| CC-BY-4.0 | 1 | `caniuse-lite` browser-support data — build-time data, attribution required if redistributed; not bundled as app content |

`pnpm-workspace.yaml` holds pnpm 12 supply-chain metadata (`minimumReleaseAgeExclude`) generated by pnpm install.

### 2.3 Desktop host — Rust crates (`apps/desktop/src-tauri`, Cargo)

- Direct crates: `tauri = 2` (resolved 2.13.1, Apache-2.0 OR MIT), `serde = 1` (MIT OR Apache-2.0), `serde_json = 1` (MIT OR Apache-2.0), build-dependency `tauri-build = 2` (resolved 2.8.1, Apache-2.0 OR MIT). `Cargo.lock` is committed.
- Transitive graph from `cargo metadata --locked`: **378 packages** (including the app crate itself). License distribution:
  - 166 × `MIT OR Apache-2.0`; 94 × `MIT`; 34 × `Apache-2.0 OR MIT`; 18 × `Unicode-3.0`; 15 × `Zlib OR Apache-2.0 OR MIT`; 10 × `MIT/Apache-2.0`; 4 × `Unlicense OR MIT`; 3 × `Apache-2.0`; 3 × `Apache-2.0 WITH LLVM-exception OR Apache-2.0 OR MIT`; 3 × `Apache-2.0/MIT`; 2 × `MIT OR Apache-2.0 OR LGPL-2.1-or-later` (`r-efi` — permissive MIT/Apache-2.0 option chosen); 2 × `BSD-3-Clause OR MIT OR Apache-2.0`; 2 × `BSD-3-Clause`; 2 × `MIT OR Zlib OR Apache-2.0`; 2 × `MIT OR Apache-2.0 OR Zlib`; 2 × `Unlicense/MIT`; 2 × `Zlib`; plus one each of `(MIT OR Apache-2.0) AND Unicode-3.0`, `Apache-2.0 WITH LLVM-exception`, `0BSD OR MIT OR Apache-2.0`, `Apache-2.0 AND MIT`, `BSD-3-Clause/MIT`, `BSD-3-Clause AND MIT`, `ISC`, `Apache-2.0 / MIT`, `CC0-1.0 OR MIT-0 OR Apache-2.0`.
  - MPL-2.0 (5, transitive via Tauri's webview/CSS handling): `cssparser 0.38.0`, `cssparser-macros 0.7.1`, `dtoa-short 0.3.5`, `option-ext 2.0.0`, `selectors 0.41.0`. File-level copyleft, not GPL/AGPL; unmodified crates. Verify notices before a public binary release (`THIRD_PARTY_NOTICES.md` planned).

### 2.4 Android companion — Gradle/Kotlin (`apps/android`)

| Component | Version | License (metadata) | Scope |
|---|---|---|---|
| Gradle Wrapper | 8.14.4 | Apache-2.0 | build tool (wrapper jar from Gradle `v8.14.4`; SHA-256 `7D3A4AC4DE1C32B59BC6A4EB8ECB8E612CCD0CF1AE1E99F66902DA64DF296172`) |
| Android Gradle Plugin | 8.13.2 | Apache-2.0 | build tool |
| Kotlin Gradle Plugin / Compose compiler plugin | 2.5.0 | Apache-2.0 | build tool |
| Kotlin stdlib (transitive) | via Kotlin 2.5.0 | Apache-2.0 | runtime |
| androidx.compose:compose-bom | 2026.06.01 | Apache-2.0 | runtime (BOM pins Compose 1.11.4 line + Material3 1.4.0) |
| androidx.compose.ui:ui / ui-graphics / ui-tooling-preview / ui-tooling | via BOM | Apache-2.0 | runtime (tooling debug only) |
| androidx.compose.material3:material3 | via BOM | Apache-2.0 | runtime |
| androidx.core:core-ktx | 1.18.0 | Apache-2.0 | runtime |
| androidx.lifecycle:lifecycle-runtime-ktx | 2.10.0 | Apache-2.0 | runtime |
| androidx.activity:activity-compose | 1.12.4 | Apache-2.0 | runtime |
| junit:junit | 4.13.2 | EPL-1.0 (test-only; not packaged in APK) | JVM unit tests |

Version choice note (2026-12-26): the newest AndroidX releases (Compose BOM 2026.09+/2026.12, core 1.19+/1.20, lifecycle 2.11+) require `compileSdk 37` and AGP 9.1+. The verified dev toolchain has Android SDK platforms 33–36 and AGP 8.13.2, so AndroidX was pinned to the newest line compatible with API 36 / AGP 8.13 (AAR metadata checked). No system SDK or AGP upgrade was installed.

### 2.5 Project-owned build-tool icons (Phase 0 placeholders)

- `apps/desktop/src-tauri/icons/{32x32,128x128,128x128@2x,icon}.png` and `icon.ico`, plus the Android adaptive launcher vector (`apps/android/.../drawable/ic_launcher_foreground.xml`): generated in-repo placeholder shapes (violet rounded square + white sparkle), project-owned, no third-party artwork. Final branding will be recorded in the asset provenance register before replacement.

### 2.6 Unmodified generated lock/registry files

- `backend/requirements.lock` — `pip list --format=freeze` output for the backend venv (regenerated 2026-12-27 after the D-031 additions; Phase 1).
- `apps/desktop/pnpm-lock.yaml` — pnpm lockfile (integrity hashes only).
- `apps/desktop/src-tauri/Cargo.lock` — Cargo lockfile.

## 3. Assets (D-026)

- `assets/` folder created with `README.md` files only (`windows/`, `android/`, `branding/`, `voice-samples/`).
- Media files are Git-ignored by default; **no media asset is committed**.
- Before any asset enters Git, its provenance must be recorded in `assets/README.md` §4 and in this registry: source/author, license (CC0, CC-BY 4.0, own/commissioned, Apache-2.0-compatible), commercial-use permission, attribution, date.
- Not allowed: unknown provenance, CC-BY-NC, GPL/AGPL-only art packs, third-party provider logos/trademarks without permission.
- Voice samples (owner-provided, D-024) are private local evaluation data — not distributed in Git.

## 4. External online services (not distributed code; D-023)

| Service | Usage | License/terms status | Required before release |
|---|---|---|---|
| Google Gemini API | Optional AI inference with owner's API key | **Terms review pending**; docs verified 2026-12-26 | Review Google API Terms/Privacy; record outcome here |
| OpenRouter | Optional AI inference with owner's API key | **Terms review pending**; docs verified 2026-12-26 | Review OpenRouter terms/privacy + model-provider terms; record outcome |
| OpenCode | Optional AI inference with owner's API key | **Terms review pending**; docs verified 2026-12-26; free-tier restriction documented | Review OpenCode terms/privacy; record outcome |
| Kilo Code (Kilo AI Gateway) | Optional AI inference with owner's API key | **Terms review pending**; gateway docs from `Kilo-Org/kilocode` | Review Kilo terms/privacy; record outcome |

Note: Provider names are used as plain text labels only; no provider logos are bundled.

## 5. Planned dependencies — pending formal audit (later phases)

Planned technologies in `Documents/TECHNOLOGY_INVENTORY.md` §2.2 that are not installed yet (Ktor/Coil, keychain library, device-agent libraries, `sqlite-vec` candidate, packaging method) remain candidates only. SQLAlchemy 2.1.10, Alembic 1.20.1 and PyYAML 6.0.5 were audited and added in Phase 1 (D-031, see §2.1). Earlier metadata-level license checks (GitHub/HF APIs, 2026-12-26) are recorded in `plan/stage1/TECHNOLOGY_EVALUATION_MATRIX.md` for history. Before each dependency is added, verify:

1. Actual LICENSE file in the exact version to be used (SPDX identifier).
2. Transitive dependencies (lockfile / SBOM scan).
3. Compatibility with Apache-2.0 distribution.
4. Maintenance and repository activity; security advisories.
5. For external APIs/providers: provider Terms of Service, commercial-use permission, data handling.

## 6. Excluded by policy (do not add to core without owner approval)

| Category | Examples | Reason |
|---|---|---|
| GPL/AGPL dependencies | GNU GPL, AGPL (e.g. Grafana core dependency, podman-compose linked in app) | Copyleft — avoid in Apache-2.0 core |
| Non-OSI model terms | Gemma Terms, Llama Community License | Non-OSI terms — not default |
| Non-commercial weights/assets | CC-BY-NC models/assets | Non-commercial — excluded |
| Unlicensed assets | Unknown provenance images/audio/fonts | Cannot verify commercial use |
| Local AI models | (not applicable to V1) | D-019: no local AI models in V1 |
| Provider logos/trademarks | Gemini/OpenRouter/OpenCode/Kilo logos | Trademark permission not verified — use text labels only |

## 7. Audit log

| Date | Item | Result | Evidence |
|---|---|---|---|
| 2026-12-26 | Project license set to Apache-2.0 with `Copyright 2026 MR.Agentic AI` | Done | `LICENSE` |
| 2026-12-26 | Planning baseline: no third-party dependencies added | Confirmed (superseded by Phase 0 additions below) | repo tree / `git ls-files` |
| 2026-12-26 | Repo secret scan before push | See `Documents/TEST_REPORT.md` | validation output |
| 2026-12-26 | `assets/` folder created; no media committed; media ignored by default | Done | `assets/**/README.md`, `.gitignore` |
| 2026-12-26 | `.env.example` placeholders empty; local `.env` ignored; no real keys present | Confirmed | secret scan in `Documents/TEST_REPORT.md` |
| 2026-12-26 | Provider docs verified (Gemini, OpenRouter, OpenCode, Kilo gateway) | Docs only; terms review pending | `plan/PROVIDER_INTEGRATION_PLAN.md` |
| 2026-12-26 | Phase 0 dependency audit & install: backend (7 direct + 20 transitive), desktop npm (31 direct), Rust (378 lock packages), Android (AGP 8.13.2, Kotlin 2.5.0, Gradle 8.14.4, AndroidX API-36 line, JUnit test-only) | Added — permissive direct licenses; transitive MPL-2.0 entries recorded above; no GPL/AGPL required | lockfiles; metadata queries recorded in §2; `Documents/phases/phase-00.md` |
| 2026-12-26 | GitHub Actions CI verification (run `51984812844`, 4/4 jobs passed) and `gradlew` executable-bit fix (`a753cbc`) | Completed — CI third-party actions referenced by tag only (`actions/*@v4/v5`, `pnpm/action-setup@v4`, `dtolnay/rust-toolchain@stable`); runner-side downloads (Gradle 8.14.4, Android SDK, Python/Node/JDK packages, crates) follow the same pinned lockfiles; SHA-pinning of actions is a future hardening item | `Documents/TEST_REPORT.md` §5–§6 |
| 2026-12-26 | AndroidX version pin for API 36 / AGP 8.13 compatibility (AAR metadata checked for Compose UI 1.12.1/1.11.4, Material3 1.4.0, core 1.17–1.19, lifecycle 2.9.4/2.10.0, activity 1.11–1.13) | Completed — newest incompatible releases avoided; no SDK/AGP upgrade installed | `apps/android/gradle/libs.versions.toml`; `Documents/TEST_REPORT.md` |
| 2026-12-27 | D-029 UI redesign (desktop + Android) | **No dependency added or changed** — existing packages/versions untouched; new files are project-owned source and vector drawables; CI run `52075740436` on `72e53c0` passed all 4 jobs (no change to actions/toolchain) | `Documents/TEST_REPORT.md` §7; `Documents/phases/phase-00.md` §13 |
| 2026-12-27 | Phase 1 backend dependency audit (D-031): SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5 direct; Mako 1.4.3, MarkupSafe 3.0.4 transitive | **Added — MIT / BSD-3-Clause, Apache-2.0 compatible; OSV.dev exact-version queries returned no advisories; no GPL/AGPL** | `backend/requirements-dev.txt`, `backend/requirements.lock`, `plan/DECISION_LOG.md` D-031, `Documents/phases/phase-01.md` |

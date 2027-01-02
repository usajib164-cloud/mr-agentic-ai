# Phase 00 — Development Foundation & UI Shell

- Phase Number: 00
- Phase Name: Development Foundation & UI Shell
- Status: COMPLETED (validated 2026-12-26; UI redesign per D-029 validated 2026-12-27 — see §8, §12, §13 and `Documents/TEST_REPORT.md` §5–§7)
- Started: 2026-12-26
- Completed: 2026-12-26 (original Phase 0) · UI redesign change record: 2026-12-27 (§13)
- Owner approval: 2026-12-26 — owner approved starting implementation from Phase 0 and added D-028 (Android verification via built APK without permanent USB Debugging). 2026-12-27 — owner provided workspace designs in `new app/` and asked for the app to match them with Settings opening separately (recorded as D-029).

## 1. Phase Objective

Create a runnable, testable monorepo skeleton: Windows desktop shell (Tauri 2 + React + TypeScript, three-panel workspace, English-only UI), Android Compose shell (installable APK; no USB dependency), Python 3.12 FastAPI backend skeleton with health endpoint, one-command scripts, shared contracts placeholder, CI workflow skeleton and design tokens.

## 2. Requirements

- Planning baseline approved (D-027 + owner message 2026-12-26); D-028 APK-first Android verification recorded.
- Every new dependency license-audited before adding; lockfiles committed.
- English code comments and English-only App UI.
- No fake features/data/status: shell pages honestly state what is not built yet.
- Real validation: backend pytest, frontend typecheck/lint/build/tests, Android debug APK build, Tauri compile/build where toolchain permits, secret scan, local link check, docs updated.
- Do not commit `.env`, `new app/`, `old file/` or `assets/` media.

## 3. Implementation Details

### 3.1 Backend — local FastAPI skeleton (`backend/`)

- `app/main.py`: `create_app(settings)` factory + module-level `app`; only route `GET /api/v1/health`; `CORSMiddleware` with explicit desktop origins (no `*`), `GET` only, no credentials.
- `app/core/config.py`: `Settings` (pydantic-settings) with `MR_AGENTIC_` env prefix, non-secret fields only (`app_name`, `app_version`, `environment`, `api_host` loopback, `api_port` bounded 1024–65535, `log_level`, `allowed_origins`). Provider API keys are deliberately **not** part of this settings object.
- `app/core/redaction.py`: `redact_text` / `redact_value` mask known key shapes (Google, `sk-`, OpenRouter, OpenCode, Kilo, GitHub, private key blocks, Bearer/Basic headers) and sensitive mapping keys.
- `app/core/logging.py`: `configure_logging` + `RedactingFilter` applied to root handlers so log records are redacted before formatting.
- Isolated venv created locally with `py -3.12 -m venv backend\.venv` (Git-ignored); direct pins in `requirements-dev.txt`; full freeze in `requirements.lock` (27 lines incl. pip).
- Tests in `tests/test_phase0.py`: health response, CORS allow/deny, invalid port rejection, text redaction, mapping redaction, logging filter redaction.

### 3.2 Desktop shell — Tauri 2 + React 19 + TypeScript (`apps/desktop/`)

- React 19 + Vite 8 + TypeScript 6 + Tailwind CSS 4 (`@tailwindcss/vite`), Zustand UI store, TanStack Query for real health polling, Radix Slot/Tooltip + CVA button, lucide-react icons, Vitest + jsdom + Testing Library, ESLint 10 flat config.
- `src/styles/tokens.css`: dark-baseline design tokens from `plan/UI_DESIGN_SPEC.md` (base/sidebar/panel/elevated/borders/text/accent/success/warning/error/idle) mapped into Tailwind v4 `@theme inline`.
- Three-panel layout (`App.tsx`): `Sidebar` (Workspace / Knowledge / Devices / Planned sections from the earlier UI plan; `New Agent` disabled and labelled planned for Phase 4; collapsible with accessible labels + Radix tooltips when collapsed), `MainWorkspace` (header + page frame, fullscreen toggle, Settings as full-page interface), `ChatPanel` (right panel; disabled input/send, honest "No AI provider configured" state; nothing simulated; hidden below `xl` width so the center workspace stays usable).
- Pages: `HomePage` (real `GET /api/v1/health` query → **Checking / Online / Offline** with real app/version/environment fields, Refresh button, offline guidance; roadmap status list; honest "Phase 0" hero), `PlaceholderPage` (honest "Not available yet" + planned scope for Dashboard, My Agents, Note, Tasks, Activity & Logs, Knowledge Base, Memory Center, Android, Device, Agent Team, Character, Mini & Pets, Plugins, Browser), `SettingsPage` (full-page shell with its own category navigation for AI & Intelligence, Agent Capabilities, System, Workspace & Projects, Personal Experience, Security & Privacy; "Shell only", no persisted settings).
- Tauri host (`src-tauri/`): `tauri 2` / `tauri-build 2` crates (`Cargo.lock` committed), `tauri.conf.json` (window 1440×900, min 1024×640, NSIS bundle target), `capabilities/default.json` (`core:default`), `src/lib.rs` with `get_app_info` command returning compile-time name/version, project-owned placeholder icons generated in-repo.
- Config: Vite dev server fixed to `127.0.0.1:5173`; ESLint ignores `dist`, `node_modules`, `src-tauri/target`; `pnpm-workspace.yaml` holds pnpm 12 supply-chain metadata.

### 3.3 Android shell — Kotlin + Jetpack Compose (`apps/android/`)

- Gradle project with version catalog (`gradle/libs.versions.toml`), Kotlin DSL build, Gradle Wrapper 8.14.4 (wrapper jar/scripts taken from Gradle `v8.14.4` tag; jar SHA-256 recorded in `LICENSE_REGISTRY.md`), AGP 8.13.2, Kotlin 2.5.0, Compose compiler plugin 2.5.0, `compileSdk`/`targetSdk` 36, `minSdk` 26, Java 17 bytecode target with JDK 21 for the build.
- `AndroidManifest.xml`: single `MainActivity`, `allowBackup="false"`, no permissions requested (no INTERNET permission yet; LAN permissions arrive with Phase 7).
- Theme tokens in `ui/theme/Theme.kt` mirror the desktop dark baseline; adaptive launcher icon + 4 vector nav icons + app string "MR.Agentic AI".
- `ui/AppShell.kt`: bottom navigation `AppDestination` = Home, Chat, Tasks, Settings with `rememberSaveable` selection; `ui/screens/ShellScreens.kt`: Home (Phase 0 shell badge, real `BuildConfig` version/package, connection "Not paired", APK-first note), Chat ("Not available yet" — arrives Phase 7), Tasks ("Not available yet" — arrives Phase 7), Settings ("Shell only" — paired host none, no remote permissions, no fake controls). No Emergency Stop or pairing control is shown as working.
- JVM unit test `AppDestinationTest` covers destination labels and stable saved-state names.
- **Build output (real, local, Git-ignored):** `apps/android/app/build/outputs/apk/debug/app-debug.apk` — 11,603,279 bytes (11.1 MB), SHA-256 `A701602A05638D67646C7A10B74D06FC44D9B0A5DC4E979ACA8E1D5F69DDC846`; `aapt2 dump badging`: package `ai.mragentic.companion`, versionName `0.1.0`, versionCode `1`, targetSdk `36`, label `MR.Agentic AI`, launchable activity `MainActivity`; `apksigner verify` passed with the Android Debug certificate (debug-signed, D-028 debug build).

### 3.4 Scripts, CI and contracts

- `scripts/setup-backend.ps1` (create venv with `py -3.12`, install pinned requirements), `dev-backend.ps1` (uvicorn on `127.0.0.1:8000`), `test-backend.ps1` (ruff + pytest), `dev-desktop.ps1` (`pnpm tauri dev`), `build-desktop.ps1` (`pnpm tauri build`, optional `-NoBundle`), `build-android.ps1` (sets `JAVA_HOME`/`ANDROID_HOME` fallbacks, runs `gradlew testDebugUnitTest assembleDebug`, prints APK path/size), `validate.ps1` (backend, desktop typecheck/lint/test/build, Android APK, `.env`/excluded-folder/asset/build-artifact guards, secret scan).
- `shared/contracts/README.md`: placeholder pointing to the draft contract; real OpenAPI in Phase 1.
- `.github/workflows/ci.yml`: four jobs (backend, desktop-frontend, android-debug-apk, rust-tauri-check), `permissions: contents: read`, debug APK uploaded as artifact. **Verified on GitHub:** first push run `51984436038` failed only in `android-debug-apk` (`./gradlew: Permission denied`, wrapper mode `100644`); fixed by making `apps/android/gradlew` executable in Git (`100755`, commit `a753cbc`); re-run `51984812844` completed with **all 4 jobs success** and artifact `mr-agentic-ai-debug-apk` (11,146,363 bytes).

### 3.5 Issues found and resolved during the phase (honest record)

1. Desktop typecheck failed initially (`Cpu` unused import in `Sidebar.tsx`, wrong relative import in `SettingsPage.tsx`); fixed; typecheck now passes.
2. Desktop tests initially failed because Testing Library auto-cleanup was not registered and the jsdom `Response` mock did not match; added `afterEach(cleanup)` in `src/test/setup.ts` and a plain `fetch` mock; 6 tests pass.
3. Backend ruff flagged import-order in `tests/test_phase0.py`; added `known-first-party = ["app"]` under `[tool.ruff.lint.isort]`; ruff passes.
4. Android first build attempt failed: Kotlin 2.5.0 requires Gradle ≥ 8.14 (wrapper was 8.13) → wrapper updated to 8.14.4 (Gradle 8.13 not used). Second attempt with latest AndroidX failed `checkDebugAarMetadata`: Compose BOM 2026.12.00 (Compose 1.13.1 / Material3 1.5.0), core-ktx 1.20.0 and lifecycle 2.11.1 require `compileSdk 37` + AGP 9.1.0. Instead of upgrading the system SDK/AGP without approval, AAR metadata was inspected and the newest API-36/AGP-8.13-compatible line was pinned: Compose BOM 2026.06.01 (Compose 1.11.4, Material3 1.4.0), core-ktx 1.18.0, lifecycle 2.10.0, activity-compose 1.12.4. Third build: `BUILD SUCCESSFUL`, unit tests passed, APK produced.
5. First full Tauri release build attempt exceeded the 15-minute background command limit during final crate compilation (killed by timeout, not a code error); re-run with the then-warm release cache finished in 13m 16s and produced the exe and NSIS installer.
6. GitHub Actions CI first run (`51984436038`, commit `acfe74d`) failed in the `android-debug-apk` job: `./gradlew: Permission denied` (exit 126) because the Gradle wrapper script was stored with Git mode `100644` (Windows checkout). Fixed with `git update-index --chmod=+x apps/android/gradlew` (`100644 → 100755`) in commit `a753cbc`; re-run `51984812844` passed all 4 jobs and uploaded the debug APK artifact. The other three jobs passed on the first run.

## 4. Files Created

```text
.github/workflows/ci.yml
backend/pyproject.toml
backend/requirements-dev.txt
backend/requirements.lock
backend/app/__init__.py
backend/app/main.py
backend/app/core/__init__.py
backend/app/core/config.py
backend/app/core/logging.py
backend/app/core/redaction.py
backend/tests/test_phase0.py
apps/desktop/package.json
apps/desktop/pnpm-lock.yaml
apps/desktop/pnpm-workspace.yaml
apps/desktop/tsconfig.json
apps/desktop/tsconfig.app.json
apps/desktop/tsconfig.node.json
apps/desktop/vite.config.ts
apps/desktop/eslint.config.js
apps/desktop/index.html
apps/desktop/src/main.tsx
apps/desktop/src/App.tsx
apps/desktop/src/App.test.tsx
apps/desktop/src/vite-env.d.ts
apps/desktop/src/styles/tokens.css
apps/desktop/src/lib/api.ts
apps/desktop/src/lib/queryClient.ts
apps/desktop/src/lib/status.ts
apps/desktop/src/store/uiStore.ts
apps/desktop/src/components/ui/Button.tsx
apps/desktop/src/components/ui/StatusDot.tsx
apps/desktop/src/components/layout/Sidebar.tsx
apps/desktop/src/components/layout/MainWorkspace.tsx
apps/desktop/src/components/layout/ChatPanel.tsx
apps/desktop/src/pages/HomePage.tsx
apps/desktop/src/pages/PlaceholderPage.tsx
apps/desktop/src/pages/SettingsPage.tsx
apps/desktop/src/pages/pageRegistry.ts
apps/desktop/src/test/setup.ts
apps/desktop/src-tauri/Cargo.toml
apps/desktop/src-tauri/Cargo.lock
apps/desktop/src-tauri/build.rs
apps/desktop/src-tauri/tauri.conf.json
apps/desktop/src-tauri/capabilities/default.json
apps/desktop/src-tauri/icons/32x32.png
apps/desktop/src-tauri/icons/128x128.png
apps/desktop/src-tauri/icons/128x128@2x.png
apps/desktop/src-tauri/icons/icon.png
apps/desktop/src-tauri/icons/icon.ico
apps/desktop/src-tauri/src/main.rs
apps/desktop/src-tauri/src/lib.rs
apps/android/settings.gradle.kts
apps/android/build.gradle.kts
apps/android/gradle.properties
apps/android/gradle/libs.versions.toml
apps/android/gradle/wrapper/gradle-wrapper.jar
apps/android/gradle/wrapper/gradle-wrapper.properties
apps/android/gradlew
apps/android/gradlew.bat
apps/android/app/build.gradle.kts
apps/android/app/proguard-rules.pro
apps/android/app/src/main/AndroidManifest.xml
apps/android/app/src/main/java/ai/mragentic/companion/MainActivity.kt
apps/android/app/src/main/java/ai/mragentic/companion/ui/AppShell.kt
apps/android/app/src/main/java/ai/mragentic/companion/ui/theme/Theme.kt
apps/android/app/src/main/java/ai/mragentic/companion/ui/screens/ShellScreens.kt
apps/android/app/src/main/res/drawable/ic_launcher_foreground.xml
apps/android/app/src/main/res/drawable/ic_nav_home.xml
apps/android/app/src/main/res/drawable/ic_nav_chat.xml
apps/android/app/src/main/res/drawable/ic_nav_tasks.xml
apps/android/app/src/main/res/drawable/ic_nav_settings.xml
apps/android/app/src/main/res/mipmap-anydpi-v26/ic_launcher.xml
apps/android/app/src/main/res/values/strings.xml
apps/android/app/src/main/res/values/colors.xml
apps/android/app/src/main/res/values/themes.xml
apps/android/app/src/test/java/ai/mragentic/companion/ui/AppDestinationTest.kt
scripts/setup-backend.ps1
scripts/dev-backend.ps1
scripts/test-backend.ps1
scripts/dev-desktop.ps1
scripts/build-desktop.ps1
scripts/build-android.ps1
scripts/validate.ps1
shared/contracts/README.md
Documents/phases/phase-00.md
```

Local-only (Git-ignored, not tracked): `backend/.venv/`, `apps/desktop/node_modules/`, `apps/desktop/dist/`, `apps/desktop/src-tauri/target/`, `apps/desktop/src-tauri/gen/`, `apps/android/.gradle/`, `apps/android/build/`, `apps/android/app/build/` (including the debug APK).

## 5. Files Modified

- `plan/DECISION_LOG.md` — D-028 recorded (done during planning approval), plan-approval note, effect bullets for D-027 execution start and D-028.
- `Documents/DECISIONS.md` — D-028 recorded.
- `plan/PHASE_BREAKDOWN.md` — status changed to Phase 0 IN PROGRESS/executed; Android task, validation and exit gate updated for D-028 APK-first verification.
- `plan/stage1/STAGE1_REVISED_PLAN.md` — header notes Phase 0 start + D-028; S1–S6 remain NOT RUN.
- `README.md`, `Documents/DOCUMENT.md`, `Documents/PROJECT_STATUS.md`, `Documents/PHASE_TRACKER.md`, `Documents/CHANGELOG.md`, `Documents/TECHNOLOGY_INVENTORY.md`, `Documents/LICENSE_REGISTRY.md`, `Documents/API_DOCUMENTATION.md`, `Documents/DATABASE_DOCUMENTATION.md`, `Documents/TEST_REPORT.md`, `Documents/SECURITY_REPORT.md`, `Documents/DEPLOYMENT_GUIDE.md`, `Documents/README.md` — updated for Phase 0 state, dependencies, validation evidence and known issues.

## 6. Dependencies

All direct dependencies are permissively licensed (MIT / Apache-2.0 / BSD / ISC) and pinned; full details and audit notes in `Documents/LICENSE_REGISTRY.md` §2 and exact versions in `Documents/TECHNOLOGY_INVENTORY.md` §2.1.

- **Backend (Python 3.12):** fastapi 0.168.5, uvicorn 0.58.0, pydantic 2.14.4, pydantic-settings 2.16.4, pytest 9.2.0, httpx 0.29.0, ruff 0.17.8 + 20 transitive packages (`requirements.lock`). Transitive `certifi` is MPL-2.0.
- **Desktop frontend (pnpm):** react/react-dom 19.3.1, @tanstack/react-query 5.108.10, zustand 5.1.1, lucide-react 1.96.0, @radix-ui/react-slot 1.5.5, @radix-ui/react-tooltip 1.5.2, class-variance-authority 0.7.1, clsx 2.1.1, tailwind-merge 3.7.3, @tauri-apps/api 2.13.0 + dev tooling (TypeScript 6.0.3, Vite 8.4.6, Tailwind 4.3.5, @tauri-apps/cli 2.13.1, Vitest 5.1.2, jsdom 31.3.0, Testing Library, ESLint 10.17.0, typescript-eslint 8.77.0, @types/*). Transitive: 2 MPL-2.0 (lightningcss, build-only), 1 CC-BY-4.0 (caniuse-lite data, build-only).
- **Desktop Rust host:** tauri 2.13.1, tauri-build 2.8.1, serde 1, serde_json 1 + 378 packages in `Cargo.lock`; 5 transitive MPL-2.0 crates (cssparser, cssparser-macros, dtoa-short, option-ext, selectors); `r-efi` dual/triple-licensed (permissive option).
- **Android:** Gradle 8.14.4, AGP 8.13.2, Kotlin 2.5.0, Compose BOM 2026.06.01 (Compose 1.11.4, Material3 1.4.0), core-ktx 1.18.0, lifecycle-runtime-ktx 2.10.0, activity-compose 1.12.4 (Apache-2.0), JUnit 4.13.2 (EPL-1.0, test-only).

No unapproved global tools were installed; Gradle 8.14.4 was downloaded by the committed wrapper; JS packages live in `apps/desktop/node_modules`; Python packages live in the ignored venv.

## 7. Technical Decisions

- D-020 (earlier UI plan retained), D-015 (English-only UI), D-016 (repo layout), D-021 (permanent engineering rules), D-027 (planning baseline approved; Phase 0 started), D-028 (APK-first Android verification).
- **Python project layout:** plain `backend/` package with `pyproject.toml` (Apache-2.0, Python `>=3.12,<3.13`); venv at `backend/.venv`; direct requirements pinned, full freeze committed as `requirements.lock`; settings read only `MR_AGENTIC_*` env vars and exclude secrets; redaction applied to logs at the handler level.
- **TypeScript 6.0.3 instead of a newer major:** typescript-eslint 8.77.0 peer range requires `<6.1.0`; TypeScript 6.0.3 keeps lint/type tooling consistent.
- **UI choices:** shadcn-style small components (`Button` via CVA + Radix Slot, `StatusDot` with text labels for accessibility) instead of pulling the full shadcn CLI; dark theme baseline only; real backend health via TanStack Query; all future features labelled planned with no simulated data.
- **Tauri host minimal:** only `get_app_info` command; window 1440×900 (min 1024×640); NSIS installer target; `@tauri-apps/cli` installed as local devDependency (no global install); placeholder icons are project-owned generated shapes.
- **Android toolchain matrix:** Kotlin 2.5.0 requires Gradle ≥ 8.14, so wrapper 8.14.4; AGP 8.13.2 + SDK 36 kept; AndroidX pinned to API-36-compatible releases based on AAR metadata (Compose UI 1.12.1 requires SDK 37/AGP 9.1). `minSdk 26`, `compileSdk`/`targetSdk` 36, Java 17 bytecode target built with JDK 21. Bottom-nav shell with Home/Chat/Tasks/Settings; pairing UI arrives with Phase 7.
- **CI:** workflow mirrors local checks; verified on GitHub (run `51984812844` passed after making the Gradle wrapper executable in Git). CI runs differ from local in that Android runs on `ubuntu-latest` and Rust check on `windows-latest`; all passed.

## 8. Testing Results

Real commands and outputs (also recorded in `Documents/TEST_REPORT.md` §5):

| Check | Command | Result |
|---|---|---|
| Backend lint | `scripts\test-backend.ps1` → `ruff check app tests` | **PASSED** — `All checks passed!` |
| Backend tests | `pytest` (in `backend/`) | **PASSED** — 6 passed, 1 warning (`StarletteDeprecationWarning`: httpx with starlette TestClient suggests `httpx2`) |
| Live backend smoke | uvicorn on `127.0.0.1:8000` + `GET /api/v1/health` | **PASSED** — HTTP 200 `{"status":"ok","app":"MR.Agentic AI","version":"0.1.0","environment":"development"}`; allowed Origin `http://127.0.0.1:5173` echoed; `http://evil.example` got no `Access-Control-Allow-Origin`; unknown path → 404 |
| Desktop typecheck | `pnpm typecheck` | **PASSED** |
| Desktop lint | `pnpm lint` | **PASSED** (0 errors/warnings) |
| Desktop unit tests | `pnpm test` (Vitest, jsdom) | **PASSED** — 6 tests (3-panel layout + online state, offline state, placeholder navigation, Settings full-page, disabled chat/no fake messages, sidebar collapse) |
| Desktop frontend build | `pnpm build` | **PASSED** — 2336 modules; `dist/assets/index-*.js` 355.65 kB (gzip 112.80 kB), CSS 22.36 kB |
| Rust host check | `cargo check` (in `src-tauri`) | **PASSED** — exit 0 |
| Tauri production build + NSIS | `scripts\build-desktop.ps1` | **PASSED** — release exe 8,736,256 bytes + NSIS installer `MR.Agentic AI_0.1.0_x64-setup.exe` 1,974,713 bytes (1.88 MiB) |
| Desktop launch smoke | Start built `mr-agentic-ai.exe` with backend running | **PASSED** — process alive after 4 s, `Responding=True`, window title `MR.Agentic AI` |
| Android JVM unit tests | `gradlew testDebugUnitTest` (inside `scripts\build-android.ps1`) | **PASSED** — 2 tests, 0 failures, 0 errors, 0 skipped (`AppDestinationTest`) |
| Android debug APK | `gradlew --no-daemon testDebugUnitTest assembleDebug` | **PASSED** — `BUILD SUCCESSFUL in 12m 45s`; 11.1 MB APK; `apksigner verify` OK (debug certificate); aapt2 badging package/activity verified |
| Android package sanity | `aapt2 dump badging`, `apksigner verify --print-certs` | **PASSED** — `ai.mragentic.companion`, versionName 0.1.0, targetSdk 36, label `MR.Agentic AI`, launchable `MainActivity`; only permission in APK is the auto-generated `DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION` |
| `scripts\validate.ps1` | full local validation script (`powershell -ExecutionPolicy Bypass -File scripts\validate.ps1`) | **PASSED** — exit 0; all 11 `[PASS]` lines: backend lint and tests, desktop typecheck/lint/tests (6)/build, Android debug APK (`BUILD SUCCESSFUL in 1m 5s`, 45 up-to-date from warm cache; re-run after final doc updates `BUILD SUCCESSFUL in 56s`, exit 0), `.env` not tracked, `new app/`/`old file/` not tracked, assets media not tracked, no build artifacts tracked, secret scan; `Validation passed.` (full log details in `Documents/TEST_REPORT.md` §5) |
| Phase 0 docs consistency scan | read-only validator copy (generated dirs excluded) | **PASSED** — 131 files scanned, 62 local links, 0 broken; 0 secret patterns; 0 odd characters; `.env` 4 keys / 0 non-empty; `.env.example` 0 non-empty |
| Tauri dev mode (`scripts\dev-desktop.ps1`) | interactive GUI session | **NOT RUN** — not started interactively; the built release exe launch smoke passed |
| Android install/launch on Redmi 14C | sideload APK (D-028) | **NOT RUN** — debug APK built and verified; installing on the phone is left to the owner (no USB Debugging required) |
| GitHub Actions CI | push-triggered `.github/workflows/ci.yml` | **PASSED on re-run** — run `51984436038` (`acfe74d`): backend/desktop-frontend/rust-tauri-check passed, android-debug-apk failed (`./gradlew: Permission denied`, wrapper mode `100644`); fixed via executable bit (`a753cbc`); run `51984812844`: **success**, all 4 jobs passed, artifact `mr-agentic-ai-debug-apk` (11,146,363 bytes) uploaded |
| Stage 1 S1–S6 | live provider/voice/device spikes | **NOT RUN** — keys/samples/approvals still pending (unchanged) |

## 9. Known Issues

- Tauri window CSP is not configured yet (`"csp": null` in `tauri.conf.json`); harden and verify in Phase 1/2.
- Desktop launch smoke verified the process/window title, not pixel-level rendering; automated visual/pixel review is still manual (component tests cover roles and states).
- No app authentication/token yet: backend exposes only the read-only loopback health endpoint with explicit CORS origins (Phase 1–2 adds auth).
- `RedactingFilter` redacts message/args and pre-formatted `exc_text`; exception tracebacks formatted later by logging need redaction hardening in Phase 2.
- Backend test warning: FastAPI/Starlette deprecates `httpx` with `TestClient` and suggests `httpx2`; harmless now, revisit when FastAPI's test client guidance changes.
- Desktop `Sidebar` collapses via manual class toggling (width transition); richer responsive behavior and shadcn registry components can be added later when needed.
- Android: no instrumentation/Compose UI tests (JVM unit tests only); no on-device or emulator run in this phase; the APK is debug-signed (not for public distribution).
- `tauri dev` (`scripts\dev-desktop.ps1`) has not been executed interactively yet (the built release exe launch smoke passed; GitHub Actions CI is verified).
- `@tauri-apps/api` is installed and capabilities are configured, but the frontend does not call any Tauri command yet (`get_app_info` exists in Rust only).
- The first full Tauri release build takes well over 15 minutes on this 4-core laptop (incremental rebuilds are faster); use a long timeout for clean release builds.
- `pnpm-workspace.yaml` is pnpm 12 supply-chain metadata in a non-workspace app; harmless, keep it if pnpm regenerates it.

## 10. Remaining Work

- Owner: paste real keys into local `.env` (S1 live provider tests remain blocked); confirm D-024 and provide 30 Bengali voice samples; optionally sideload `app-debug.apk` on Redmi 14C and report result (the CI artifact `mr-agentic-ai-debug-apk` from run `51984812844` or the local debug APK can be used).
- Phase 1: SQLAlchemy 2 + Alembic + SQLite schema v1, auth token + Host/Origin guard, generated OpenAPI in `shared/contracts/`, error model, backend layout hardening, CSP decision.
- Later phases per `plan/PHASE_BREAKDOWN.md` (AI chat Phase 3, agent core Phase 4, memory/RAG Phase 5, Windows device Phase 6, Android LAN companion Phase 7, …).

## 11. Security Review

- Secret scan (script guard + external validator) found **0** real key patterns in tracked/candidate files; `.env` remains untracked (4 keys, 0 non-empty); `.env.example` placeholders empty.
- `.env`, `new app/`, `old file/`, `assets/` media, `node_modules`, `target`, `dist`, `.gradle`, `build`, `*.apk`, `.venv` excluded from Git (verified with `git check-ignore` / `git ls-files`).
- Backend binds loopback only via scripts; CORS allow-list without wildcard; no secrets in settings/health response; redaction helpers with tests.
- Android APK requests **no** permissions beyond the auto-generated dynamic-receiver permission; `allowBackup=false`; no API keys or network code on Android.
- Dependency audit recorded (direct permissive; transitive MPL-2.0 noted; no GPL/AGPL required); Gradle wrapper jar from official Gradle tag with recorded SHA-256; AndroidX versions checked against AAR metadata before install; no global software installed without approval.
- CI workflow uses least permission `contents: read`; executed on GitHub and passed on re-run (`51984812844`); first run exposed the non-executable wrapper mode, fixed in Git. Workflow actions are pinned to major tags (`actions/checkout@v4`, `setup-python@v5`, `setup-node@v4`, `setup-java@v4`, `pnpm/action-setup@v4`, `upload-artifact@v4`, `dtolnay/rust-toolchain@stable`); SHA pinning (`sha_pinning_required=false` currently) can be added later.
- Residual risks/known gaps listed in §9 (CSP null, no API auth yet, traceback redaction, debug-signed APK only, operator downloads: Gradle wrapper 8.14.4, NSIS 3.13, JS/Python packages).

## 12. Git Status

- Branch: `main`; base commit before Phase 0: `5f3a181` (`docs(repo): record planning baseline push verification`).
- Phase 0 implementation commit: `acfe74de738ab08b77b0734c4242a4babdbf217b` — `feat(phase0): add executable shell, backend skeleton and debug APK build` (102 files changed, 11,612 insertions, 270 deletions), validated then pushed to `origin/main`.
- CI fix commit: `a753cbc8a265f3aaa0583eefd38088a5fa61b019` — `fix(ci): mark Android Gradle wrapper executable for Linux runners` (mode `100644 → 100755` on `apps/android/gradlew`), pushed to `origin/main`; GitHub Actions run `51984812844` on this commit passed all 4 jobs.
- Validation record commit: `docs(phase0): record Phase 0 validation, CI verification and push` (pushed to `origin/main`; documented in `Documents/TEST_REPORT.md` §6).
- Push verification (`git fetch origin` + `git ls-tree -r --name-only origin/main`, 2026-12-26): **139 files** on remote; top level `.env.example`, `.github`, `.gitignore`, `Documents`, `LICENSE`, `README.md`, `apps`, `assets`, `backend`, `plan`, `scripts`, `shared`; **no `.env`, `new app/`, `old file/`, `assets/` media, APK, exe or build/dependency folders** on remote. Full evidence: `Documents/TEST_REPORT.md` §6.

---

## 13. Change Record — D-029 UI redesign aligned with owner-provided designs (2026-12-27)

> **বাংলা সারসংক্ষেপ:** ২০২৬-১২-২৭-এ মালিক `new app/` ফোল্ডারে দেওয়া ডিজাইনের মতো Desktop ও Android UI তৈরি করতে বলেছেন এবং Settings আলাদা পেজ হিসেবে খুলতে বলেছেন। এটি D-029 হিসেবে নথিভুক্ত। Backend-এ কোনো পরিবর্তন হয়নি, নতুন Dependency/অনুমতি যোগ হয়নি, `new app/`-এর কোনো ছবি বা ফাইল Repository-তে কপি করা হয়নি। ডিজাইনের ডেমো ডেটা (Billing, ভুয়া usage/charts, ডেমো এজেন্ট) বাস্তব হিসেবে দেখানো হয়নি — সবই সৎভাবে planned / excluded / local-only। Desktop-এ Vitest ১১টি, Android-এ JVM টেস্ট ৮টি PASS, Debug APK ও Desktop EXE/NSIS Installer পুনর্নির্মিত, `validate.ps1` PASS; Push ও CI ফলাফল `Documents/TEST_REPORT.md` §7.3-এ।

### 13.1 Trigger & scope

- Owner request 2026-12-27: rebuild the desktop + Android UI to match the designs in local `new app/stitch_mr.agentic_ai_workspace/`; **Settings must open as a separate page**. Recorded as **D-029** in `plan/DECISION_LOG.md` (v0.4) and `Documents/DECISIONS.md`.
- Scope: presentation/shell layer only — desktop React shell (`apps/desktop/src/`), Android Compose shell (`apps/android/app/src/main/`), unit tests, resources (vector drawables, colors/themes) and documentation. **No backend, Tauri Rust host, Gradle/package dependency, manifest permission, CI workflow or script change.** No new dependency was added (existing license audit in `Documents/LICENSE_REGISTRY.md` remains valid).

### 13.2 What changed

- **Desktop**
  - `src/styles/tokens.css`: monochrome gray + violet tokens (base `#262626`, sidebar/panel `#2D2D2D`, elevated `#363636`, selected/outline `#414141`, strong `#525252`, text `#F5F5F5`, secondary `#A8A8A8`, accent `#8B5CF6`/`#7C3AED`, success/warning/error/idle), Inter/Noto Sans Bengali/JetBrains Mono fallback stacks (no web fonts), reduced-motion aware idle animation.
  - `src/store/uiStore.ts`: `PageId` expanded to 16 feature pages (no `'settings'` page); new `HomeTab`, `settingsOpen`, `settingsSection`, `recentPages` (max 3) with setters.
  - `src/App.tsx`: when `settingsOpen` is true, renders **only** `SettingsPage` (workspace hidden, separate full-window page); otherwise Sidebar + Main workspace + AI Chat.
  - `src/components/layout/Sidebar.tsx`: 258 px / 68 px collapsed; brand "A" + real backend status; "Search features..." filter; sections Workspace / Productivity / Autonomous / Devices & System; Recents; footer Settings + Account Settings.
  - `src/pages/HomePage.tsx`: top bar "Companion · Idle" + disabled Start / Pause / Stop; tabs Agent Status / Anime Assistant / Office Room; Bengali H1 "MR.Agentic AI মেইন ওয়ার্কস্পেস" + Bengali greeting (`lang="bn"`, limited D-015 exception); Current Running Task (Idle, 0%, Phase 4 note); quick actions to placeholder pages; 2×2 cards — System Status (real `GET /api/v1/health` via `src/lib/useBackendHealth.ts`), Model ("Not configured"), Tokens ("Not available"), offline alert; real Recent Activities (from `recentPages`) and empty Notifications; honest Anime/Office placeholder panels.
  - `src/components/layout/MainWorkspace.tsx`, `src/pages/PlaceholderPage.tsx`, `src/components/layout/ChatPanel.tsx`: restyled headers with Back-to-Home + fullscreen, restyled honest "Not available yet" pages, restyled Chat panel (400/432 px) with "No AI provider configured" and disabled Voice / Agent selector / New chat / History / Terminal / attach / Send; Bengali composer placeholder (`lang="bn"`).
  - `src/pages/settingsRegistry.ts` (new): 11 groups / 43 entries with `planned` / `excluded` / `local` statuses and honest subtitles (shared IDs with Android).
  - `src/pages/SettingsPage.tsx`: standalone full-window Settings — 320 px `Settings sidebar`, "No changes saved", Back to workspace, live search, grouped entries, count footer; content pane with status badge, title, subtitle, Current status details, read-only/local-state note, API-key handling note; live `SystemHealthPanel` for System health (real health query + refresh + `GET /api/v1/health`) and `AppearancePanel` for Appearance (real token swatches). No editable control for any unbuilt feature.
  - `src/pages/pageRegistry.ts`: feature pages list updated (no Settings nav item; Workflows, Automation Studio, Security Center added as honest placeholders).
- **Android**
  - `ui/theme/Theme.kt`, `res/values/themes.xml`, `res/values/colors.xml`: monochrome + violet tokens mirroring desktop.
  - New vector drawables (project-owned): `ic_nav_agents.xml`, `ic_nav_terminal.xml`, `ic_arrow_back.xml`, `ic_search.xml`, `ic_companion_placeholder.xml`, `ic_expand.xml`.
  - `ui/AppShell.kt`: bottom navigation **Workspace / AI Chat / Agents / Terminal** (`AppDestination`); Settings is no longer a tab; gear opens Settings as a separate full screen (`rememberSaveable`, `BackHandler`, bottom bar hidden).
  - `ui/SettingsCatalog.kt` (new): 11 groups / 43 items, `SettingStatus { PLANNED, EXCLUDED, LOCAL }`, `filter`, `findItem`, `groupTitle`, `itemCount`.
  - `ui/components/Common.kt` (new): `StatusPill`, `InfoCard`, `BrandMark`.
  - `ui/screens/ShellScreens.kt`: `WorkspaceScreen` rebuilt (top bar brand + "Not paired" pill + settings gear; tabs Status / Anime / Office Room; Idle pill + disabled Start/Pause/Stop; ring avatar placeholder `ic_companion_placeholder`; Bengali H1 + greeting; Current Task card; state chips; 2×2 overview cards using honest states only); honest `ChatScreen`, `AgentsScreen`, `TerminalScreen`.
  - `ui/screens/SettingsScreen.kt` (new): category list + detail, search, local-only "Local workspace" card (honest replacement for the design's fake profile), status badge (local entries show their real badge text such as "Live", "Dark theme active", "Local only"), read-only/local note, API-key note, back handling detail → list → workspace.
- **Tests**
  - `apps/desktop/src/App.test.tsx`: rewritten to **11 tests** (was 6).
  - `apps/android/.../ui/AppDestinationTest.kt`: rewritten to 3 tests; `SettingsCatalogTest.kt` (new): 5 tests.
- **Not included on purpose:** design demo values (Claude 3.7, Builder v2.4, 98.6%, 12.4k tokens, Mahmudul Hasan / Pro Plan, Billing/Subscription, demo charts/agents/notifications); `new app/` reference images; any fake pairing, chat, agent, terminal or billing feature.

### 13.3 Files

Modified — desktop: `apps/desktop/src/App.tsx`, `App.test.tsx`, `components/layout/{ChatPanel,MainWorkspace,Sidebar}.tsx`, `pages/{HomePage,PlaceholderPage,SettingsPage,pageRegistry}.ts(x)`, `store/uiStore.ts`, `styles/tokens.css`. Android: `apps/android/app/src/main/java/ai/mragentic/companion/ui/{AppShell.kt,screens/ShellScreens.kt,theme/Theme.kt}`, `apps/android/app/src/main/res/values/{colors,themes}.xml`, `apps/android/app/src/test/java/ai/mragentic/companion/ui/AppDestinationTest.kt`.
Added — desktop: `apps/desktop/src/lib/useBackendHealth.ts`, `apps/desktop/src/pages/settingsRegistry.ts`. Android: `ui/SettingsCatalog.kt`, `ui/components/Common.kt`, `ui/screens/SettingsScreen.kt`, `res/drawable/{ic_arrow_back,ic_companion_placeholder,ic_expand,ic_nav_agents,ic_nav_terminal,ic_search}.xml`, `src/test/.../ui/SettingsCatalogTest.kt`.
Docs — `plan/DECISION_LOG.md`, `plan/UI_DESIGN_SPEC.md`, `plan/PROJECT_PLAN.md`, `plan/PHASE_BREAKDOWN.md`, `Documents/DECISIONS.md`, `Documents/CHANGELOG.md`, `Documents/PROJECT_STATUS.md`, `Documents/PHASE_TRACKER.md`, `Documents/DOCUMENT.md`, `Documents/TEST_REPORT.md` (§7), `Documents/SECURITY_REPORT.md`, `Documents/DEPLOYMENT_GUIDE.md`, `Documents/TECHNOLOGY_INVENTORY.md`, `Documents/README.md`, `README.md`, `Documents/phases/phase-00.md` (this section).

### 13.4 Validation (real results — full table in `Documents/TEST_REPORT.md` §7.1)

- Desktop: `pnpm typecheck` PASSED; `pnpm lint` PASSED; `pnpm test` PASSED **11/11** (8.17 s); `pnpm build` PASSED (2338 modules; JS 396.30 kB gzip 124.08 kB; CSS 21.69 kB gzip 5.23 kB); `scripts\build-desktop.ps1` PASSED — release exe 8,745,984 bytes, NSIS installer `MR.Agentic AI_0.1.0_x64-setup.exe` 1,984,788 bytes (1.89 MiB), `Finished release profile [optimized] target(s) in 2m 30s`.
- Desktop visual review (manual, headless Edge via CDP, Vite dev server + local backend): Home (backend Online), Settings Account, Settings System Health (live data), Settings Appearance, Device placeholder inspected; ports closed afterwards. Not a pixel-diff test.
- Android: `scripts\build-android.ps1` PASSED — `BUILD SUCCESSFUL in 1m 37s`; JVM tests **8/8** (`AppDestinationTest` 3, `SettingsCatalogTest` 5); APK 12,079,682 bytes, SHA-256 `9FDE5A858F1820B97F64CA7D89FF34305A0136231780ECE696393B4BA78F6090`; `aapt2` badging unchanged (package `ai.mragentic.companion`, versionName 0.1.0, targetSdk 36, only auto-generated dynamic-receiver permission); `apksigner verify` OK (debug cert).
- Backend: unchanged — `ruff` clean, `pytest` 6 passed (1 warning).
- `scripts\validate.ps1` PASSED (exit 0, all 11 `[PASS]` lines, `Validation passed.`, Android rebuild `BUILD SUCCESSFUL in 53s` warm cache); docs validator PASSED (143 files, 62 links, 0 broken; 0 secrets; 0 odd chars; `.env` 4 keys / 0 non-empty).
- Push & GitHub Actions CI results: see §13.5 (added by the docs record commit) and `Documents/TEST_REPORT.md` §7.3.

### 13.5 Git & CI record — D-029

- Branch `main`; previous HEAD / `origin/main` before this change: `e84c1719c1d5cb8661b4bd6bb261d7c8968ae465` (Phase 0 validation record).
- D-029 implementation commit: `72e53c0af72e8ec68e3fc66d8fa969c4ab9c6af1` — `feat(ui): align desktop and Android UI with approved workspace designs` (45 files changed, 4,241 insertions, 872 deletions; 12 added files), pushed to `origin/main`.
- Push verification (`git fetch origin` + `git ls-tree -r --name-only origin/main`, 2026-12-27): **151 files** on remote (was 139; +12 new files: 2 desktop + 10 Android); top level `.env.example`, `.github`, `.gitignore`, `Documents` (17), `LICENSE`, `README.md`, `apps` (77), `assets` (5 READMEs only), `backend` (10), `plan` (29), `scripts` (7), `shared` (1); **0 forbidden matches** — no `.env`, `new app/`, `old file/`, `assets/` media, APK, exe or build/dependency folders on remote. Full evidence: `Documents/TEST_REPORT.md` §7.3.
- GitHub Actions CI run on `72e53c0`: run `52075740436` (`https://github.com/usajib164-cloud/mr-agentic-ai/actions/runs/52075740436`) — conclusion **success**, all 4 jobs passed (`backend`, `desktop-frontend` 33s, `android-debug-apk` 2m37s, `rust-tauri-check`); artifact `mr-agentic-ai-debug-apk` uploaded (11,243,502 bytes, id 17962850927).
- Docs record commit `docs(phase0): record D-029 UI redesign validation, push and CI` pushed to `origin/main`; final HEAD hash verified with `git log -1` / `git ls-remote origin refs/heads/main`.

### 13.6 Remaining work / NOT RUN (honest list)

- Not run: Redmi 14C APK sideload/launch (owner action, optional, D-028); Android emulator / Compose UI / instrumentation tests; interactive `tauri dev`; automated visual regression/pixel-diff tests; Tauri webview visual review; dependency vulnerability scanners; Stage 1 S1 live provider tests (blocked — local `.env` has 0 non-empty keys), S2 voice evaluation (blocked — 30 Bengali samples + D-024), S3–S6 (not run).
- Known limitations unchanged from §9; additionally, all later-phase pages/tabs are honest placeholders and the Settings catalogue is read-only (no persistence) until the respective phases build those features.

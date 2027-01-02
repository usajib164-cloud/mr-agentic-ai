# MR.Agentic AI — Deployment Guide

> **বাংলা সারসংক্ষেপ:** এই গাইডে Repository Setup, যাচাইকৃত Dev Environment এবং বাস্তব Run/Build কমান্ড আছে: Backend (FastAPI + SQLite Schema v1 + Alembic Migration + Contract Export), Desktop Shell (Tauri 2 + React) এবং Android Debug APK। Android APK সরাসরি ফোনে Sideload করা যায় — USB Debugging বাধ্যতামূলক নয় (D-028)। Phase 0-র Shell ও D-029 UI পুনর্নির্মাণের সাথে Phase 1-এ Backend Database Layer, Bearer-token Protected Local API ও Event Feed যোগ হয়েছে (`scripts\migrate.ps1`, `scripts\export-contracts.ps1`)। বর্তমান Build-এ AI Chat, Task Execution, Memory, Device Control বা Android Pairing এখনো নেই। নতুন Software অনুমতি ছাড়া Install করা যাবে না।

Last updated: 2026-12-27
Current status: **Phase 1 backend & database foundation validated locally** (SQLite schema v1, Alembic migrations, authenticated local API, contracts); desktop shell and Android shell unchanged from Phase 0/D-029 and re-verified as regression (debug APK builds). No AI/agent/device features yet.

## 1. Repository access

```powershell
git clone https://github.com/usajib164-cloud/mr-agentic-ai.git
```

Current local development root: `C:\MR.Agentic AI` (already connected to `origin`).

## 2. Hard rules

- **Never commit** `.env`, API keys, tokens, passwords, private voice recordings or `assets/` media files (media is Git-ignored by default, D-026).
- `new app/` and `old file/` are local-only (ignored by Git) — do not add them to version control.
- Build outputs (`backend/.venv`, `node_modules`, `dist`, `target`, Android `.gradle`/`build`/APK) are local-only and Git-ignored.
- `.env` already exists locally with empty placeholders (D-025) and is Git-ignored; the tracked template is `.env.example`.
- App UI language is English, except the Home hero heading/greeting which is Bengali as designed (D-029 limited exception to D-015); documentation is Bengali + English.
- No local AI models in V1: an online AI provider API key is needed for chat features. First supported providers (D-023): **Google Gemini, OpenRouter, OpenCode, Kilo Code** — the user freely chooses the model. Details: `plan/PROVIDER_INTEGRATION_PLAN.md`.
- Do not install software on the owner's PC without approval.

## 3. Verified dev environment (2026-12-26)

| Tool | Verified version |
|---|---|
| Windows | Windows 11 Pro 23H2 (build 22631), x64 |
| CPU / RAM / GPU | Intel Core i5-10310U / 15.8 GB / Intel UHD (no dedicated GPU); C: ~292.8 GB free |
| Git | 2.56.0 |
| GitHub CLI | 2.104.0 (logged in as `usajib164-cloud`) |
| Python | 3.12.10 (isolated venv `backend\.venv` created in Phase 0, ignored; `py` launcher default is 3.15 — always use explicit 3.12) |
| Node / pnpm | 26.13.1 / 12.15.0 (npm 11.20.0) |
| Rust | rustc/cargo 1.100.1 — standalone MSVC toolchain, `rustup` absent |
| Tauri CLI | `@tauri-apps/cli` 2.13.1 — installed locally in `apps/desktop` devDependencies (no global install) |
| MSVC / Windows SDK | MSVC 14.51.36231 (VS 18 Community + BuildTools) / Windows SDK 10.0.26100.0 |
| WebView2 Runtime | Installed — 159.0.4402.78 |
| Java | 21.0.12 LTS on PATH; JDK 21 at `C:\Program Files\Java\jdk-21.0.12`; `JAVA_HOME` unset in machine/user env (scripts set it) |
| Android SDK | `C:\Users\utente\AppData\Local\Android\Sdk`; platforms android-33…36; build-tools 35.0.0/36.0.0; adb 1.0.41; **no device attached at S0** |
| Android Gradle build | Gradle Wrapper 8.14.4 (downloads distribution on first run), AGP 8.13.2, Kotlin 2.5.0, compileSdk/targetSdk 36, minSdk 26 |
| Android test device | Redmi 14C, Android 16, 6 GB RAM (APK sideload per D-028; USB Debugging optional) |
| Godot | Not installed — Phase 9 only |

S0 evidence (read-only probe, 2026-12-26): `plan/stage1/results/S0/RESULTS.md` and `S0_RAW_PROBE.txt`.

## 4. Local setup, run and build (Phase 0 shells + Phase 1 backend)

All scripts are PowerShell scripts in `scripts\` (run from the repo root). They only use what is already installed and do not install global software.

### 4.1 Backend (Python 3.12 + FastAPI + SQLite)

```powershell
# One-time: create backend\.venv and install pinned dev dependencies
# (Phase 1 adds SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5 — D-031)
powershell -ExecutionPolicy Bypass -File scripts\setup-backend.ps1

# Apply database migrations to the configured database (also runs automatically on app startup)
powershell -ExecutionPolicy Bypass -File scripts\migrate.ps1
#   optional: scripts\migrate.ps1 --database-url "sqlite:///C:/temp/app.db" --backup-dir "C:/temp/backups"
#   existing database behind head -> integrity-checked backup first, then upgrade

# Start the local backend on http://127.0.0.1:8000 (Ctrl+C to stop)
powershell -ExecutionPolicy Bypass -File scripts\dev-backend.ps1

# Lint + tests (ruff + pytest; 81 tests after Phase 1)
powershell -ExecutionPolicy Bypass -File scripts\test-backend.ps1

# Regenerate shared\contracts (OpenAPI + event JSON Schemas) after changing routes/schemas/events
powershell -ExecutionPolicy Bypass -File scripts\export-contracts.ps1
```

- Health check (token-exempt, guarded by Host/Origin): `http://127.0.0.1:8000/api/v1/health` → `{"status":"ok","app":"MR.Agentic AI","version":"0.1.0","environment":"development","schema_version":"0001_initial"}`.
- **Database:** default `%LOCALAPPDATA%\MR.AgenticAI\data\app.db` (`MR_AGENTIC_DATABASE_URL` overrides); pre-migration backups default to a `backups\` folder next to the DB (`MR_AGENTIC_BACKUP_DIR` or `--backup-dir` overrides). Schema v1 details: `Documents/DATABASE_DOCUMENTATION.md`.
- **Authentication for the Phase 1 API:** every route except `GET /api/v1/health` requires `Authorization: Bearer <MR_AGENTIC_API_TOKEN>` (min 32 chars, read from the process environment). The backend does not load `.env` automatically — set the variable in the shell that starts Uvicorn, for example `$env:MR_AGENTIC_API_TOKEN = "<random 32+ chars>"`. The desktop shell still calls only the token-exempt health route; wiring authenticated calls into the UI is a later phase.
- **Settings** come only from `MR_AGENTIC_*` environment variables; provider API keys (`GEMINI_API_KEY`, `OPENROUTER_API_KEY`, `OPENCODE_API_KEY`, `KILO_API_KEY`, if present in the process environment) are only detected as `configured: true`, never returned, and no provider call is made in Phase 1.
- **OpenAPI docs UI is disabled** on the running app; the reference is `shared\contracts\openapi.yaml` and `Documents\API_DOCUMENTATION.md`.

### 4.2 Desktop shell (Tauri 2 + React + TypeScript)

```powershell
# One-time: install JS dependencies (local node_modules)
pnpm install --dir apps\desktop

# Run desktop app in development (start the backend in another terminal first)
powershell -ExecutionPolicy Bypass -File scripts\dev-desktop.ps1
#   -> runs: pnpm tauri dev (Vite dev server on http://127.0.0.1:5173 + Tauri window)

# Frontend-only checks
Set-Location apps\desktop
pnpm typecheck; pnpm lint; pnpm test; pnpm build
#   D-029: 11 Vitest/RTL tests cover the redesigned workspace, separate Settings page, real health and honest disabled states

# Production build: release exe + NSIS installer
powershell -ExecutionPolicy Bypass -File scripts\build-desktop.ps1
#   -> apps\desktop\src-tauri\target\release\mr-agentic-ai.exe
#   -> apps\desktop\src-tauri\target\release\bundle\nsis\MR.Agentic AI_0.1.0_x64-setup.exe
```

- A clean release build takes more than 15 minutes on the 4-core dev laptop; incremental builds are faster. Use `-NoBundle` for exe only.
- The desktop UI shows real backend status from `GET /api/v1/health`; without the backend it shows an honest **Offline** state with the start command.
- `scripts\dev-desktop.ps1` (Tauri dev) was NOT run interactively in Phase 0; the built release exe was launched with the backend running and verified (window title `MR.Agentic AI`, responding).

### 4.3 Android companion shell (debug APK, D-028)

```powershell
# Build JVM unit tests + installable debug APK (sets JAVA_HOME / ANDROID_HOME fallbacks)
powershell -ExecutionPolicy Bypass -File scripts\build-android.ps1
#   -> apps\android\app\build\outputs\apk\debug\app-debug.apk  (about 11 MB, debug-signed)
```

**Installing on the Redmi 14C without USB Debugging (D-028):**

1. Copy `app-debug.apk` to the phone (USB file transfer/MTP, cloud drive, or any local method) and open it on the phone.
2. Allow "Install unknown apps" for the file manager when Android asks; the package is `ai.mragentic.companion`, label `MR.Agentic AI`.
3. The Phase 0 app opens a Compose shell with bottom navigation **Workspace / AI Chat / Agents / Terminal** and a gear button that opens **Settings as a separate full screen**; it does not connect to Windows yet (Phase 7).
4. USB Debugging/ADB is optional only (`adb install` etc. when available); automated checks are the JVM unit tests (`gradlew testDebugUnitTest` — 8 tests: 3 navigation + 5 settings catalogue) and the APK badging/signature checks. No emulator run was performed.

- `local.properties` (SDK path) is not needed because `ANDROID_HOME` is set by the script; if you create one it is Git-ignored.
- AndroidX versions are pinned to the API-36/AGP-8.13-compatible line (see `Documents/LICENSE_REGISTRY.md` §2.4); newer AndroidX needs SDK 37 + AGP 9.1, which is not installed.

### 4.4 Full local validation before commit/push

```powershell
powershell -ExecutionPolicy Bypass -File scripts\validate.ps1
# Optional switches: -SkipAndroid  -SkipDesktopBuild
```

Runs backend ruff + pytest (81 tests); desktop typecheck + lint + vitest (11 tests) + production frontend build; Android `testDebugUnitTest assembleDebug`; and repository guards (`.env` untracked, `new app/`/`old file/` absent, assets media not tracked, build artifacts not tracked, secret-pattern scan).

### 4.5 CI workflow (GitHub Actions)

`.github/workflows/ci.yml` mirrors the local checks in four jobs: `backend` (ubuntu, Python 3.12, ruff + pytest), `desktop-frontend` (ubuntu, pnpm 12.15.0, Node 26, typecheck/lint/test/build), `android-debug-apk` (ubuntu, Temurin JDK 21, `./gradlew --no-daemon testDebugUnitTest assembleDebug`, uploads artifact `mr-agentic-ai-debug-apk`) and `rust-tauri-check` (windows-latest, `cargo check --locked`), with `permissions: contents: read`.

- **Verified on GitHub:** run `51984812844` on commit `a753cbc` passed all 4 jobs. The first run (`51984436038`, commit `acfe74d`) failed only in `android-debug-apk` because `apps/android/gradlew` was stored with Git mode `100644` on Windows (`Permission denied`); fixed by `git update-index --chmod=+x apps/android/gradlew` (`100755`). Keep the wrapper executable whenever it is regenerated: `git update-index --chmod=+x apps/android/gradlew`.
- The APK artifact from a successful CI run can be downloaded from the run page (Actions → CI → run → Artifacts) and sideloaded on the phone (D-028).
- After Phase 1 the backend job also installs SQLAlchemy/Alembic/PyYAML (pinned in `backend/requirements-dev.txt`, D-031) and runs the 81 backend tests including migration, constraint, auth, event and contract-drift tests.

## 5. Planned modules (not created yet)

```text
device_agents/       Windows device agent (Phase 6)
shared/contracts/    generated API + event contracts (Phase 1: openapi.yaml + event JSON Schemas, done)
backend/             Phase 1: SQLite schema v1, repositories, auth guard, local API, events (done);
                     later phases: providers/AI, agent core, memory, device APIs, Android LAN API
apps/desktop/        unchanged since Phase 0/D-029; grows in Phase 2+: authenticated API client, chat, tasks, device page
apps/android/        unchanged since Phase 0/D-029; grows in Phase 7: LAN pairing, chat, task status, Emergency Stop
```

## 6. Release & distribution (planned)

- Windows installer/artifacts via GitHub Releases.
- Android APK sideload (GitHub Releases; signed release build later); Play Store later.
- Every release requires passing tests, license/security checks and updated documentation.

## 7. Documentation to read before work

1. `Documents/PROJECT_STATUS.md`
2. `Documents/PHASE_TRACKER.md`
3. `Documents/DOCUMENT.md`
4. `plan/DECISION_LOG.md`
5. `plan/PROJECT_PLAN.md`
6. `plan/stage1/STAGE1_REVISED_PLAN.md`
7. `Documents/phases/phase-00.md`
8. `Documents/phases/phase-01.md`

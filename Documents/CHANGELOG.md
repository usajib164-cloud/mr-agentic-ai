# MR.Agentic AI — Changelog

All notable changes to this project are documented in this file.
Format based on Keep a Changelog. Project planning versioning starts at `0.1.0-docs`.

> **বাংলা নোট:** এই ফাইলে প্রকল্পের প্রতিটি উল্লেখযোগ্য পরিবর্তন তারিখসহ লেখা হয়। না-ঘটা কোনো কাজ এখানে লেখা হয় না।

## [Unreleased]

### Added — Phase 1: Backend & Database (2026-12-27)
- **Decisions:** D-030 (Phase 1 starts while Stage 1 S1–S6 stay open; UI design improvements deferred) and D-031 (Phase 1 backend dependencies: SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5; transitive Mako 1.4.3, MarkupSafe 3.0.4 — MIT/BSD-3-Clause, OSV.dev exact-version queries returned no advisories) recorded in `plan/DECISION_LOG.md` and `Documents/DECISIONS.md`.
- **Database layer (`backend/app/db/`, `backend/alembic/`):** SQLAlchemy 2.1.10 models for 25 tables + Alembic revisions `0000_base` and `0001_initial` (tables, FKs, CHECK/UNIQUE constraints, indexes, 3 FTS5 search tables `messages_fts`/`document_chunks_fts`/`notes_fts` with sync triggers, append-only triggers on `audit_log`/`task_events`, 4 seeded disabled providers). Engine PRAGMAs (`foreign_keys=ON`, `busy_timeout=5000`, `journal_mode=WAL`, `synchronous=NORMAL`); repositories for audit, settings, providers, conversations, messages, tasks, task events, approvals, remote commands; `app/db/migrate.py` with integrity-checked backup-before-migrate and CLI.
- **Local API (`backend/app/api/`, `backend/app/main.py`):** 21 operations on 15 paths under `/api/v1` — `GET /health` (now with `schema_version`), `GET /boot/status`, `POST /emergency-stop`, providers list/PATCH, settings GET/PATCH (4-key non-secret allowlist), conversations CRUD + messages, tasks create/list/detail/cancel/events, audit list, events history — plus `WS /api/v1/ws/events` (bearer header or first-frame auth, replay → `ready` → live, close codes 4401/4400/1013/1008). OpenAPI docs UI disabled on the running app.
- **Security baseline (`backend/app/security/guard.py`, `backend/app/core/`):** outermost `LocalApiGuardMiddleware` with Host allowlist, Origin allowlist, CORS preflight handling and constant-time bearer-token check (only `GET /api/v1/health` exempt); unified `ErrorEnvelope` with `X-Request-Id`; validation errors without echoed input; generic 500; redacting logging filter covering message, args, exception text/traceback and stack info.
- **Events (`backend/app/events/`):** persisted monotonic event sequence in `task_events`, Pydantic payload validation with wire aliases `from`/`to`, in-process `EventPublisher` with per-subscriber bounded queue, commit-before-publish (`commit_and_publish`), overflow sentinel. Phase 1 event types: `task.created`, `task.status_changed`, `chat.updated`, `emergency_stop`.
- **Contracts (`backend/app/contract_export.py`, `shared/contracts/`):** generated `openapi.yaml` (OpenAPI 3.1 with injected `bearerAuth` scheme and per-operation `security`) and JSON Schemas `events/envelope.schema.json`, `events/{task.created,task.status_changed,chat.updated,emergency_stop}.schema.json`; byte-for-byte drift test; `shared/contracts/README.md` rewritten.
- **Scripts:** `scripts/migrate.ps1`, `scripts/export-contracts.ps1` (plus existing scripts unchanged).
- **Tests (`backend/tests/`):** total **81 passing** (Phase 0: 6) — new `test_migrations.py` (6), `test_schema_constraints.py` (10), `test_audit_append_only.py` (5), `test_auth.py` (18), `test_events.py` (16), `test_api_domain.py` (15), `test_contracts.py` (5); `conftest.py` fixtures; `test_phase0.py` updated for the health `schema_version` and 403 `origin_not_allowed`.
- **Docs:** `Documents/phases/phase-01.md`; `API_DOCUMENTATION.md`, `DATABASE_DOCUMENTATION.md`, `SECURITY_REPORT.md`, `TEST_REPORT.md` (§8), `LICENSE_REGISTRY.md`, `TECHNOLOGY_INVENTORY.md`, `DEPLOYMENT_GUIDE.md`, `DOCUMENT.md`, `PROJECT_STATUS.md`, `PHASE_TRACKER.md`, `CHANGELOG.md`, `README.md`, `Documents/README.md`, `plan/PHASE_BREAKDOWN.md`, `plan/stage2/{API_CONTRACTS,DATABASE_SCHEMA}.md` updated. Desktop and Android source code unchanged.

### Changed — UI redesign aligned with owner-approved designs (D-029, 2026-12-27)
- **Decision D-029 recorded:** owner-provided designs in local `new app/stitch_mr.agentic_ai_workspace/` supersede D-020's visual direction; palette is monochrome gray + violet (`#262626` base, `#2D2D2D` sidebar/panel, `#363636` elevated, `#414141` selected/outline, `#F5F5F5`/`#A8A8A8` text, `#8B5CF6`/`#7C3AED` accent); the Home hero may use the designed Bengali heading/greeting (limited D-015 exception); no `new app/` media is copied.
- **Desktop shell (`apps/desktop/`)**: new design tokens (`tokens.css`), sidebar rebuilt (brand + real backend status, feature filter, Workspace/Productivity/Autonomous/Devices & System, Recents, Settings/Account Settings, collapse), `App.tsx` renders **Settings as a standalone full-window page** (`settingsOpen`) and otherwise Sidebar + Main workspace + AI Chat; Home rebuilt with Bengali hero, disabled Start/Pause/Stop, Agent Status / Anime Assistant / Office Room tabs, current-task card, quick actions and 2×2 cards using real backend health (`useBackendHealth`) / real Recents; Chat panel restyled with disabled honest controls; placeholder pages restyled; 16 placeholder/feature pages registered (Workflows, Automation Studio, Security Center added).
- **Desktop Settings (`settingsRegistry.ts`, `SettingsPage.tsx`)**: 11 groups / 43 entries mirroring the approved catalogue with honest statuses (`planned`, `excluded`, `local`); search across labels/descriptions; real System Health panel (`GET /api/v1/health`, refresh) and Appearance token panel; read-only notes; no simulated controls.
- **Android shell (`apps/android/`)**: monochrome + violet theme tokens (`Theme.kt`, `themes.xml`, `colors.xml`), bottom navigation changed to **Workspace / AI Chat / Agents / Terminal** with new vector icons, top-bar gear opens **Settings as a separate full screen** (`SettingsScreen.kt`, `SettingsCatalog.kt`, 11 groups / 43 items, search, local workspace card, list → detail, system back handling); Workspace rebuilt with tabs, Bengali hero, idle task card and honest 2×2 overview; AI Chat / Agents / Terminal are honest placeholders; Settings is no longer a bottom tab.
- **Tests**: desktop Vitest/RTL expanded 6 → **11 passing**; Android JVM tests expanded 2 → **8 passing** (`AppDestinationTest` 3, new `SettingsCatalogTest` 5); debug APK rebuilt (12,079,682 bytes, SHA-256 `9FDE5A858F1820B97F64CA7D89FF34305A0136231780ECE696393B4BA78F6090`, no new permissions).
- **Docs**: D-029 added to `plan/DECISION_LOG.md` (v0.4) and `Documents/DECISIONS.md`; `plan/UI_DESIGN_SPEC.md` updated to v0.2 with §11 implementation record; `Documents/phases/phase-00.md` §13 change record; `Documents/TEST_REPORT.md` §7; `PROJECT_STATUS.md`, `PHASE_TRACKER.md`, `DOCUMENT.md` (v0.4.0), `CHANGELOG.md`, `README.md`, `Documents/README.md`, `SECURITY_REPORT.md`, `DEPLOYMENT_GUIDE.md`, `TECHNOLOGY_INVENTORY.md` updated. No dependency added or changed.
- **Push & CI**: commit `72e53c0` (`feat(ui): align desktop and Android UI with approved workspace designs`, 45 files changed) pushed to `origin/main`; remote tree 151 files with 0 forbidden paths; GitHub Actions run `52075740436` **success** (all 4 jobs), artifact `mr-agentic-ai-debug-apk` (11,243,502 bytes) uploaded.

### Added — Phase 0: Development Foundation & UI Shell (2026-12-26)
- Backend skeleton (`backend/`): Python 3.12 FastAPI app factory with `GET /api/v1/health`, explicit-origin CORS (`GET` only, no credentials), `MR_AGENTIC_*` settings without secrets, secret redaction helpers + logging filter, pytest tests (6) and ruff config; pinned `requirements-dev.txt` + `requirements.lock`.
- Desktop shell (`apps/desktop/`): Tauri 2 + React 19 + TypeScript 6 + Vite 8 + Tailwind CSS 4; dark design tokens from `plan/UI_DESIGN_SPEC.md`; three-panel layout (collapsible sidebar, center workspace, honest disabled Chat panel); Home page with real backend health query (Checking/Online/Offline, app/version/environment, Refresh); honest "Not available yet" placeholder pages; full-page Settings shell; Vitest + Testing Library tests (6); ESLint flat config.
- Tauri host (`apps/desktop/src-tauri/`): `get_app_info` command (compile-time facts only), `core:default` capability, window 1440×900 (min 1024×640), NSIS bundle target, project-owned placeholder icons, committed `Cargo.lock`; release exe and NSIS installer build.
- Android shell (`apps/android/`): Kotlin 2.5.0 + Jetpack Compose (BOM 2026.06.01) with bottom navigation Home/Chat/Tasks/Settings and honest empty states; Gradle 8.14.4 wrapper, AGP 8.13.2, compileSdk/targetSdk 36, minSdk 26; no permissions requested; JVM unit tests (2); installable **debug APK** (D-028, debug-signed, signature/badging verified).
- Scripts (`scripts/`): `setup-backend.ps1`, `dev-backend.ps1`, `test-backend.ps1`, `dev-desktop.ps1`, `build-desktop.ps1`, `build-android.ps1`, `validate.ps1`.
- `shared/contracts/README.md` placeholder; `.github/workflows/ci.yml` CI workflow (4 jobs, `permissions: contents: read`, debug APK artifact upload); verified on GitHub run `51984812844` (all 4 jobs passed; first run `51984436038` exposed the non-executable `gradlew` mode, fixed in `a753cbc`).
- Decision **D-028** recorded (APK-first Android verification without requiring USB Debugging) + owner approval to start implementation from Phase 0 (2026-12-26).
- Phase 0 documentation: `Documents/phases/phase-00.md` (COMPLETED), updated `Documents/TEST_REPORT.md` §5, `SECURITY_REPORT.md`, `TECHNOLOGY_INVENTORY.md`, `LICENSE_REGISTRY.md` (full Phase 0 dependency audit), `DEPLOYMENT_GUIDE.md`, `API_DOCUMENTATION.md`, `DATABASE_DOCUMENTATION.md`, `DOCUMENT.md` v0.3.0, `PROJECT_STATUS.md`, `PHASE_TRACKER.md`, `README.md`.
- Dependency license audit (2026-12-26): Python direct/transitive metadata, pnpm 262 package entries, 378 Cargo lock packages, Android POMs/AAR metadata; transitive MPL-2.0 and build-only CC-BY-4.0 entries recorded; no GPL/AGPL required.

### Changed — Phase 0
- `plan/PHASE_BREAKDOWN.md`, `plan/DECISION_LOG.md`, `plan/stage1/STAGE1_REVISED_PLAN.md` updated for Phase 0 execution status, D-028 and Android compatibility pin note.
- AndroidX versions pinned to the API-36 / AGP 8.13-compatible line (Compose BOM 2026.06.01, core-ktx 1.18.0, lifecycle 2.10.0, activity-compose 1.12.4) after AAR metadata check; Gradle wrapper 8.14.4 (Kotlin 2.5.0 needs ≥ 8.14); no system SDK/AGP upgrade installed.

### Added — planning baseline (2026-12-26)
- `assets/` folder structure for project media (D-026): `assets/README.md` plus `windows/`, `android/`, `branding/`, `voice-samples/` READMEs; provenance register and rules; media files ignored by default.
- `assets/voice-samples/README.md` — proposed D-024 location and requirements for the owner's 30 Bengali voice samples (location still awaiting confirmation).
- `.env.example` — tracked template for the four provider keys (empty placeholders), and a local Git-ignored `.env` created with empty placeholders (D-025).
- `plan/PROVIDER_INTEGRATION_PLAN.md` — provider integration plan for Google Gemini, OpenRouter, OpenCode and Kilo Code; free model choice, model picker rules, error normalization, key security and S1 verification matrix.
- `plan/stage2/` architecture design baseline (drafts, not implemented, pending approval): `README.md`, `ARCHITECTURE.md`, `DATABASE_SCHEMA.md`, `AGENT_ARCHITECTURE.md`, `SECURITY_ARCHITECTURE.md`, `DEVICE_COMMUNICATION.md`, `API_CONTRACTS.md`, `ADR_LOG.md` (ADR-001…ADR-010).
- `plan/UI_DESIGN_SPEC.md` — consolidated UI/UX specification from the earlier UI plan (`Home.md`, `text 1.txt`, screenshots) with V1 page availability, Settings mapping, approval UX and Android screens.
- `plan/PHASE_BREAKDOWN.md` — detailed Phase 0–7 tasks, planned files, candidate dependencies, tests and exit gates.
- `plan/stage1/results/S0/RESULTS.md` + `S0_RAW_PROBE.txt` — read-only environment probe results (WebView2, MSVC/Windows SDK, Rust standalone, Node/pnpm, Python 3.12 venv, Java 21, Android SDK; no device attached; Tauri CLI not installed).
- Decisions recorded: D-023 (four providers + free model choice), D-025 (local `.env` + template), D-026 (assets folder), D-027 (planning before code). D-024 remains pending.

### Changed
- Plan updated to **v0.4**; previous `plan/PROJECT_PLAN.md` v0.3 archived to `plan/archive/PROJECT_PLAN_v0.3.md`; decision log v0.2 archived to `plan/archive/DECISION_LOG_v0.2.md`.
- `plan/DECISION_LOG.md` updated to v0.3 (D-001…D-027; D-024 pending).
- `plan/stage1/STAGE1_REVISED_PLAN.md` and `plan/stage1/README.md` updated with S0 results, four provider evaluation and `.env`/`assets/` references.
- `.gitignore` updated: `assets/**` media extensions ignored, `/assets/voice-samples/*` (except README), `/local-data/` and `/voice-samples/` anchored to root.
- Documentation updated: `README.md`, `Documents/DOCUMENT.md` (v0.2.0), `PROJECT_STATUS.md`, `PHASE_TRACKER.md`, `DECISIONS.md`, `TECHNOLOGY_INVENTORY.md`, `LICENSE_REGISTRY.md`, `SECURITY_REPORT.md`, `API_DOCUMENTATION.md`, `DATABASE_DOCUMENTATION.md`, `CHANGELOG.md`, `TEST_REPORT.md`.

### Planned
- Phase 2 — Auth, Pairing & Security Foundation (local profile + App Lock, SecretStore/keychain adapter, pairing backend, session-token hardening, desktop lock screen); entry pending owner decision.
- Phase 3–7 per `plan/PHASE_BREAKDOWN.md` (Phase 3 also requires Stage 1 S1/key condition).
- Stage 1 spikes S1–S6 (S1 blocked on owner keys in `.env`; S2 on 30 voice samples + D-024 confirmation; dependency audit + approval before new installs).
- Owner optional sideload of the debug APK on Redmi 14C (D-028); CI workflow verified on GitHub (runs `51984812844`, `52075740436`).

---

## [0.1.0-docs] - 2026-12-26

### Added
- Git repository initialized at `C:\MR.Agentic AI` (branch `main`) with local author identity.
- Public GitHub repository `usajib164-cloud/mr-agentic-ai` with Apache-2.0 license.
- `LICENSE` — Apache License 2.0, Copyright 2026 MR.Agentic AI.
- `README.md` — honest project overview, locked decisions, repo layout and documentation links.
- `.gitignore` — excludes `new app/`, `old file/`, secrets, local voice data, caches and build outputs.
- `plan/PROJECT_PLAN.md` v0.3 — updated for online AI via API key, English-only App UI, `plan/` + `Documents/` layout, earlier UI plan retained.
- `plan/DECISION_LOG.md` updated with D-013 … D-022 and pending items D-023 … D-025.
- `plan/stage1/STAGE1_REVISED_PLAN.md` — revised Stage 1 plan (no local AI models, online provider evaluation, voice samples, remaining spikes).
- `plan/stage1/README.md` — explains current vs historical Stage 1 files.
- `Documents/` documentation baseline: `DOCUMENT.md`, `PROJECT_STATUS.md`, `PHASE_TRACKER.md`, `CHANGELOG.md`, `DECISIONS.md`, `TECHNOLOGY_INVENTORY.md`, `LICENSE_REGISTRY.md`, `API_DOCUMENTATION.md`, `DATABASE_DOCUMENTATION.md`, `SECURITY_REPORT.md`, `TEST_REPORT.md`, `DEPLOYMENT_GUIDE.md`, `PROJECT_RULES.md`, `phases/` template.

### Changed
- Plan v0.2 archived to `plan/archive/PROJECT_PLAN_v0.2.md`; decision log v0.1 archived to `plan/archive/DECISION_LOG_v0.1.md`.
- Old Stage 1 docs marked HISTORICAL (local-model scope superseded).
- App UI is English-only; documentation is Bengali + English.
- AI execution changed to online provider via user API key (no local AI models in V1).

### Moved / Removed (local only, not tracked in Git)
- Moved all contents of legacy `C:\mr-agentic-ai` (32,769 files, ~2.97 GB, including old `.git`) into `C:\MR.Agentic AI\old file\`.
- Removed the old `C:\mr-agentic-ai` folder after verifying the move (source empty, 0 failures).

### Notes
- No application code, database, API or tests exist yet.
- New UI design rules posted on 2026-12-26 were discarded by owner decision (D-020); earlier UI plan remains.

# MR.Agentic AI — Central Project Document

> **বাংলা সারসংক্ষেপ:** এটি MR.Agentic AI প্রকল্পের কেন্দ্রীয় নথি। বর্তমান অবস্থা (২০২৬-১২-২৭): **Phase 0 (Development Foundation & UI Shell)** বাস্তবায়িত ও যাচাইকৃত — Desktop UI মালিকের দেওয়া ডিজাইন অনুযায়ী পুনর্নির্মিত (D-029)। **Phase 1 (Backend & Database)** বাস্তবায়িত ও লোকালি যাচাইকৃত — SQLite Schema v1 (২৫টি টেবিল, ৩টি FTS5 টেবিল, Append-only Trigger), Alembic Migration ও Backup-before-migrate, Repository, Bearer-token/Host/Origin Protected Local API (১৫টি Path-এ ২১টি HTTP Operation + WebSocket Event Feed), Persisted Event System, Honest Emergency Stop এবং `shared/contracts/` (OpenAPI 3.1 + Event JSON Schema); **pytest ৮১টি পাস**। **Phase 2 (Auth, Pairing & Security Foundation) — IN PROGRESS** — app lock framework, SecretStore interface, API hardening (security headers, request size, rate limiting), pairing API বাস্তবায়িত (কোনো নতুন ডিপেন্ডেন্সি ছাড়া)। পিন-হ্যাশ/কি-চেইন/টিএসএল/কিউআর ডিপেন্ডেন্সি মালিকের অনুমোদনে অপেক্ষায় (D-032+)। **AI Chat, AI Provider Call, Task Execution, Tool Calling, Memory, Windows Device Control বা Android Pairing এখনো বাস্তবায়িত হয়নি** — অসম্পূর্ণ সব পেজ/নিয়ন্ত্রণ সত(true)ভাবে তা জানায়। Stage 1-এর S1–S6 এখনো চালানো হয়নি (আসল API Key, Voice Sample ও অনুমোদনের অপেক্ষায়)। এই নথিতে প্রকল্পের ভিশন, স্ট্যাক, সিদ্ধান্ত, নিরাপত্তা, অগ্রগতি ও ঝুঁকি সংরক্ষিত থাকে এবং প্রতিটি Phase শেষে হালনাগাদ করা হয়।
>
> **English:** Central project document for MR.Agentic AI. It is updated after every phase. Nothing is marked as completed unless it is implemented and validated.

| Field | Value |
|---|---|
| Project | MR.Agentic AI |
| Repository | https://github.com/usajib164-cloud/mr-agentic-ai (public) |
| Local root | `C:\MR.Agentic AI` |
| License | Apache-2.0 — Copyright 2026 MR.Agentic AI |
| Document version | 0.5.0 |
| Last updated | 2026-12-27 |
| Current stage | Stage 1 — Technology Selection & Feasibility (IN PROGRESS; S0 COMPLETED, S1–S6 NOT RUN) |
| Current phase | Phase 1 — Backend & Database (**COMPLETED**, committed, pushed and CI verified 2026-12-27 — see `Documents/phases/phase-01.md` and `Documents/TEST_REPORT.md` §8); **Phase 2 — Auth, Pairing & Security Foundation (IN PROGRESS)** — implemented app lock framework, SecretStore, API hardening, pairing API; dependency installs await owner approval + license audit (D-032+) |

---

## 1. Project Overview

MR.Agentic AI is an open-source, local-first (data), permission-first agentic AI companion for **Windows and Android**. Planned capabilities: AI chat (Bengali + English), task planning, tool calling with permissions, memory, Windows device integration with Emergency Stop, and an Android companion over the local network. In V1, AI runs through **online providers using a user-provided API key**; no local AI models are used. First supported providers (D-023): **Google Gemini, OpenRouter, OpenCode, Kilo Code**, with user-selectable model.

**Current state:** Phase 0 delivered the runnable foundation shells (Windows Tauri/React shell with honest placeholder pages and a real health check; Android Compose shell that builds into a debug APK; dev/validation scripts). The shell UIs follow the owner-provided D-029 designs (monochrome gray + violet, separate Settings page). On 2026-12-27 **Phase 1 (Backend & Database)** added the local backend foundation: SQLite schema v1 via SQLAlchemy 2.1.10 + Alembic 1.20.1 (25 tables, 3 FTS5 tables, append-only audit/event triggers, 4 seeded disabled providers), backup-before-migrate, repositories, bearer-token + Host/Origin protected local API (21 HTTP operations on 15 paths + authenticated WebSocket event feed), persisted events, honest Emergency Stop (DB state only) and generated contracts in `shared/contracts/`. Desktop and Android source code is unchanged since Phase 0/D-029. No AI calls, task runner, tool execution, memory features, device control or Android pairing exist yet.

## 2. Project Vision

An extensible, license-clean, privacy-respecting personal AI companion OS that puts the user in control of their device and data — with clear permissions, real activity visibility, and no fake status, no mandatory subscription and no lock-in.

## 3. Core Features

**Status: Phase 0 shells implemented; Phase 1 backend foundation implemented (no AI/agent/device features yet).** Current V1 scope (Phase 0–7):

- Three-panel Windows workspace (owner-approved design, D-029): Left Feature Sidebar (collapsible; brand + real backend status, feature filter, grouped items, Recents, Settings), Center Main Workspace (Home with tabs/hero/idle task card/real health cards + honest placeholder pages), Right AI Chat Panel (disabled honest composer); **Settings opens as a separate full-window page** (11 categories / 43 entries). *(Phase 0: implemented; no fake activity/data — see `plan/UI_DESIGN_SPEC.md` §11.)*
- Online AI chat via user API key (streaming; Bengali + English content; English-only UI) with **Google Gemini, OpenRouter, OpenCode, Kilo Code** and **free choice of model** (dynamic model list + custom model ID). *(Phase 3; not yet implemented.)*
- Persona engine (optional companion persona template).
- Task planning, tool calling, permission engine (R0–R3), approvals, audit log, task engine with real status and Emergency Stop. *(Phase 1: append-only audit log, task CRUD/cancel/events and honest DB-state Emergency Stop exist; no worker, planning, tool calling or approval decisions yet.)*
- Notes, Tasks, Workspace Files tools, Activity & Logs, Dashboard with real metrics.
- Long-term memory + RAG (SQLite local storage; online embeddings or approved alternative).
- Windows Device Integration: permission-based file/system operations, app/process status, resources, Device page, working Emergency Stop.
- Android Companion: LAN secure pairing (QR + one-time token + mTLS planned), chat, task status/cancel, R0/R1 approvals, Emergency Stop, Android page. *(Phase 0 Android app: bottom-nav Workspace / AI Chat / Agents / Terminal + separate full-screen Settings page, no pairing/network code.)*
- Optional cloud AI provider configuration (API key, model, base URL).

**Later (Post-V1):** Voice via online provider (V1.1 / Phase 8), 2D→3D companion & AI Office & truthful AI Workspace (Phase 9, Godot), Agent Team, Browser Workspace, Plugins, Visual Workflow Builder (Phase 10), optional Server Mode (Phase 11).

**Explicitly excluded from V1:** Billing, Subscription, Team features, local AI models, Play Store release, internet remote access, real VM, plugin marketplace, screen mirroring/input injection.

## 4. Technology Stack

| Layer | Selected technology | Status |
|---|---|---|
| Desktop shell/UI | Tauri 2 (crates `tauri` 2.13.1) + React 19.3.1 + TypeScript 6.0.3 + Vite 8.4.6 + Tailwind CSS 4.3.5 (Windows) | **Active (Phase 0 shell, unchanged in Phase 1)** — pinned in `pnpm-lock.yaml` / `Cargo.lock`; release exe + NSIS installer build and launch smoke passed; regression verified in Phase 1 `validate.ps1` |
| Android app | Kotlin 2.5.0 + Jetpack Compose (BOM 2026.06.01: Compose 1.11.4, Material3 1.4.0) + AGP 8.13.2 + Gradle 8.14.4 | **Active (Phase 0 shell, unchanged in Phase 1)** — debug APK built (debug-signed) and rebuilt in Phase 1 regression |
| Backend core | Python 3.12.10 + FastAPI 0.168.5 + Uvicorn 0.58.0 + Pydantic 2.14.4 + pydantic-settings 2.16.4 | **Active (Phase 1)** — 21 HTTP operations on 15 paths + `WS /api/v1/ws/events`; bearer/Host/Origin guarded; docs UI disabled |
| Backend data layer | SQLAlchemy 2.1.10 + Alembic 1.20.1 + SQLite 3.49.1 (+ FTS5; PyYAML 6.0.5 for contract export) | **Active (Phase 1)** — schema v1: 25 tables, 3 FTS5 tables, append-only triggers, 4 seeded providers; migrations `0000_base` → `0001_initial`; D-031 audited |
| Online AI | **Google Gemini, OpenRouter, OpenCode, Kilo Code** via user API key; one OpenAI-compatible transport + provider profiles; free model choice (D-023) | Planned — docs verified; live tests pending S1 (Phase 3) |
| Provider keys | Local `.env` (created, Git-ignored, empty placeholders) + `.env.example` template; OS keychain in app (planned) | `.env`/template exist; real keys pending owner |
| Voice | Online provider (Phase 8) | Planned |
| Avatar/3D | Godot (Phase 9) | Deferred — not installed |
| Assets | `assets/` (windows, android, branding, voice-samples) — READMEs tracked, media ignored by default (D-026) | Folder created; no media committed |
| Tooling & CI | PowerShell 5.1 scripts (`scripts/`, now 9), Gradle Wrapper 8.14.4, Vitest/ESLint/ruff/pytest, GitHub Actions workflow (`.github/workflows/ci.yml`) | Active locally; **CI verified on GitHub** for Phase 0/D-029 — latest D-029 run `52075740436` passed all 4 jobs; Phase 1 run recorded in `Documents/TEST_REPORT.md` §8.3 |
| Version control | Git 2.56.0 + GitHub CLI 2.104.0, GitHub public repo | Active |

Details and exact versions: `Documents/TECHNOLOGY_INVENTORY.md`; licenses: `Documents/LICENSE_REGISTRY.md`; provider details: `plan/PROVIDER_INTEGRATION_PLAN.md`.

## 5. Technology Versions

- **Repository baseline:** Git 2.56.0; GitHub CLI 2.104.0; repo `mr-agentic-ai` public, Apache-2.0.
- **Verified dev environment (S0, 2026-12-26):** Python 3.12.10 (use explicit 3.12; `py` default 3.15), Node 26.13.1, npm 11.20.0, pnpm 12.15.0, rustc/cargo 1.100.1 (standalone MSVC toolchain; no rustup), MSVC 14.51.36231 + Windows SDK 10.0.26100.0 (VS 18), WebView2 159.0.4402.78, Java 21.0.12 LTS + JDK 21, Android SDK platforms 33–36 + build-tools 35.0.0/36.0.0 + adb 1.0.41, Docker 29.9.2, VS Code. Not installed globally: Godot, Tauri CLI, Gradle CLI (wrapper used).
- **Phase 0 app dependencies (pinned in lockfiles, licenses audited):**
  - Desktop: react/react-dom 19.3.1, @tanstack/react-query 5.108.10, zustand 5.1.1, lucide-react 1.96.0, @radix-ui/react-slot 1.5.5, @radix-ui/react-tooltip 1.5.2, class-variance-authority 0.7.1, clsx 2.1.1, tailwind-merge 3.7.3, @tauri-apps/api 2.13.0; dev: TypeScript 6.0.3, Vite 8.4.6, Tailwind CSS + @tailwindcss/vite 4.3.5, @tauri-apps/cli 2.13.1, Vitest 5.1.2, jsdom 31.3.0, Testing Library, ESLint 10.17.0, typescript-eslint 8.77.0, @types/*. (TypeScript 6.0.3 chosen because typescript-eslint 8.77.0 peers require `<6.1.0`.)
  - Rust host (`apps/desktop/src-tauri`): `tauri` 2.13.1, `serde`, `serde_json`, `tauri-build` 2.8.1; 378 packages in `Cargo.lock`.
  - Backend Phase 1 additions (D-031 audit, 2026-12-27): SQLAlchemy 2.1.10 (MIT), Alembic 1.20.1 (MIT), PyYAML 6.0.5 (MIT); transitive Mako 1.4.3 (MIT), MarkupSafe 3.0.4 (BSD-3-Clause); installed only in Git-ignored `backend/.venv`; pinned in `requirements-dev.txt` + `requirements.lock`.
  - Backend Phase 0: fastapi 0.168.5, uvicorn 0.58.0, pydantic 2.14.4, pydantic-settings 2.16.4; dev: pytest 9.2.0, httpx 0.29.0, ruff 0.17.8; transitive dependencies in `requirements.lock`. SQLite 3.49.1 via Python stdlib.
  - Android: Gradle 8.14.4 (wrapper), AGP 8.13.2, Kotlin 2.5.0, Compose BOM 2026.06.01 (Compose 1.11.4 line, Material3 1.4.0), core-ktx 1.18.0, lifecycle-runtime-ktx 2.10.0, activity-compose 1.12.4, JUnit 4.13.2 (test-only). Newer AndroidX lines (core 1.19+, lifecycle 2.11+, Compose BOM 2026.09+) require compileSdk 37 + AGP 9.1 and are not used.

## 6. Architecture Decisions

All locked decisions are in `plan/DECISION_LOG.md` (D-001 … D-031). Highlights: hybrid stack (Tauri/React + Kotlin/Compose + FastAPI + Godot later); modular monolith + adapter-based design; online AI via user key with four providers and free model choice (D-023); local-first data; no billing/team; Apache-2.0 with permissive core dependencies; English-only App UI (Bengali Home hero per D-029); docs Bengali + English; earlier UI plan retained (visual direction superseded by **D-029** owner-approved designs); local `.env` + `.env.example` (D-025); `assets/` folder with ignored media (D-026); planning before code (D-027); **D-028 Android verification via installable APK without requiring USB Debugging**; **D-029 UI design source/layout — monochrome gray + violet, separate Settings page, Bengali Home hero, honest placeholders, no copied `new app/` media**; **D-030 Phase 1 started while Stage 1 S1–S6 / `TECHNOLOGY_LOCK_REPORT.md` remain open (no spike waived; Phase 3 entry still requires S1/key)**; **D-031 Phase 1 backend dependencies approved after license + OSV.dev audit**.

**Phase 1 implementation decisions:**
- Settings API is a 4-key non-secret allowlist; unknown keys → 422 without value echo; default values delete the override; atomic patch; audit only when keys change.
- Providers stay seeded and disabled; keys are read only from process env vars and never returned (`configured` boolean + `key_source` `env`/`keychain`/`none`); PATCH only allows `enabled`, `opencode_mode` (OpenCode only) and `base_url_override` (https; http only for loopback; no credentials/query/fragment; ≤2048 chars).
- `LocalApiGuardMiddleware` is outermost around `CORSMiddleware`; only `GET /api/v1/health` is token-exempt; Host/Origin allowlists cover HTTP and WebSocket; docs UI disabled; consistent error envelope with `X-Request-Id`.
- The append-only `task_events` table (monotonic `seq`) is the persisted event store and doubles as replay history; `commit_and_publish` commits before publishing; WebSocket auth via header or first frame, replay → `ready` → live with dedupe; overflow closes 1013.
- Emergency Stop is an honest DB-state stop in one transaction (non-terminal tasks, `pending` approvals, active remote commands) with critical audit + events; no worker interruption exists yet.
- Migrations make an integrity-checked SQLite online backup of an existing DB before upgrading; fresh and at-head migrations are safe; event/audit rows are protected by DB triggers.
- Contracts are generated by `backend/app/contract_export.py` (OpenAPI 3.1 with `bearerAuth` + 5 event JSON Schemas) and drift-tested byte-for-byte.

**Phase 0 implementation decisions:**
- Backend settings (`MR_AGENTIC_*` prefix) deliberately exclude provider API keys; CORS uses explicit desktop origins, `GET` only, no credentials; log redaction runs as a handler filter.
- Desktop shell: small shadcn-style components without the shadcn CLI; real backend health via TanStack Query; all future features labelled planned with no simulated data; placeholder icons are project-owned generated shapes.
- Android toolchain pinned to Gradle 8.14.4 (Kotlin 2.5.0 minimum), AGP 8.13.2 and the API-36-compatible AndroidX line after checking AAR metadata — no unapproved SDK/AGP upgrade.
- CI workflow mirrors local checks with `permissions: contents: read`; verified on GitHub (run `51984812844`, all 4 jobs passed). First run failed only because the Gradle wrapper lacked its executable bit on Linux runners — fixed in Git (`a753cbc`).
- **D-029 UI redesign (2026-12-27):** shared monochrome + violet token values on desktop (`tokens.css`) and Android (`Theme.kt`); desktop Settings moved out of the workspace into a standalone full-window page; Android bottom nav changed to Workspace / AI Chat / Agents / Terminal with Settings as a separate full screen; an identical 11-group / 43-entry settings catalogue across both platforms (`settingsRegistry.ts`, `SettingsCatalog.kt`) with honest statuses `planned` / `excluded` / `local`; design demo data and reference images are not reproduced; real backend health remains the only live data source.

Design baseline (drafts) in `plan/stage2/`: `ARCHITECTURE.md`, `DATABASE_SCHEMA.md`, `AGENT_ARCHITECTURE.md`, `SECURITY_ARCHITECTURE.md`, `DEVICE_COMMUNICATION.md`, `API_CONTRACTS.md`, `ADR_LOG.md`; plus `plan/PROVIDER_INTEGRATION_PLAN.md`, `plan/UI_DESIGN_SPEC.md`, `plan/PHASE_BREAKDOWN.md`.

## 7. Module Information

**Implemented modules:**
- `backend/` — Phase 1: `app/main.py` (app factory + lifespan + middleware + error handlers), `app/api/*` (21 operations on 15 paths, schemas, serializers, pagination, settings spec, errors), `app/db/*` (base, engine, session, migrate, 5 model modules for 25 tables, 9 repositories), `app/events/*` (payloads, publisher), `app/security/guard.py`, `app/core/{config,redaction,logging,errors,utils}.py`, `app/contract_export.py`, `alembic/` (`0000_base`, `0001_initial`), `tests/` (8 test modules, 81 tests). Phase 0: `app/core/redaction.py`, `tests/test_phase0.py`.
- `apps/desktop/` — unchanged from Phase 0/D-029: React UI (`src/App.tsx`, `components/layout/*`, `components/ui/*`, `pages/*` incl. `pages/settingsRegistry.ts`, `lib/*` incl. `lib/useBackendHealth.ts`, `store/uiStore.ts`, `styles/tokens.css`, `test/setup.ts`, `App.test.tsx`); Tauri host (`src-tauri/` with `get_app_info` command, capabilities, icons, NSIS config).
- `apps/android/` — unchanged from Phase 0/D-029: `MainActivity.kt`, `ui/AppShell.kt`, `ui/SettingsCatalog.kt`, `ui/theme/Theme.kt`, `ui/components/Common.kt`, `ui/screens/ShellScreens.kt`, `ui/screens/SettingsScreen.kt`, resources (drawables/values), JVM tests `AppDestinationTest.kt` + `SettingsCatalogTest.kt`.
- `scripts/` — `setup-backend.ps1`, `dev-backend.ps1`, `test-backend.ps1`, `dev-desktop.ps1`, `build-desktop.ps1`, `build-android.ps1`, `validate.ps1`, plus Phase 1 `migrate.ps1` and `export-contracts.ps1`.
- `shared/contracts/` — generated `openapi.yaml`, `events/envelope.schema.json`, `events/{task.created,task.status_changed,chat.updated,emergency_stop}.schema.json` + hand-written `README.md`.
- `.github/workflows/ci.yml` — CI workflow (4 jobs); Phase 0/D-029 verified, Phase 1 recorded in `Documents/TEST_REPORT.md` §8.3.

**Planned modules (later phases):** AI provider adapters/chat streaming/agent core/tools/permissions/memory APIs, Windows device broker (`device_agents/windows`), LAN pairing & `/lan/v1`, avatar engine (`engines/avatar`, Phase 9), root-level integration tests. See `plan/stage2/ARCHITECTURE.md` §4 and `plan/PHASE_BREAKDOWN.md`.

## 8. Database Information

**Status: Implemented in Phase 1 (schema v1).** SQLite 3.49.1 with SQLAlchemy 2.1.10 + Alembic 1.20.1; default DB `%LOCALAPPDATA%\MR.AgenticAI\data\app.db` (override `MR_AGENTIC_DATABASE_URL`), PRAGMAs `foreign_keys=ON`, `busy_timeout=5000`, `journal_mode=WAL`, `synchronous=NORMAL`. Alembic `0000_base` → `0001_initial` creates **25 tables** (`conversations`, `messages`, `devices`, `pairing_sessions`, `remote_commands`, `sync_outbox`, `usage_records`, `memory_items`, `memory_embeddings`, `documents`, `document_chunks`, `notes`, `workspace_projects`, `workspace_files`, `settings`, `providers`, `provider_models`, `personas`, `agents`, `tasks`, `task_steps`, `task_events`, `approvals`, `tool_executions`, `audit_log`), 3 FTS5 tables (`messages_fts`, `document_chunks_fts`, `notes_fts`) with sync triggers, append-only triggers on `audit_log`/`task_events`, and 4 seeded disabled providers. Existing DBs are backed up and integrity-checked before migrating (`<backup_dir>/app-<UTC timestamp>.db`). Most tables are foundation only and remain unused until later phases. Details: `Documents/DATABASE_DOCUMENTATION.md`.

## 9. API Information

**Status: Phase 1 local API implemented (21 HTTP operations on 15 paths + WebSocket).** Loopback `127.0.0.1:8000`; `/api/v1/health` (token-exempt, returns `schema_version`), `/api/v1/boot/status`, `/api/v1/emergency-stop`, `/api/v1/providers` + `PATCH /api/v1/providers/{provider_id}`, `/api/v1/settings` GET/PATCH, `/api/v1/conversations` CRUD (+ soft delete, messages append/list), `/api/v1/tasks` create/list/detail/cancel/events, `/api/v1/audit`, `/api/v1/events/history`, and `WS /api/v1/ws/events`. Every route except health requires `Authorization: Bearer <MR_AGENTIC_API_TOKEN>`; Host and Origin allowlists are enforced; errors use a consistent envelope with `X-Request-Id`; OpenAPI docs UI is disabled on the running app. No AI/chat completion, streaming, approvals, memory, device or pairing endpoints yet. Machine-readable contracts: `shared/contracts/openapi.yaml` + 5 event JSON Schemas; reference: `Documents/API_DOCUMENTATION.md`; draft future design: `plan/stage2/API_CONTRACTS.md`.

## 10. Integration Information

- **Online AI providers (planned, D-023):** Google Gemini (`GEMINI_API_KEY`), OpenRouter (`OPENROUTER_API_KEY`), OpenCode (`OPENCODE_API_KEY`; Models + Go mode; free-tier models only inside OpenCode → 403 in external clients), Kilo Code (`KILO_API_KEY`); single OpenAI-compatible transport + provider profiles; dynamic model catalog + custom model ID; no silent fallback. Phase 1 only seeds their non-secret config rows and reports `configured` when the env var is non-empty — it makes no provider call and does not load `.env` itself.
- **Implemented integration (Phase 0, unchanged):** desktop UI → backend health check via `fetch` (`VITE_API_BASE_URL`, default `http://127.0.0.1:8000`) with TanStack Query; honest Offline state when unreachable.
- **Implemented local event feed (Phase 1):** `GET /api/v1/events/history` and `WS /api/v1/ws/events` (bearer auth via header or first `auth` frame, replay after `after_seq`, live events). Not consumed by any UI yet.
- **Tauri command (Phase 0):** `get_app_info` exists in the Rust host (compile-time name/version); the React UI does not call it yet.
- Planned integrations: online voice provider (Phase 8; proposed `assets/voice-samples/` for 30 owner samples); Windows device capabilities (files, apps/processes, system info, screen capture on request, approval-gated input automation — Phase 6); Android companion over local LAN (QR pairing, encrypted channel, mTLS planned — Phase 7); MCP client for tools (Phase 4/10); optional Server Mode (Phase 11): PostgreSQL + pgvector, OIDC/RBAC, observability; key/config storage: local `.env` (dev, ignored) and `.env.example` (tracked), OS keychain in app (planned).

## 11. UI/UX Design Rules

Source of truth: **owner-approved designs in local `new app/stitch_mr.agentic_ai_workspace/` (D-029, 2026-12-27)**, consolidated in `plan/UI_DESIGN_SPEC.md` v0.2 §11. The earlier v0.1 baseline in §§1–10 of that spec and plan files `plan/Home.md`, `plan/text 1.txt`, screenshots in `plan/` are kept for history; D-020's visual direction is superseded by D-029.

- Workspace: three panels — Left Feature Sidebar (collapsible; brand "A" + real backend status, feature search, grouped items, Recents, Settings), Center Main Workspace (Home + feature pages), Right AI Chat Panel (400/432 px; hidden below `xl`). **Settings opens as a separate full-window page** (320 px category sidebar + Back; workspace hidden) on desktop and as a separate full-screen page on Android. *(Implemented in Phase 0 shell.)*
- Palette: monochrome gray + violet — `#262626` base, `#2D2D2D` sidebar/panel, `#363636` elevated, `#414141` selected/outline, `#525252` strong border, `#F5F5F5`/`#A8A8A8` text, `#8B5CF6`/`#7C3AED` accent, `#22C55E`/`#F59E0B`/`#F87171` status. No web fonts; system fallback stacks (Inter, Noto Sans Bengali, JetBrains Mono).
- App UI language: **English only** (D-015), **except** the Home hero heading and greeting, which are Bengali exactly as in the approved design (limited exception, D-029). Bengali/English content renders in chat/notes.
- No fake activity/status/data; demo values in the design (Billing/Subscription, Claude 3.7 / Builder v2.4 / 98.6% / 12.4k tokens, Mahmudul Hasan / Pro Plan, demo charts/agents/notifications) are **not** presented as real. Unbuilt pages show "Not available yet" + planned phase; unbuilt settings show planned/read-only notes; real backend health (`GET /api/v1/health`) and real local state are the only live data. Design reference images are not committed; vector/CSS placeholders are used.
- Android shell: bottom navigation **Workspace / AI Chat / Agents / Terminal**; gear opens **Settings as a separate full screen** (11 groups / 43 entries, search, list → detail); honest placeholder tabs for Anime / Office Room, AI Chat, Agents and Terminal.

## 12. Security Policies

- Permission-first: authorization is enforced in code outside the LLM; risk tiers R0–R3; explicit approval for higher-risk actions; append-only audit log; real Emergency Stop. *(Design only; no tool/device execution exists yet.)*
- Untrusted input: web pages, files, notifications, tool outputs are untrusted; prompt-injection defenses and workspace jail planned.
- Secrets: API keys user-provided; never committed, never logged, never returned by API; `.gitignore` blocks `.env*`, keys, secrets and `assets/` media by default; `.env.example` has empty placeholders; secret scan before every push. *(Phase 1: all API routes except health require the bearer token in `MR_AGENTIC_API_TOKEN`; provider keys are read only from process env and never returned; settings API is a 4-key non-secret allowlist; redaction filter now also covers formatted tracebacks and stack info; `scripts/validate.ps1` scans tracked/candidate files.)*
- Remote access: same LAN only in V1; authenticated + encrypted pairing (QR + one-time token + mTLS planned); no unauthenticated control. *(Phase 0 Android shell has no network permission/code.)*
- Desktop shell: Tauri capability limited to `core:default`; no shell/fs/http plugins; single `get_app_info` command. **CSP is still `null` (not hardened yet — Phase 2).**
- Local backend guard (Phase 1): Host allowlist (`127.0.0.1`, `localhost`, `[::1]`), Origin allowlist, no wildcard CORS, constant-time bearer-token check, docs UI disabled, generic 500 errors, `X-Request-Id`, append-only `audit_log`/`task_events` enforced by DB triggers, integrity-checked pre-migration backup, pre-commit-before-publish events. Details: `Documents/SECURITY_REPORT.md`.
- Online AI disclosure: prompts are sent to the configured online provider; user data otherwise stays local.
- License & supply chain: audit every dependency/asset; no GPL/AGPL in core; lockfiles versioned; SBOM/notices planned; asset provenance register in `assets/README.md`. Dependency audit: `Documents/LICENSE_REGISTRY.md` (Phase 1 additions D-031: SQLAlchemy, Alembic, PyYAML, Mako, MarkupSafe — MIT/BSD-3-Clause, OSV.dev no advisories at audit time); integrated vulnerability scanners not yet run.

## 13. Development Progress

| Stage/Phase | Status | Evidence |
|---|---|---|
| Stage 0 — decisions & plan | COMPLETED (planning only) | `plan/PROJECT_PLAN.md` v0.4, `plan/DECISION_LOG.md` (D-001…D-031; D-029 UI design, D-030 Phase 1 start, D-031 Phase 1 dependencies) |
| Repo bootstrap | COMPLETED | GitHub public repo, initial commits, Apache-2.0 LICENSE, README, `.gitignore` |
| Legacy archive move | COMPLETED | 32,769 files (~2.97 GB) moved to `old file/`; `C:\mr-agentic-ai` removed; ignored by Git |
| Documentation baseline | COMPLETED | `Documents/` required files created and updated |
| Assets folder + env template | COMPLETED | `assets/**/README.md`, `.env.example` tracked; local `.env` created (empty placeholders, ignored); no media or real keys |
| Planning baseline (provider plan, Stage 2 design drafts, UI spec, phase breakdown) | COMPLETED (drafts) | `plan/PROVIDER_INTEGRATION_PLAN.md`, `plan/stage2/*`, `plan/UI_DESIGN_SPEC.md`, `plan/PHASE_BREAKDOWN.md`; owner approved plan and Phase 0 start 2026-12-26 |
| Stage 1 — S0 environment probe | COMPLETED (read-only) | `plan/stage1/results/S0/RESULTS.md`, `S0_RAW_PROBE.txt` |
| Stage 1 — S1…S6 spikes | NOT RUN / BLOCKED | Need real API keys in `.env`, voice samples, dependency approvals; Android device test no longer needs USB Debugging (D-028) |
| Stage 2 — Architecture & Contracts | IN PROGRESS (design baseline drafted; Phase 1 schema v1 + OpenAPI/event contracts implemented) | `plan/stage2/*` (with status notes); `shared/contracts/openapi.yaml` + `events/*.schema.json` (generated, drift-tested) |
| **Phase 0 — Development Foundation & UI Shell** | **COMPLETED** (2026-12-26; UI redesign per D-029 validated 2026-12-27) | `Documents/phases/phase-00.md` §1–§12 + §13 change record; `Documents/TEST_REPORT.md` §5–§6 + §7 |
| **Phase 1 — Backend & Database** | **LOCALLY VALIDATED (2026-12-27); commit/push + CI evidence pending** | `Documents/phases/phase-01.md`; `Documents/TEST_REPORT.md` §8 (pytest 81, full `validate.ps1`, docs validator); `shared/contracts/` |
| Phase 2 — Auth, Pairing & Security Foundation | NOT STARTED | — |
| Phase 3 — Online AI: Chat & Persona | NOT STARTED | — |
| Phase 4 — Agent Core | NOT STARTED | — |
| Phase 5 — Memory & RAG | NOT STARTED | — |
| Phase 6 — Windows Device Integration | NOT STARTED | — |
| Phase 7 — Android Companion & LAN Sync | NOT STARTED | — |
| Phases 8–11 | NOT STARTED | Voice, Avatar/AI Office, Advanced Workflow, Optional Server Mode |

## 14. Completed Features

**Application features completed: Phase 0 foundation shell + Phase 1 backend/database foundation.**
- Backend Phase 1 foundation: SQLite schema v1 (25 tables, 3 FTS5 tables, append-only triggers, 4 seeded disabled providers), Alembic migrations with pre-migration backup + integrity check, repositories, bearer/Host/Origin guarded local API (21 HTTP operations on 15 paths + authenticated WebSocket event feed), persisted event system, honest DB-state Emergency Stop, generated OpenAPI 3.1 + 5 event JSON Schemas, `scripts\migrate.ps1` + `scripts\export-contracts.ps1`, **81 passing pytest tests** + ruff clean.
- Backend Phase 0: `GET /api/v1/health`, explicit CORS allow-list, non-secret settings, redaction helpers + logging filter.
- Desktop shell (Phase 0, unchanged in Phase 1): owner-approved monochrome + violet three-panel workspace (D-029) — collapsible sidebar (brand + real backend status, feature filter, grouped nav, Recents, Settings footer), Home with Bengali hero, tabs (Agent Status / Anime Assistant / Office Room), honest idle task card, quick actions and 2×2 cards using real backend health / real Recents, restyled honest "Not available yet" placeholder pages, **separate full-window Settings page** (11 categories / 43 entries, real System Health + Appearance panels, read-only notes), disabled honest AI Chat panel; **11 passing Vitest/RTL tests**; typecheck/lint/build clean; Tauri host unchanged.
- Android shell (Phase 0, unchanged in Phase 1): owner-approved monochrome + violet Compose shell (D-029) — bottom navigation Workspace / AI Chat / Agents / Terminal, Workspace tabs + Bengali hero + idle task card + honest 2×2 overview, **Settings as a separate full screen** (11 categories / 43 entries, search, list → detail, back handling), honest AI Chat / Agents / Terminal placeholders, real `BuildConfig` package/version, no permissions requested; **8 JVM unit tests passing**; debug APK built (package `ai.mragentic.companion`, label `MR.Agentic AI`, targetSdk 36, debug-signed; rebuilt in Phase 1 regression).
- Tooling & CI: 9 PowerShell scripts; full local `validate.ps1` passed (Phase 0, D-029 and Phase 1); GitHub Actions CI verified for Phase 0 (run `51984812844`), D-029 (run `52075740436`, commit `72e53c0`), both 4/4 jobs; Phase 1 evidence in `Documents/TEST_REPORT.md` §8.3.

**Completed non-application work:** planning docs, decision log (D-001…D-031), provider plan, Stage 2 design drafts, UI spec v0.2, phase breakdown, S0 probe, documentation, `assets/` structure, `.env`/`.env.example`, Apache-2.0 LICENSE, README, `.gitignore`, GitHub repository, legacy archive move.

**Not built (do not assume):** AI chat/provider calls/model picker/api-key entry/keychain, persona, task planning/runner, tool calling, permission engine/approvals, memory/RAG, notes/documents APIs, Windows device control, Android pairing/LAN control, voice, avatar/3D, agent team, browser, plugins, server mode. Phase 1 tasks stay `queued`; audit/emergency stop work on DB state only.

## 15. Pending Features

All remaining V1 features (AI chat/Phase 3, agent core/task runner/Phase 4, memory/Phase 5, Windows device/Phase 6, Android LAN companion/Phase 7), Phase 2 auth/pairing/security foundation (local profile + App Lock, keychain adapter, token hardening, desktop lock screen, Tauri CSP, desktop/Android wiring to the authenticated API), Stage 1 spikes S1–S6, and phases 8–11. Pending owner inputs: real API keys in local `.env` (D-025; blocks S1 and Phase 3 entry), voice-sample location confirmation + 30 samples (D-024; blocks S2), dependency audits/approvals for S3–S6, optional Redmi 14C APK sideload/launch test (D-028; USB Debugging not required), and go-ahead for Phase 2 after Phase 1 push/CI evidence is recorded. Machine-readable contracts now exist in `shared/contracts/` (Phase 1).

## 16. Known Issues

- **No AI/agent/device features yet** — only the Phase 0 shells and Phase 1 backend/database foundation exist; every unbuilt page states "Not available yet". Phase 1 feature flags are all `false`; tasks stay `queued` until a worker exists; Emergency Stop changes DB state only.
- Tauri window CSP is still `null` (`apps/desktop/src-tauri/tauri.conf.json`) — harden in Phase 2 before the desktop handles authenticated API data or model output.
- **Desktop and Android do not use the Phase 1 authenticated API yet** — no bearer-token distribution/storage exists; the desktop still calls only the token-exempt health route. No live-server smoke of the authenticated API with a real token was run (tests use in-process FastAPI TestClient).
- **No keychain adapter / key entry** — provider keys are read only from process environment variables (the backend does not load `.env` automatically); no endpoint to set keys. Running `scripts\dev-backend.ps1` therefore needs `$env:MR_AGENTIC_API_TOKEN` set (min 32 chars).
- Backend test warning: Starlette/FastAPI TestClient deprecates `httpx` in favour of `httpx2` (harmless now; 1 warning).
- Dependency vulnerability scanning is partial: OSV.dev exact-version queries were run only for the 5 new Phase 1 Python packages; `pip-audit`/`npm audit`/`cargo audit`/Gradle checks were NOT run.
- **Pre-migration backup supports file-based SQLite URLs only**; non-SQLite URLs are not covered by the backup routine.
- Android APK built and signature-verified, but **not yet installed/launched on the Redmi 14C** (owner sideload, D-028); no emulator run; JVM unit tests only (no Compose UI/instrumentation tests); debug-signed APK only (not for public release).
- `tauri dev` (`scripts/dev-desktop.ps1`) was NOT run interactively; the Phase 0 built release exe launch smoke passed (process alive, window title, responding — not pixel-level UI review); Tauri Rust release build was not rebuilt in Phase 1 (unchanged code).
- CI actions are referenced by major tag (e.g. `actions/checkout@v4`), not SHA-pinned — future supply-chain hardening.
- `@tauri-apps/api` and the `get_app_info` Tauri command are not wired to the UI yet.
- Clean Tauri release build takes > 15 minutes on the 4-core laptop (incremental rebuilds faster); Gradle first build ~12m45s cold.
- Real online AI provider verification (S1) not run — waiting for owner to add keys to local `.env`.
- 30 Bengali voice samples not yet provided; D-024 location awaiting confirmation; Stage 1 spikes S3–S6 not run.
- No Android device attached during Phase 0 (`adb devices` empty) — device testing is by APK sideload (D-028).
- `JAVA_HOME` not set globally (scripts set fallbacks); `py` launcher default is Python 3.15 (use explicit 3.12); Rust is standalone without rustup; Godot not installed (intentionally deferred to Phase 9).
- Legacy files in `old file/` are local-only and not part of the repository.
- Phase 1 created foundation tables (`memory_*`, `documents*`, `notes`, `workspace_*`, `devices`, `pairing_sessions`, `remote_commands`, `sync_outbox`, `usage_records`, `provider_models`, `personas`, `agents`, `approvals`, `tool_executions`) that no product feature uses yet.

## 17. Important Decisions

See `plan/DECISION_LOG.md` and `Documents/DECISIONS.md`. Most recent: **D-031** Phase 1 backend dependencies approved after license + OSV.dev audit (SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5 + transitive Mako 1.4.3, MarkupSafe 3.0.4; installed only in Git-ignored `backend/.venv`); **D-030** Phase 1 starts while Stage 1 S1–S6 and `TECHNOLOGY_LOCK_REPORT.md` stay open — no spike waived, Phase 3 entry still requires S1/key. **D-029** UI design source & layout (2026-12-27) — owner-approved designs in local `new app/` are the shell UI reference; monochrome gray + violet palette; desktop and Android Settings open as a separate full-window / full-screen page; Android bottom nav Workspace / AI Chat / Agents / Terminal; Home hero Bengali heading/greeting (limited D-015 exception); unbuilt controls/settings stay honest planned/read-only; no `new app/` media copied. Earlier: **D-028** Android builds must produce an installable APK; Redmi 14C verification via sideload, USB Debugging optional only (targetSdk 36, minSdk 26); D-023 four providers (Google Gemini, OpenRouter, OpenCode, Kilo Code) + free model choice; D-024 voice sample location pending; D-025 local `.env` (created with empty placeholders) + `.env.example`; D-026 `assets/` folder with media ignored by default; D-027 planning before code; D-013 Copyright `2026 MR.Agentic AI`; D-014 docs Bengali+English; D-015 App UI English only (amended by D-029); D-016 root/repo layout; D-017 GitHub public repo; D-018/D-019 online AI via API key, no local models, Godot deferred; D-020 earlier UI plan retained (visual direction superseded by D-029); D-021 permanent engineering rules; D-022 legacy archive move completed.

## 18. Future Improvements

- Optional local AI providers (not in V1) through the same adapter interface — only if the owner decides later.
- Online voice provider evaluation and advanced barge-in.
- Godot 2D/3D avatar, Mini & Pets, AI Office, truthful AI Workspace.
- Multi-agent team, browser workspace, plugin sandbox (Wasm), workflow builder.
- Optional Server Mode (PostgreSQL/pgvector, OIDC/RBAC, observability, backup).
- Signed Android release builds, Windows code-signing, SBOM, automated license/vulnerability scanning in CI, reproducible builds.
- Pixel-level visual regression and Compose UI/instrumentation tests once an emulator/device workflow is approved.

## 19. External Dependencies

- **Runtime (Phase 0 + Phase 1):** Python packages in local Git-ignored `backend/.venv` (FastAPI, Uvicorn, Pydantic, pydantic-settings + Phase 1 SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5, Mako 1.4.3, MarkupSafe 3.0.4 + transitive; see `Documents/LICENSE_REGISTRY.md`); SQLite 3.49.1 via Python stdlib; JS packages in Git-ignored `apps/desktop/node_modules` (React, TanStack Query, Zustand, Radix, Tailwind, lucide-react, Tauri API); Rust crates compiled into the desktop exe (378 packages in `Cargo.lock`); AndroidX/Kotlin libraries packaged into the debug APK (Compose BOM 2026.06.01, core-ktx 1.18.0, lifecycle 2.10.0, activity-compose 1.12.4); Gradle 8.14.4 distribution downloaded by the wrapper; NSIS 3.13 + nsis_tauri_utils downloaded by Tauri bundler during the release build. Transitive MPL-2.0 entries (certifi, lightningcss, 5 Rust crates) and build-only `caniuse-lite` CC-BY-4.0 data are recorded in `Documents/LICENSE_REGISTRY.md`. Phase 1 added no non-Python runtime dependency; desktop/Android/Rust dependencies unchanged.
- **External services (planned, not called yet):** online AI providers via user API key (Google Gemini, OpenRouter, OpenCode, Kilo Code; optional — AI features unavailable without a configured key); online voice provider in Phase 8. Provider terms/privacy review pending before release. No live provider requests were made in Phase 0 or Phase 1.
- **Dev tools (verified; not shipped in app):** Git, GitHub CLI, Python 3.12.10, Node 26.13.1 / pnpm 12.15.0, Rust/Cargo 1.100.1 (standalone), MSVC 14.51 + Windows SDK 10.0.26100.0, Java 21.0.12/JDK 21, Android SDK platforms 33–36 + build-tools 35/36 + adb 1.0.41, WebView2 159.0.4402.78, VS Code, Docker Desktop. Tauri CLI is a local devDependency (`@tauri-apps/cli` 2.13.1); Gradle is used via the committed wrapper. No global software was installed in Phase 0.
- Every new dependency requires license/security/maintenance review before approval (D-021).

## 20. License Information

- Main license: **Apache-2.0** (`LICENSE`), Copyright 2026 MR.Agentic AI.
- Phase 0 added third-party dependencies whose licenses are recorded in `Documents/LICENSE_REGISTRY.md` §2 (metadata-level audit on 2026-12-26): direct dependencies are permissive (MIT / Apache-2.0 / BSD-3-Clause / ISC); no GPL/AGPL dependency is required; transitive MPL-2.0 entries: `certifi` (Python, via httpx), `lightningcss` + win32 binary (frontend build-only), `cssparser`, `cssparser-macros`, `dtoa-short`, `option-ext`, `selectors` (Rust, via Tauri); build-time browser data `caniuse-lite` (CC-BY-4.0); JUnit 4.13.2 (EPL-1.0, Android test-only, not in APK). No third-party media asset is committed; `assets/` media is local-only/Git-ignored until provenance + license verification.
- **Phase 1 additions (D-031, 2026-12-27):** SQLAlchemy 2.1.10 (MIT), Alembic 1.20.1 (MIT), PyYAML 6.0.5 (MIT); transitive Mako 1.4.3 (MIT), MarkupSafe 3.0.4 (BSD-3-Clause). Exact-version OSV.dev queries returned no advisories; recorded in `Documents/LICENSE_REGISTRY.md` §2.1. No new desktop/Android/Rust dependencies.
- Policy: no GPL/AGPL in core; no non-commercial-only weights/assets; verify commercial use for every dependency, model, asset and external service terms. `THIRD_PARTY_NOTICES.md` / SBOM planned before public binary releases.

---

## Version History

| Version | Date | Change |
|---|---|---|
| 0.5.0 | 2026-12-27 | Phase 1 (Backend & Database) implemented and locally validated: SQLite schema v1 (25 tables, 3 FTS5 tables, append-only triggers, 4 seeded providers), Alembic migrations with backup-before-migrate, repositories, bearer/Host/Origin guarded local API (21 HTTP operations on 15 paths + WS `/api/v1/ws/events`), persisted events, honest DB-state Emergency Stop, generated `shared/contracts/` (OpenAPI 3.1 + 5 event JSON Schemas), `scripts/migrate.ps1` + `scripts/export-contracts.ps1`, 81 backend tests; D-030/D-031 recorded; desktop/Android unchanged; docs updated. Push/CI evidence: `TEST_REPORT.md` §8.3. |
| 0.4.0 | 2026-12-27 | D-029 recorded; desktop + Android shell UIs rebuilt to match the owner-approved designs (monochrome gray + violet tokens, new sidebar/Home/AI Chat, separate full-window/full-screen Settings with 11-category/43-entry honest catalogue, Android bottom nav Workspace / AI Chat / Agents / Terminal, Bengali Home hero exception); tests 11 desktop + 8 Android, debug APK rebuilt; `UI_DESIGN_SPEC.md` v0.2 §11, `phase-00.md` §13, `TEST_REPORT.md` §7; no dependency or backend change. |
| 0.3.0 | 2026-12-26 | Phase 0 implemented and validated: backend health skeleton, desktop Tauri/React shell, Android Compose shell + debug APK (D-028), scripts and GitHub Actions CI (run `51984812844` passed all 4 jobs after fixing the `gradlew` mode in `a753cbc`); D-028 and owner approval recorded; dependency audit and all documentation updated. No AI/agent/device features yet. |
| 0.2.0 | 2026-12-26 | Added D-023…D-027 (four providers + free model choice, `.env` + template, `assets/` folder, planning-first); completed planning baseline (provider plan, Stage 2 design drafts, UI spec, phase breakdown); S0 environment probe completed with real results; updated pending items. No app code. |
| 0.1.0 | 2026-12-26 | Documentation baseline created: repository bootstrap, Stage 1 revised for online AI, decisions D-001…D-022 recorded. |

# MR.Agentic AI — Technology Inventory

> **বাংলা সারসংক্ষেপ:** প্রকল্পে নির্বাচিত ও ব্যবহৃত প্রযুক্তির তালিকা, লাইসেন্সের প্রাথমিক অবস্থা ও বর্তমান ব্যবহারের অবস্থা। Phase 0-তে Backend (Python 3.12 + FastAPI), Desktop Shell (Tauri 2 + React 19 + TypeScript + Vite + Tailwind CSS v4) ও Android Shell (Kotlin 2.5 + Compose, AGP 8.13.2, Gradle 8.14.4) বাস্তবে যোগ হয়েছে এবং Debug APK তৈরি হয়। Phase 1-এ Backend-এ SQLAlchemy 2.1.10 + Alembic 1.20.1 + SQLite (FTS5) Database Layer, Schema v1 Migration এবং PyYAML 6.0.5 (Contract Export) যোগ হয়েছে (D-031); SQLite আলাদা প্যাকেজ নয় (Python-এর অন্তর্ভুক্ত)। License Audit ছাড়া কোনো কিছু "Approved" নয়। V1-এ কোনো লোকাল AI মডেল নেই। Four online AI providers (D-023) external service হিসেবে যুক্ত হবে — এগুলোর Terms আলাদাভাবে যাচাই করতে হবে।

Last updated: 2026-12-27
Status legend: `Verified metadata` = license checked via package metadata (not a full legal audit); `Planned` = selected but not added/installed in the repo; `Active` = present in this repo now; `External service` = not distributed code; terms review required.

## 1. Repository & tooling (active)

| Item | Version | License (metadata) | Status | Notes |
|---|---|---|---|---|
| Git | 2.56.0 | GPL-2.0 (dev tool, not linked in app) | Active | Local VCS |
| GitHub CLI (`gh`) | 2.104.0 | MIT | Active | Repo management; dev tool only |
| Apache License 2.0 text | 2.0 | Apache-2.0 | Active | `LICENSE` file |
| `.env` / `.env.example` | — | Project template | Active | Local `.env` ignored; `.env.example` tracked with empty placeholders (not a third-party component) |
| GitHub Actions CI workflow | `.github/workflows/ci.yml` | Project file; uses official actions (`actions/checkout@v4`, `actions/setup-python@v5`, `actions/setup-node@v4`, `actions/setup-java@v4`, `actions/upload-artifact@v4`, `pnpm/action-setup@v4`, `dtolnay/rust-toolchain@stable`) | **Active — verified on GitHub** | 4 jobs: backend, desktop-frontend, android-debug-apk (+ APK artifact), rust-tauri-check; run `51984812844` passed all 4 jobs after fixing `gradlew` executable mode (`a753cbc`) |

## 2. Application stack

### 2.1 Active (installed locally, pinned in lockfiles)

| Layer | Technology | Version | License (metadata) | Status | Notes |
|---|---|---|---|---|---|
| Backend runtime | Python | 3.12.10 (SQLite 3.49.1 bundled, FTS5 enabled) | PSF-2.0 | Active (dev tool) | Isolated venv `backend/.venv` (Git-ignored); `py` default 3.15 must not be used |
| Backend API | FastAPI | 0.168.5 | MIT | Active — Phase 1 | 21 operations on 15 paths under `/api/v1` + WebSocket event feed (see `Documents/API_DOCUMENTATION.md`) |
| Backend server | Uvicorn | 0.58.0 | BSD-3-Clause | Active | Loopback `127.0.0.1:8000` |
| Backend validation | Pydantic / pydantic-settings | 2.14.4 / 2.16.4 | MIT | Active | `MR_AGENTIC_*` settings prefix; non-secret settings only |
| Backend ORM / migrations | SQLAlchemy / Alembic | 2.1.10 / 1.20.1 | MIT | Active — Phase 1 (D-031) | Schema v1 (`0001_initial`), repositories, backup-before-migrate |
| Backend contract export | PyYAML (+ transitive Mako 1.4.3 MIT, MarkupSafe 3.0.4 BSD-3-Clause) | 6.0.5 | MIT | Active — Phase 1 (D-031) | `python -m app.contract_export` → `shared/contracts/` |
| Local database | SQLite | 3.49.1 (bundled with Python 3.12.10) | Public Domain (SQLite) | Active — Phase 1 | Local single-user file `app.db`; FTS5 tables for search (Phase 5 will use them) |
| Backend tests | pytest / httpx | 9.2.0 / 0.29.0 | MIT / BSD-3-Clause | Active (dev) | 81 backend tests after Phase 1 (Phase 0: 6) |
| Backend lint | ruff | 0.17.8 | MIT | Active (dev) | `E, F, I, B, UP` |
| Desktop shell | Tauri | crates `tauri` 2.13.1, `tauri-build` 2.8.1 (`"2"` in `Cargo.toml`) | Apache-2.0 OR MIT | Active | Rust host in `apps/desktop/src-tauri`; `get_app_info` command only |
| Desktop Rust toolchain | rustc/cargo | 1.100.1 | MIT/Apache-2.0 | Active (dev tool) | Standalone MSVC toolchain, `rustup` absent |
| Desktop UI | React / React DOM | 19.3.1 | MIT | Active | Three-panel shell aligned with D-029 design |
| Desktop language/build | TypeScript / Vite | 6.0.3 / 8.4.6 | Apache-2.0 / MIT | Active | `tsc -b && vite build` |
| Desktop styling | Tailwind CSS + `@tailwindcss/vite` | 4.3.5 | MIT | Active | Design tokens in `src/styles/tokens.css` |
| Desktop UI primitives | Radix UI (`react-slot` 1.5.5, `react-tooltip` 1.5.2), `class-variance-authority` 0.7.1, `clsx` 2.1.1, `tailwind-merge` 3.7.3 | see left | MIT / Apache-2.0 | Active | shadcn-style `Button`, tooltip wrapper, status dot |
| Desktop icons | lucide-react | 1.96.0 | ISC | Active | Icon set |
| Desktop state/data | Zustand / TanStack Query | 5.1.1 / 5.108.10 | MIT | Active | UI state store; backend health query |
| Desktop Tauri bridge | `@tauri-apps/api` | 2.13.0 | Apache-2.0 OR MIT | Active | Installed; window/command calls not yet used beyond config |
| Tauri CLI | `@tauri-apps/cli` (npm devDependency) | 2.13.1 | Apache-2.0 OR MIT | Active (dev) | `pnpm tauri dev/build`; no global install |
| Desktop tests | Vitest / jsdom / Testing Library | 5.1.2 / 31.3.0 / react 16.3.3, dom 10.4.2, jest-dom 8.0.0 | MIT | Active (dev) | 11 tests (after D-029 redesign) |
| Desktop lint | ESLint / typescript-eslint / plugins | 10.17.0 / 8.77.0 / react-hooks 7.1.1 / react-refresh 0.5.8 | MIT | Active (dev) | Flat config |
| Android app | Kotlin + Jetpack Compose + Material 3 | Kotlin 2.5.0; Compose BOM 2026.06.01 (Compose 1.11.4 line, Material3 1.4.0) | Apache-2.0 | Active — shell + debug APK | API-36-compatible line; `compileSdk`/`targetSdk` 36, `minSdk` 26 |
| Android build | Gradle Wrapper / Android Gradle Plugin | Gradle 8.14.4 / AGP 8.13.2 | Apache-2.0 | Active (dev) | Wrapper committed (`gradle-wrapper.jar` SHA-256 in `LICENSE_REGISTRY.md`); Kotlin 2.5.0 requires Gradle ≥ 8.14 |
| AndroidX | core-ktx 1.18.0, lifecycle-runtime-ktx 2.10.0, activity-compose 1.12.4 | see left | Apache-2.0 | Active | Newer 1.19+/2.11+/1.13 lines require SDK 37 + AGP 9.1 (not installed) |
| Android tests | JUnit | 4.13.2 | EPL-1.0 (test-only, not in APK) | Active (dev) | JVM unit tests (`AppDestinationTest` 3, `SettingsCatalogTest` 5 = 8) |
| JDK for Android builds | JDK 21 | 21.0.12 | GPL-2.0 with Classpath Exception (dev tool) | Active (dev tool) | `JAVA_HOME` unset; scripts set it |

### 2.2 Planned — not installed yet (later phases)

| Layer | Technology | License (verified metadata / known) | Status | Planned phase / notes |
|---|---|---|---|---|
| Vector/memory search | SQLite FTS5 + Python cosine similarity; `sqlite-vec` candidate only | Public Domain / candidate TBD | Planned | Phase 5 after license/security audit (FTS5 search tables already exist in schema v1) |
| Auth/token libs, keychain adapter | TBD after audit | TBD | Planned | Phase 2 |
| Android network / pairing (Phase 7) | Ktor Client / OkHttp, CameraX/ML Kit or ZXing (candidates) | TBD (license audit required) | Planned | Not approved yet |
| AI execution | **Online AI providers via user API key** — Google Gemini, OpenRouter, OpenCode, Kilo Code | External services — terms review pending | Planned | Phase 3; one OpenAI-compatible transport + provider profiles; **no local models** (D-019, D-023) |
| Provider key storage | Local `.env` (dev) / OS keychain (Windows Credential Manager/DPAPI via audited library) | Project / candidate TBD | Planned | `.env` template created; app keychain library not chosen |
| Voice (Phase 8) | Online STT/TTS provider | External service — terms TBD | Planned | 30 Bengali samples provided by owner (`assets/voice-samples/` proposed) |
| Avatar/3D (Phase 9) | Godot 4 | MIT | Deferred | Not installed now |
| Windows automation probe | Python libraries (e.g. psutil, pywinauto/UIAutomation) | TBD (license audit required) | Planned for Stage 1 S3 / Phase 6 | Not approved yet |
| Python packaging | Tauri bundler / Python sidecar packaging (method TBD) | TBD | Planned | Verify in S6 (ADR-009) |

Full dependency-by-dependency license details: `Documents/LICENSE_REGISTRY.md`.

## 3. External online AI services (not distributed code; D-023)

| Service | Provider ID | Base URL (OpenAI-compatible path) | Env var | Terms / docs status |
|---|---|---|---|---|
| Google Gemini | `gemini` | `https://generativelanguage.googleapis.com/v1beta/openai/` | `GEMINI_API_KEY` | Docs verified 2026-12-26 (`https://ai.google.dev/gemini-api/docs/openai`); terms review pending; live tests not run |
| OpenRouter | `openrouter` | `https://openrouter.ai/api/v1` | `OPENROUTER_API_KEY` | Docs verified 2026-12-26 (`https://openrouter.ai/docs`); terms review pending; live tests not run |
| OpenCode | `opencode` | `https://opencode.ai/inference` (OpenAI-compatible `/openai/v1/chat/completions`); Go mode base `https://opencode.ai/inference/go` | `OPENCODE_API_KEY` | Docs verified 2026-12-26 (`https://opencode.ai/docs/console/api/`); free-tier models only usable inside OpenCode (other clients get HTTP 403); terms review pending; live tests not run |
| Kilo Code (Kilo AI Gateway) | `kilocode` | `https://ai-gateway.kilo.ai/api/v1` | `KILO_API_KEY` | Docs from `Kilo-Org/kilocode` gateway docs; terms review pending; live tests not run |

Full details: `plan/PROVIDER_INTEGRATION_PLAN.md`.

## 4. Tools installed on dev PC (not shipped in app) — S0 verified 2026-12-26, Phase 0 additions noted

Python 3.12.10 (plus 3.15 default via `py`, 3.11, uv 3.11.17); Node 26.13.1; npm 11.20.0; pnpm 12.15.0; rustc/cargo 1.100.1 (standalone, no rustup); MSVC 14.51.36231 + Windows SDK 10.0.26100.0 (VS 18 Community/BuildTools); WebView2 Runtime 159.0.4402.78; Java 21.0.12 LTS + JDK 21; Android SDK platforms 33–36, build-tools 35.0.0/36.0.0, adb 1.0.41, cmdline-tools latest, emulator dir (no AVD confirmed); Docker 29.9.2; VS Code. **Phase 0 additions (local only, not committed):** backend venv packages via `pip install -r backend/requirements-dev.txt`; desktop `node_modules` via `pnpm install` (269 packages); Gradle 8.14.4 distribution downloaded by the committed wrapper; `@tauri-apps/cli` installed locally in `apps/desktop/node_modules`. **Phase 1 additions (local only, not committed):** SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5 (+ Mako 1.4.3, MarkupSafe 3.0.4) installed into the same Git-ignored `backend/.venv` on 2026-12-27. Still not installed globally: Tauri CLI, Gradle CLI, Godot; no Android device attached at S0.

## 5. Removed / out of V1 scope

- Local LLM runtimes/models (llama.cpp, Qwen, etc.) — **not used in V1** (D-019). Historical research: `plan/stage1/TECHNOLOGY_EVALUATION_MATRIX.md`.
- Local Bengali STT/TTS models — not used in V1.
- Godot — deferred to Phase 9.
- Server Mode infra (PostgreSQL/pgvector, Valkey, NATS, LiveKit, Keycloak, observability) — Phase 11 only.
- i18next — not installed; the App UI is English-only (D-015), so no i18n framework was needed in Phase 0.

## 6. Rules

- No dependency is "Approved" until license + security + maintenance check (D-012, D-021).
- Record exact pinned versions and lockfile status when dependencies are added.
- Update this inventory whenever a dependency is added, upgraded or removed.

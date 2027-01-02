# MR.Agentic AI — Security Report

> **বাংলা সারসংক্ষেপ:** Phase 0-তে প্রথম অ্যাপ্লিকেশন কোড যোগ হয়েছে — Local FastAPI Backend, Desktop UI Shell (Tauri/React) ও Android Compose Shell (Debug APK)। Phase 1-এ Backend-এ SQLite Database Layer (Schema v1, SQLAlchemy + Alembic), Bearer-token Protected Local API, Host/Origin Allowlist, একই Error Envelope, Append-only Audit/Event Log, সীমিত WebSocket Event Feed এবং Honest Emergency Stop যোগ হয়েছে; Desktop ও Android-এর কোড অপরিবর্তিত। `.env` Git-ignored এবং এতে এখনো কোনো আসল key নেই। Phase 0 ও Phase 1-এর Security Review, Residual Gap (যেমন Tauri CSP এখনো সেট করা হয়নি, Desktop এখনো নতুন API ব্যবহার করে না) ও পরবর্তী Phase-এর Plan এখানে সৎভাবে লিপিবদ্ধ।

Last updated: 2026-12-27
Current stage: **Phase 1 implemented and under final validation** (2026-12-27) on top of completed Phase 0 (validated 2026-12-26; D-029 UI redesign validated, pushed and CI-verified 2026-12-27, commit `72e53c0`, CI run `52075740436`). See `Documents/TEST_REPORT.md` §5, §7 and §8.

## 1. Current scope

- **Application code (Phase 0 shells, unchanged in Phase 1):**
  - Desktop: Tauri 2 host (single `get_app_info` command returning compile-time name/version, `core:default` capability) + React UI shell (no untrusted content, no simulated data, real backend health fetch only). It does not call any Phase 1 authenticated endpoint yet.
  - Android: Jetpack Compose shell aligned with the owner-approved D-029 design (bottom nav Workspace / AI Chat / Agents / Terminal; Settings is a separate full screen); **no `uses-permission` entries** in the manifest (`allowBackup="false"`); no network code, no stored keys; debug-signed APK for local sideload only (D-028). No new dependency, permission or network permission was added by the D-029 redesign.
- **Application code (Phase 1 backend):**
  - **Local API guard (`app/security/guard.py`, outermost middleware):** Host allowlist (`127.0.0.1`, `localhost`, `[::1]`, optional port; malformed/userinfo/path hosts rejected → `400 invalid_host`), Origin allowlist for any request carrying `Origin` (→ `403 origin_not_allowed`), constant-time bearer-token check (`hmac.compare_digest`) on every route except `GET /api/v1/health`, CORS preflight allowed only from allowlisted Host+Origin without a token. The OpenAPI docs UI (`/docs`, `/redoc`, `/openapi.json`) is disabled on the running app.
  - **Database:** SQLite schema v1 with FK enforcement (`PRAGMA foreign_keys=ON`), WAL; `audit_log` and `task_events` are append-only through DB triggers (UPDATE/DELETE abort); no API key or raw pairing token column is written by any Phase 1 code path. Migration makes an integrity-checked pre-migration backup of an existing DB before upgrading.
  - **Data exposure:** provider keys are read only from process env vars and never returned (`configured` boolean + env var name only); validation errors do not echo rejected inputs; unknown settings keys do not echo values; `audit_log.ip_address` is never returned by the API; unexpected exceptions return a generic `500 internal_error` with no traceback/SQL; every response carries `X-Request-Id`.
  - **Events:** persisted monotonic sequence (`task_events.seq`) committed before publish; WebSocket `/api/v1/ws/events` accepts the token via `Authorization` header or a first `auth` frame within 5 s (never in the URL), enforces Host/Origin before accept (close `1008`), closes `4401` unauthorized / `4400` bad `after_seq` / `1013` slow consumer, and replays only persisted events.
  - **Logging:** `configure_logging()` installs `RedactingFilter` on every root handler covering message, args, cached exception text, formatted tracebacks and stack info; the filter is idempotent.
  - **Honest limits:** no AI calls, no tool execution, no device control, no pairing, no profile/App Lock, no keychain storage yet; Emergency Stop operates on DB state only (no worker process exists to interrupt).
- **Repository:** public GitHub repo with plans, docs, LICENSE, README, `.gitignore`, tracked `.env.example` (empty placeholders), `assets/**/README.md`, Phase 0 shells + Phase 1 backend source/lockfiles/contracts/scripts and the verified `.github/workflows/ci.yml` workflow.
- **Local secrets:** `C:\MR.Agentic AI\.env` exists locally (Git-ignored; verified) with four empty placeholders (`GEMINI_API_KEY`, `OPENROUTER_API_KEY`, `OPENCODE_API_KEY`, `KILO_API_KEY`). **No real keys have been added yet.** Owner will paste keys locally; never in chat/source/docs.
- Local-only data: `new app/` (empty), `old file/` (legacy archive), `.env`, `assets/` media files, `backend/.venv`, `node_modules`, Rust `target`, Android `build`/`.gradle`, APK — excluded by `.gitignore`.

## 2. Security checks (2026-12-26)

| Check | Method | Result |
|---|---|---|
| Secrets committed | `scripts/validate.ps1` secret scan + external validator over tracked/candidate text files; `git status` review | 0 findings; see `Documents/TEST_REPORT.md` §5 |
| `.env` is ignored, `.env.example` is tracked | `git ls-files -- .env` / `git check-ignore -v .env` | `.env` not tracked; empty placeholder template tracked |
| `.env` contains real keys | Value inspection (not printed) | All four values empty at last check |
| Assets media ignored | `.gitignore` + validator guards | Only READMEs under `assets/` tracked; no media |
| Ignored local folders and build outputs | `git ls-files`, `git check-ignore -v` | `new app/`, `old file/`, `.venv`, `node_modules`, `target`, `dist`, `.gradle`, `build`, `*.apk` not tracked |
| Backend CORS | Unit test + live smoke (`Origin` allowed vs `http://evil.example`) | Allowed origin echoed; unknown origin gets no `Access-Control-Allow-Origin` |
| Backend binding | `scripts/dev-backend.ps1` uses `--host 127.0.0.1` | Loopback only |
| Health response leaks secrets | Unit test asserts no `api_key` text; live response inspected | Clean (`status`, `app`, `version`, `environment` in Phase 0; `schema_version` added in Phase 1) |
| Redaction | Unit tests for text / mapping / log record | Passed |
| Android APK permissions | `aapt2 dump badging` on built APK | No requested permissions except auto-generated `ai.mragentic.companion.DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION`; `allowBackup=false` |
| Android APK signature | `apksigner verify --print-certs` | Valid Android Debug certificate (debug build; not for public release) |
| Android manifest/backup | `AndroidManifest.xml` review | No `INTERNET` permission yet; backup disabled |
| Tauri capability | `capabilities/default.json` review | Only `core:default`; single `get_app_info` command; no filesystem/shell/HTTP plugins |
| Dependency licenses | Read from package metadata / POM / Cargo.lock; recorded in `LICENSE_REGISTRY.md` | Direct deps permissive; no GPL/AGPL required; transitive MPL-2.0 entries recorded; no non-commercial-only deps |
| Dependency vulnerability scan | No dedicated audit tool (e.g. `pip-audit`, `npm audit`, `cargo audit`) was run in Phase 0 | **NOT RUN** — Phase 1 added only exact-version OSV.dev queries for the 5 new Python packages (see §2.1/§7); no full scanner and no findings claimed for other packages |
| GitHub Actions workflow | Review + real GitHub runs | `permissions: contents: read`; verified on GitHub — run `51984812844` passed all 4 jobs after fixing the `gradlew` executable bit (`a753cbc`); first run `51984436038` failed only in `android-debug-apk` (`Permission denied`) |
| Read-only S0 probe | (earlier) PowerShell read-only commands | No system changes made |

### 2.1 Phase 1 security checks (2026-12-27)

| Check | Method | Result |
|---|---|---|
| Route protection | `backend/tests/test_auth.py` (18 tests) — every HTTP route except health answers 401 without/with wrong/malformed token; health is exempt but still Host/Origin-guarded; 404/405/422/500 envelopes; unique request IDs | Passed |
| Token comparison | Code review (`hmac.compare_digest`) + auth tests | Constant-time comparison; token never accepted in URL |
| Host allowlist | `test_auth.py` — allowed `127.0.0.1`, `localhost`, `[::1]` with ports; denied `testserver`, `evil.example`, `localhost:80@evil.example`, `localhost\@evil.example`, `[::1` | Passed (400 `invalid_host`) |
| Origin allowlist + CORS | `test_auth.py` — allowed origins echoed; denied origin → 403 `origin_not_allowed`; preflight allowed only for allowlisted Host+Origin; wildcard not used | Passed |
| API keys never exposed | `test_api_domain.py` — fake provider keys from env appear in no boot/provider/error response; unknown setting key value not echoed; `api_key` PATCH body rejected; `test_auth.py` fake env key leak check | Passed |
| Secret redaction in logs | `test_phase0.py` redaction tests + logging filter review (message, args, exc_text, traceback, stack info) | Passed |
| Error envelope leaks | `test_auth.py` + `test_api_domain.py` — validation errors only `loc/msg/type`; 500 has no internals; `request_id` present | Passed |
| Audit/event tamper resistance | `test_audit_append_only.py` (5) + `test_schema_constraints.py` — UPDATE/DELETE on `audit_log`/`task_events` aborted by DB triggers | Passed |
| Audit API privacy | `test_api_domain.py` — `ip_address` absent from every audit row shape | Passed |
| WebSocket auth/limits | `test_events.py` (16) — header and first-frame auth, 4401 wrong token/non-auth frame, 1008 bad Origin, 4400 invalid `after_seq`, replay/live dedupe, overflow sentinel → 1013 | Passed |
| Emergency Stop | `test_api_domain.py` — only non-terminal work stopped; terminal task/approved approval/completed command untouched; audit row `critical`; repeat call safe; event persisted before publication | Passed |
| Migrations & backup | `test_migrations.py` (6) — backup created and integrity-checked before upgrading an existing DB; idempotent; downgrade/re-upgrade with data | Passed |
| Dependency licenses & advisories | D-031 — SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5, Mako 1.4.3, MarkupSafe 3.0.4: MIT/BSD-3-Clause; exact-version OSV.dev queries returned no advisories (2026-12-27) | Recorded in `LICENSE_REGISTRY.md` §2.1 |
| Secret scan + docs validation | `scripts/validate.ps1` and planning validator over tracked/candidate files (2026-12-27) | See `Documents/TEST_REPORT.md` §8 |

## 3. Phase 0 controls implemented

- **Least exposure:** backend exposes one liveness route with no secrets; loopback binding; explicit CORS list; `GET` only.
- **Secret hygiene:** API keys excluded from Phase 0 settings object; redaction helpers for logs/errors; `.env` ignored; secret scan automation in `scripts/validate.ps1`.
- **No dangerous capability yet:** no tool execution, no file/system access, no shell plugin, no Android network permission, no stored credentials — the agentic attack surface is not present in Phase 0.
- **Desktop shell integrity:** Tauri `core:default` capability only; no remote URLs loaded; App UI has no HTML injection of untrusted content.
- **Supply chain:** pinned direct versions + committed lockfiles (Python freeze, pnpm lock, Cargo lock, Gradle version catalog + wrapper); Gradle wrapper jar from official Gradle `v8.14.4` tag with recorded SHA-256; AndroidX versions checked against AAR metadata before adopting; no unapproved global installs.
- **CI workflow:** least-privilege (`permissions: contents: read`); mirrors local lint/test/build steps; executed on GitHub — run `51984812844` passed all 4 jobs; the first run exposed a missing executable bit on `gradlew`, fixed in commit `a753cbc`.

### Phase 1 backend controls implemented (2026-12-27)

- **Authentication/authorization at the edge:** per-launch bearer token (`MR_AGENTIC_API_TOKEN`, ≥ 32 chars, validated at settings load), `hmac.compare_digest` comparison, only `GET /api/v1/health` exempt; Host and Origin allowlists checked before routing for HTTP and WebSocket; CORS preflight restricted to allowlisted origins; no wildcard CORS; no token in URLs.
- **Least data exposure:** provider keys stay in process env; responses expose only `configured`/`key_env_var`; settings allowlist of four non-secret keys; Pydantic models use `extra="forbid"` on write bodies; validation errors omit raw input; generic 500 body; `audit_log.ip_address` never serialized; docs UI disabled.
- **Database integrity:** FKs enforced per connection; CHECK/UNIQUE constraints in schema; append-only triggers on `audit_log`/`task_events`; soft delete hides rows from every API query; backup + `PRAGMA integrity_check` before upgrading an existing DB.
- **Event delivery:** persisted-before-publish ordering (`commit_and_publish`); bounded per-subscriber queue with overflow sentinel closing `1013`; WebSocket handshake guard `1008`; first-frame auth timeout 5 s; replay-then-live with duplicate suppression.
- **Emergency Stop:** single transaction stops non-terminal tasks, cancels `pending` approvals and active remote commands, persists events + critical audit row, then publishes; idempotent on repeat calls. Real worker interruption is still future work (Phase 4).
- **Logging hygiene:** redacting filter on every root handler (message, args, exception text/traceback, stack info); access log lines record method/path/status/request-id, not query secrets.

## 4. Planned application security controls (design baseline in `plan/stage2/SECURITY_ARCHITECTURE.md`)

- **Authorization outside the LLM:** Policy Engine + risk tiers (R0–R3) enforce permissions; the model only proposes actions.
- **Approvals:** higher-risk actions show a human-readable preview and require explicit confirmation (per-action for R3); remote Android approval limited to R0/R1.
- **Emergency Stop:** cancels running tasks, pending approvals and device commands; latency target ≤ 1 s.
- **Untrusted input handling:** web pages, files, notifications and tool outputs treated as untrusted; prompt-injection mitigations; tool output sanitization; workspace jail.
- **Secrets:** user API keys come from local `.env` (dev, ignored) or OS keychain via a `SecretStore` adapter (planned; library to be license/security audited); never logged; redaction; never returned by API. Keys read only by the backend process.
- **Online AI data flow:** prompts/content sent to the user-configured provider (Google Gemini, OpenRouter, OpenCode or Kilo Code per D-023) leave the local machine; the UI must disclose this and allow provider/model choice. Local chat history/data stays local.
- **Audit log:** append-only records for tool execution, approvals, permission changes, device commands and pairing.
- **Android remote access:** V1 LAN-only; QR + one-time token pairing; mTLS/device tokens planned; device revocation; no unauthenticated control.
- **Local API:** binds 127.0.0.1 only; per-launch session token; Host/Origin allowlist beyond CORS; no wildcard CORS.
- **Windows device agent:** runs without requiring Admin for normal tasks; never bypasses UAC; restricts file operations to permitted workspace; benign-app prototype tests only.
- **Dependencies & assets:** license + security audit before adding; lockfiles committed; `assets/` media Git-ignored until provenance verified; `THIRD_PARTY_NOTICES.md` and SBOM planned.

## 5. Online-AI specific threats & mitigations

| Threat | Mitigation |
|---|---|
| API key leakage (logs, repo, UI, screenshots) | `.gitignore` blocks `.env`/keys; `.env.example` only with empty placeholders; secret scan before every push; OS keychain in app; redacted logs; key never returned by API |
| Prompt injection via web/file/tool content | Policy engine outside model; untrusted-content tagging; approvals; workspace jail |
| Data sent to third-party provider | Explicit user configuration and disclosure; local data remains local; provider terms/privacy reviewed before release (pending) |
| Provider outage / rate limit | Clear error states; no crash; no silent fake responses; no silent model/provider switching |
| Free-tier / plan restrictions (e.g., OpenCode free models → HTTP 403 outside OpenCode) | Documented in provider plan; honest error message; user selects a supported paid/Go model or another provider |
| Excessive cost from agent loops | Bounded steps/tool calls/timeouts (design); real usage display only from provider responses; no invented costs |
| Untrusted HTML in UI/content | UI renders text safely; no raw HTML injection from model/tool content; attachment handling limits (design) |

## 6. Security testing status

- Completed in Phase 0: backend CORS/secret-redaction/port-validation tests, live health smoke, desktop unit tests for honest states (no fake messages/data), launch smoke, Android JVM tests, APK permission/signature inspection, repository secret scan, ignore/excluded-path guards, license audit. Evidence: `Documents/TEST_REPORT.md` §5 and §7.
- Completed in Phase 1 (2026-12-27): 81 backend tests (auth/guard 18, events/WebSocket 16, domain API 15, schema constraints 10, migrations 6, Phase 0 regression 6, audit append-only 5, contracts 5), full `scripts/validate.ps1` (backend lint+81 tests, desktop typecheck/lint/11 tests/build, Android debug APK/JVM tests, secret scan), manual CLI migration run on a temp DB, planning docs validator. Evidence: `Documents/TEST_REPORT.md` §8.
- **Not run (Phase 1):** dedicated dependency vulnerability scanners (`pip-audit`, `npm audit`, `cargo audit`, Gradle dependency check) — only exact-version OSV.dev queries for the five new Python packages were done; no dynamic/penetration test; no interactive desktop run against the new authenticated API (desktop UI is unchanged and still calls only the token-exempt health route); no on-device Android run; no WebSocket load test beyond queue-overflow unit test.
- Next security work (Phase 2+): desktop/Android consumption of the bearer token without exposing it to web content, App Lock + keychain adapter for API keys, Tauri CSP hardening and verification, full supply-chain scan tooling in CI, permission/approval engine tests when tools exist, LAN pairing protocol security review.

## 7. Known gaps

- **Tauri CSP is `null`** in `apps/desktop/src-tauri/tauri.conf.json` (Phase 0 default) — no content security policy enforced yet; harden in Phase 2 before the desktop UI handles authenticated API data or model output.
- **Desktop and Android shells do not use the Phase 1 authenticated API yet** — the desktop still calls only the token-exempt health route; no token storage/distribution to the frontend has been designed or implemented (Phase 2).
- **No worker process to stop** — Phase 1 Emergency Stop changes database state (tasks/approvals/remote commands) and records events; cancelling actual running work only becomes real when Phase 4 adds the task runner.
- **No keychain adapter yet** — provider keys are read from process environment variables only; desktop does not yet launch the backend or inject `MR_AGENTIC_API_TOKEN` automatically (Phase 2).
- **Dependency vulnerability scan — only partial:** exact-version OSV.dev queries were run for the five Phase 1 additions (no advisories); no full `pip-audit`/`npm audit`/`cargo audit`/Gradle scan is integrated in CI yet (scan tools not installed/approved).
- **Migration backup scope:** the pre-migration backup covers file-based SQLite databases; non-SQLite URLs are not supported by the backup routine.
- **CI actions pinned by tag only** (not SHA) — `sha_pinning_required` is false on the repository; SHA-pinning is a future supply-chain hardening item.
- **Debug-signed APK only** — Android debug keystore is not a release identity; signed release + distribution process comes later (D-004/D-028).
- **Online provider terms/privacy not reviewed** (docs verified only; keys not added).
- Keychain storage library choice, SQLite-at-rest encryption decision, App Lock design and pairing protocol details are still drafts awaiting implementation phases.
- Local `.env` protection relies on Windows user-account file permissions until the OS keychain flow is implemented.
- Real API keys are not present yet; when the owner adds them, they remain local-only and secret scans will continue to verify they never enter Git.

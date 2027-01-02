# Phase 01 — Backend & Database

> Status: COMPLETED (local validation passed, commits pushed and GitHub Actions CI passed 2026-12-27)
> **Only mark COMPLETED after all required validation passes, the commit is pushed, CI passes and documentation is updated.**

- Phase Number: 01
- Phase Name: Backend & Database
- Status: COMPLETED
- Started: 2026-12-27
- Completed: 2026-12-27
- Owner approval: Owner directed starting Phase 1 on 2026-12-27 (D-030). Phase 1 dependencies approved after audit (D-031).

## 1. Phase Objective

Production-shaped local backend foundation: layered FastAPI app, SQLAlchemy 2 + Alembic + SQLite schema v1 for all V1 tables, repositories, versioned events, health/status API and contract tests. Milestone: migrations and schema tests pass.

## 2. Requirements

- Alembic `0001_initial` creates all V1 tables from `plan/stage2/DATABASE_SCHEMA.md` (FKs, CHECKs, UNIQUEs, indexes, FTS5 tables/triggers, four seeded providers disabled).
- DB layer: SQLite PRAGMAs (WAL, foreign keys, busy_timeout, synchronous), session dependency, repositories, UTC/UUID helpers, backup-before-migrate routine.
- Real endpoints: health/boot/status, non-secret settings, conversations/messages CRUD basics (no AI), tasks/task_events, append-only audit_log, provider configuration rows.
- Event system: persisted monotonic sequence in `task_events`, in-process publisher, authenticated WebSocket `/api/v1/ws/events`, catch-up endpoint `after_seq`.
- Security baseline: per-launch bearer token middleware (health exempt), Host/Origin allowlist, error envelope, request ID and redacted logging, API-key-never-returned tests.
- Contracts: `shared/contracts/openapi.yaml` exported from the app plus event JSON Schemas; contract tests keep them in sync.
- Scripts: `scripts/migrate.ps1`, `scripts/export-contracts.ps1`; CI lint + pytest.
- Validation: migration up/down, schema constraints, append-only audit/events, event ordering, auth, backup-before-migrate, secret exposure tests; docs updated.

## 3. Implementation Details

- `app/db/models/*` (25 tables): `conversations`, `messages`, `devices`, `pairing_sessions`, `remote_commands`, `sync_outbox`, `usage_records`, `memory_items`, `memory_embeddings`, `documents`, `document_chunks`, `notes`, `workspace_projects`, `workspace_files`, `settings`, `providers`, `provider_models`, `personas`, `agents`, `tasks`, `task_steps`, `task_events`, `approvals`, `tool_executions`, `audit_log` — with the FKs, CHECK constraints, UNIQUE constraints and indexes from the schema design.
- `app/db/engine.py`, `app/db/session.py`, `app/db/migrate.py`: SQLite connection PRAGMAs (`foreign_keys=ON`, `busy_timeout=5000`, `journal_mode=WAL`, `synchronous=NORMAL`), session factory, and the backup-before-migrate routine: a fresh DB upgrades directly; a DB already at head is a no-op; an existing DB behind head is backed up first to `<backup_dir>/app-<UTC timestamp>.db` (SQLite online backup API + `PRAGMA integrity_check`), then upgraded; the migration is recorded in the audit log (`migration` category, action `schema.migrated`, `from_revision`/`to_revision`/`backup_file`).
- `alembic/versions/0000_base.py` + `0001_initial.py`: `0000_base` is the empty base revision; `0001_initial` creates all 25 tables, three FTS5 virtual tables (`messages_fts` on `content_text`, `document_chunks_fts` on `content`, `notes_fts` on `title, content_text`; `unicode61 remove_diacritics 2`, external-content with `*_fts_ai/ad/au` sync triggers), append-only triggers on `audit_log` and `task_events` (UPDATE and DELETE abort), and seeds the four disabled provider rows (`gemini`, `openrouter`, `opencode`, `kilocode` — deterministic UUIDv5 ids, `enabled=0`, `key_source='none'`, `key_ref` = env var name). `downgrade()` drops triggers and tables in dependency order (including `approvals` after `tool_executions` to resolve the FK cycle); both directions are tested with seeded rows.
- `app/db/repositories/*` (9 modules): audit, settings, providers, conversations, messages, tasks, task_events, approvals and remote_commands queries. Audit/event append is insert-only; `audit_log` and `task_events` reject UPDATE/DELETE through DB triggers.
- **API** (`app/api/*`, `app/main.py`): 21 HTTP operations on 15 paths under `/api/v1` (OpenAPI 3.1 in `shared/contracts/openapi.yaml`) plus `WS /api/v1/ws/events`. `create_app(settings=None)` wires lifespan startup (logging, migrations, engine/session factory/publisher/schema version on `app.state`, engine dispose on shutdown); module-level `app = create_app()` touches no DB until startup. Health returns `status, app, version, environment, schema_version` and is the only token-exempt route. Boot status reports honest Phase 1 state (`app_lock.state = not_configured`, all six feature flags `false`, `active_profile = null`, providers in fixed order). Providers: list + `PATCH` of `enabled`, `opencode_mode` (OpenCode only; `null` clears it), `base_url_override` (https, or http only for loopback, no credentials/query/fragment, ≤2048 chars); unknown fields rejected (`extra="forbid"`); keys never returned (`configured` = env var non-empty, `key_source` = `env` / `keychain` / `none`; effective source is stored non-`none` value, else `env` if configured, else `none`); PATCH writes audit `provider_config`/`provider.updated`. Settings: 4-key allowlist (`profile.display_name`, `chat.default_provider_id`, `chat.default_model_id`, `ui.reduce_motion`), unknown keys → 422 `details={field:"body", key, reason:"unknown_setting"}` with no echo of the value; setting a value equal to its default deletes the override; whole patch atomic; audit `settings`/`settings.updated` only when `changed_keys` is non-empty. Conversations: create/list/get/patch/soft-delete (DELETE → 204), keyset cursor pagination (`{created_at, id}` base64url JSON, invalid → 422 `details.field="cursor"`), persona/agent existence validated against the DB, messages append (role forced `user`, status `complete`, 1–32000 chars), `last_message_at`/`updated_at` updated, `chat.updated` emitted, message list supports `after_seq` and `limit`. Tasks: create (`queued`, emits `task.created`), list/filter by status, detail with ordered `steps`, `POST /{id}/cancel` (200, emits `task.status_changed` with `reason: "user_requested"` and audit `tool`/`task.cancelled`; terminal → 409 `conflict`), `/events` (404 for unknown task). Audit: newest-first `seq` pagination, filters `category`, `from`/`to` timestamps, never exposes `ip_address`. Emergency Stop: single transaction stops all non-terminal tasks (`task.status_changed` reason `emergency_stop`), cancels `pending` approvals and active (`received`/`queued`/`sent`) remote commands, commits, then publishes; writes `audit_log` (`permission`/`emergency_stop`/`critical`) with counts and `event_seq`, plus an `emergency_stop` event (`by: "user"`); safe to call repeatedly (idempotent on already-terminal rows, new event each time).
- **Security middleware** (`app/security/guard.py`): `LocalApiGuardMiddleware` is the outermost middleware (`CORSMiddleware` sits inside it) — enforces Host allowlist (`127.0.0.1`, `localhost`, `[::1]` with optional port; rejects `@ / ? \ # ;` tricks → 400 `invalid_host`), Origin allowlist for browser callers (denied → 403 `origin_not_allowed`), CORS preflight (`OPTIONS` + `Access-Control-Request-Method`) passes to CORS only after Host/Origin check, and `Authorization: Bearer <token>` on every route except `GET /api/v1/health` (constant-time comparison via `hmac.compare_digest`). Health is guarded by Host/Origin too. `docs_url`, `redoc_url` and `openapi_url` are disabled on the running app. WebSocket `/api/v1/ws/events`: bearer header or first-frame `{"type":"auth","token":...}` within 5 s; tokens never in URL; errors as `{"type":"error",...}` + close code (`4401`, `4400`, `1013` slow-consumer, `1008` bad Host/Origin before accept).
- **Error envelope** (`app/api/errors.py`, `app/core/errors.py`): `{"error": {"code", "message", "details", "request_id"}}` for every non-2xx response, with `X-Request-Id` echoed on all responses; `RequestValidationError` → 422 `validation_error` with `details.errors` items only `loc`/`msg`/`type` (no input echo); mapped `StarletteHTTPException` codes; unexpected exceptions → 500 `internal_error` without internals; request logs are structured and redact secrets.
- **Event system** (`app/events/*`): persisted monotonic `seq` in `task_events` (append-only, doubles as the event store — no separate outbox table); envelopes `{v, seq, id, ts, type, payload}` validated by Pydantic with wire aliases (`from`/`to`); `commit_and_publish` guarantees DB commit before publish; in-process `EventPublisher` (thread-safe, per-subscriber bounded queue, overflow sentinel) delivers live events after replay; WS subscribes before replay, replays `seq > after_seq`, then sends `{"type":"ready","latest_seq", "replayed"}`, then live events skipping `seq <= replayed_through_seq`; overflow closes `1013`. Phase 1 event types: `task.created`, `task.status_changed`, `chat.updated`, `emergency_stop`. `GET /api/v1/events/history?after_seq&limit&task_id` returns `{items, has_more, latest_seq}`.
- **Contracts**: `backend/app/contract_export.py` (CLI `python -m app.contract_export --out ../shared/contracts`) injects `bearerAuth` per operation (`security: []` and no 401 for health), removes 401 from the exempt health op, and writes `openapi.yaml` + `events/envelope.schema.json` + one JSON Schema per emitted payload (`task.created`, `task.status_changed`, `chat.updated`, `emergency_stop`). `tests/test_contracts.py` regenerates everything and compares byte-for-byte; it also checks route/operation coverage (20 expected HTTP ops, 15 paths) and that no local absolute paths leak into contracts.
- **Scripts**: `scripts/migrate.ps1` (runs `python -m app.db.migrate` with optional `--database-url`/`--backup-dir`), `scripts/export-contracts.ps1` (runs the contract exporter).
- **Still not implemented (by design):** no AI/provider calls, no model or API key entry, no keychain adapter, no tool execution, no task runner/worker, no memory features, no device control, no Android pairing, no UI changes (desktop/Android shells untouched in Phase 1). Task creation/cancel and message append are honest CRUD foundations; a task stays `queued` until a later phase adds a worker.

## 4. Files Created

Backend (new):

- Alembic: `backend/alembic.ini`, `backend/alembic/env.py`, `backend/alembic/script.py.mako`, `backend/alembic/versions/0000_base.py`, `backend/alembic/versions/0001_initial.py`.
- API: `backend/app/api/__init__.py`, `audit.py`, `conversations.py`, `deps.py`, `errors.py`, `events.py`, `pagination.py`, `providers.py`, `router.py`, `schemas.py`, `serializers.py`, `settings.py`, `settings_spec.py`, `system.py`, `tasks.py`.
- Core additions: `backend/app/core/errors.py`, `backend/app/core/utils.py`; CLI `backend/app/contract_export.py`.
- Database: `backend/app/db/__init__.py`, `base.py`, `engine.py`, `migrate.py`, `session.py`; `backend/app/db/models/__init__.py`, `chat.py`, `devices.py`, `knowledge.py`, `system.py`, `tasks.py`; `backend/app/db/repositories/__init__.py`, `approvals.py`, `audit.py`, `conversations.py`, `events.py`, `messages.py`, `providers.py`, `remote_commands.py`, `settings.py`, `tasks.py`.
- Events: `backend/app/events/__init__.py`, `payloads.py`, `publisher.py`.
- Security: `backend/app/security/__init__.py`, `guard.py`.
- Tests: `backend/tests/conftest.py`, `test_api_domain.py`, `test_audit_append_only.py`, `test_auth.py`, `test_contracts.py`, `test_events.py`, `test_migrations.py`, `test_schema_constraints.py`.

Contracts and scripts (new):

- `shared/contracts/openapi.yaml`; `shared/contracts/events/envelope.schema.json`, `chat.updated.schema.json`, `emergency_stop.schema.json`, `task.created.schema.json`, `task.status_changed.schema.json`.
- `scripts/export-contracts.ps1`, `scripts/migrate.ps1`.
- `Documents/phases/phase-01.md` (this file).

No desktop, Android, Rust or asset files were created.

## 5. Files Modified

- Backend: `backend/app/core/config.py` (Phase 1 settings: database URL, backup dir, API token min length 32, log level, allowed origins, provider env key detection), `backend/app/core/logging.py` (redaction filter now covers exception tracebacks/stack info), `backend/app/main.py` (app factory, lifespan migrations/state, guard + CORS, error handlers, docs disabled, health `schema_version`), `backend/tests/test_phase0.py` (updated for Phase 1 `schema_version` and 403 `origin_not_allowed`, plus logger redaction checks), `backend/pyproject.toml` (description), `backend/requirements-dev.txt` and `backend/requirements.lock` (pinned SQLAlchemy/Alembic/PyYAML and transitive Mako/MarkupSafe).
- Contracts: `shared/contracts/README.md` (rewritten for the generated Phase 1 contracts, auth/error/WS conventions, regenerate instructions).
- Docs: `Documents/phases/phase-01.md` (new), `Documents/API_DOCUMENTATION.md`, `Documents/DATABASE_DOCUMENTATION.md`, `Documents/TEST_REPORT.md` (§8 added; later sections renumbered), `Documents/SECURITY_REPORT.md`, `Documents/CHANGELOG.md`, `Documents/DOCUMENT.md`, `Documents/PROJECT_STATUS.md`, `Documents/PHASE_TRACKER.md`, `Documents/DEPLOYMENT_GUIDE.md`, `Documents/LICENSE_REGISTRY.md`, `Documents/TECHNOLOGY_INVENTORY.md`, `Documents/DECISIONS.md`, `Documents/README.md`.
- Planning: `plan/DECISION_LOG.md` (D-030, D-031), `plan/PHASE_BREAKDOWN.md` (Phase 1 status + execution status), `plan/stage2/DATABASE_SCHEMA.md`, `plan/stage2/API_CONTRACTS.md` (status notes pointing to implemented schema/contracts).
- Root/CI: `README.md`, `.github/workflows/ci.yml` (header comment only; jobs unchanged).

No source file under `apps/` was modified.

## 6. Dependencies

New Python packages, audited 2026-12-27 and approved in D-031 (license and exact-version OSV.dev advisory queries returned no advisories for the exact versions):

| Package | Version | License | Kind | Purpose |
|---|---|---|---|---|
| SQLAlchemy | 2.1.10 | MIT | direct | ORM / SQL toolkit for models and sessions |
| Alembic | 1.20.1 | MIT | direct | schema migrations (`0000_base` → `0001_initial`) |
| PyYAML | 6.0.5 | MIT | direct (runtime dependency, used by contract export CLI) | YAML output for `openapi.yaml` |
| Mako | 1.4.3 | MIT | transitive (Alembic) | migration script templating |
| MarkupSafe | 3.0.4 | BSD-3-Clause | transitive (Mako) | templating escape utilities |

- Pinned in `backend/requirements-dev.txt` (direct) and `backend/requirements.lock` (full freeze; only extra entry vs `pip list --format=freeze` is `pip==25.0.1`, excluded from the lock by design).
- Installed only in local Git-ignored `backend/.venv` (Python 3.12.10); no global install and no change to desktop/Android/Rust dependencies.
- Existing Phase 0 packages were not upgraded in Phase 1. No dedicated vulnerability scanner (`pip-audit` etc.) was installed or run; only OSV.dev exact-version queries for the five new packages were performed.
- Lock audit record: `Documents/LICENSE_REGISTRY.md` §2.1; inventory: `Documents/TECHNOLOGY_INVENTORY.md`.

## 7. Technical Decisions

- **D-030:** Phase 1 starts while Stage 1 S1–S6 and `TECHNOLOGY_LOCK_REPORT.md` remain open; no spike waived; Phase 3 entry still requires S1/key.
- **D-031:** SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5 (+ Mako 1.4.3, MarkupSafe 3.0.4) approved after license/OSV audit; installed only in Git-ignored `.venv`.
- **Settings allowlist instead of arbitrary key-value API:** only four non-secret settings are readable/writable by API; unknown keys are rejected without echoing values; writes equal to default remove overrides; the whole patch is atomic and audited only when something changes. Provider keys and future sensitive settings are never writable through this endpoint.
- **Audit taxonomy:** emergency stop → `permission`/`emergency_stop`/`critical`; task cancel → `tool`/`task.cancelled`/`info`; provider PATCH → `provider_config`/`provider.updated`; settings PATCH → `settings`/`settings.updated`; startup migration → `migration`/`schema.migrated`; a failed settings write is audited only if something changed.
- **Middleware ordering:** `CORSMiddleware` is added first and `LocalApiGuardMiddleware` is outermost, so Host/Origin checks happen before CORS handling; token is required for all routes except `GET /api/v1/health`; docs UI disabled; tokens never accepted in URLs.
- **Key source semantics:** `key_source` is `env`, `keychain` or `none`; effective key source is a stored non-`none` value else `env` if the env var is non-empty else `none`; `configured` is `True` only when the env key is non-empty; key values are never returned.
- **Provider configuration:** four rows seeded with deterministic UUIDv5 ids, disabled, `key_source='none'`, `key_ref` = env var name; PATCH accepts only `enabled`, `opencode_mode` (only for `opencode`, `null` clears) and `base_url_override` (HTTPS, HTTP only for loopback, no credentials/query/fragment, ≤2048 chars); `extra="forbid"` rejects unknown fields.
- **Cursor pagination:** keyset cursor is base64url JSON `{created_at, id}`; invalid cursor → 422 with `details.field="cursor"`; implemented for conversations and audit; message pagination uses `after_seq` + `limit`.
- **Conversations/messages:** soft delete for conversations; persona/agent referenced ids validated against DB (422 `unknown_persona`/`unknown_agent`); messages store only user messages in Phase 1 (role forced `user`, status `complete`, 1–32000 chars) and update `last_message_at`/`updated_at` with a `chat.updated` event; no AI call is made.
- **Tasks:** creation is honest CRUD (`queued`, event `task.created`); cancel is allowed until terminal state (terminal → 409); cancel emits `task.status_changed` with `reason: "user_requested"` and audit; `/events` returns 404 for unknown tasks; steps are returned ordered by `step_index`; no worker changes task status beyond create/cancel/emergency stop yet.
- **Event store choice:** the append-only `task_events` table (monotonic `seq`) is the persisted event store and feed source; no separate outbox table was added because Phase 1 commits and publishes in the same request path (`commit_and_publish`).
- **WebSocket protocol:** auth via header or first `auth` frame within 5 s; invalid auth → error frame + close 4401; invalid `after_seq` → 4400; bad Host/Origin → 1008 before accept; subscribe → replay → `ready` → live with duplicate suppression; slow consumer overflow → 1013.
- **Emergency Stop scope:** honest DB-state stop in one transaction (non-terminal tasks stopped, `pending` approvals cancelled, active remote commands cancelled), persisted events + critical audit, committed then published; repeat call is safe (no rows changed, new event emitted); real worker interruption waits for the Phase 4 task runner.
- **Migration safety:** existing DB behind head gets an online SQLite backup + `PRAGMA integrity_check` before upgrade; fresh DB upgrades directly; already-at-head is a no-op; migration audit row records `from_revision`, `to_revision`, `backup_file`; `approvals`/`tool_executions` FK cycle handled in downgrade order.
- **Contracts generated, not hand-edited:** `app/contract_export.py` is the single source; drift test compares regenerated files byte-for-byte; `task.status_changed` wire keys are `from`/`to`; envelope required keys `{seq,id,ts,type}`; health has `security: []` and no 401.
- **Testing approach:** in-process FastAPI `TestClient` with Host `127.0.0.1:8000` and temporary SQLite files per test via fixtures; WebSocket tests use absolute `ws://127.0.0.1:8000/...`; tests assemble fake keys from string fragments so secret scanning stays clean; no live-server smoke or real provider calls.

## 8. Testing Results

Local validation on 2026-12-27 (all commands run from repo root on Windows PowerShell; details and per-test counts in `Documents/TEST_REPORT.md` §8):

| Check | Command / method | Result | Evidence |
|---|---|---|---|
| Backend lint | `powershell -ExecutionPolicy Bypass -File scripts\test-backend.ps1` → `ruff check app tests` | **PASSED** | `All checks passed!` |
| Backend tests | `scripts\test-backend.ps1` → `pytest` | **PASSED** | `81 passed, 1 warning in 28.23s` (`27.72s` in final `validate.ps1` re-run; warning: third-party Starlette deprecation about `httpx` in FastAPI TestClient) |
| Test composition | `pytest --collect-only` | **PASSED (info)** | `test_api_domain.py` 15, `test_audit_append_only.py` 5, `test_auth.py` 18, `test_contracts.py` 5, `test_events.py` 16, `test_migrations.py` 6, `test_phase0.py` 6, `test_schema_constraints.py` 10 = **81** |
| Contracts export | `scripts\export-contracts.ps1` | **PASSED** | exit 0; wrote `shared\contracts\openapi.yaml` and 5 event JSON Schemas; drift test compares byte-for-byte |
| CLI migration (fresh DB) | `scripts\migrate.ps1 --database-url sqlite:///<temp>/cli.db --backup-dir <temp>/backups` | **PASSED** | exit 0; `Migration applied: empty -> 0001_initial` |
| CLI migration (second run) | same command again | **PASSED** | exit 0; `Database already at head: 0001_initial` |
| Full local validation | `powershell -ExecutionPolicy Bypass -File scripts\validate.ps1` (Android not skipped) | **PASSED** | `Validation passed.` Backend `[PASS]` (ruff + 81 passed), desktop typecheck `[PASS]`, desktop lint `[PASS]`, desktop unit tests `[PASS]` (`Tests 11 passed (11)`), desktop frontend build `[PASS]` (`built in 2.03s`), Android debug APK `[PASS]` (`BUILD SUCCESSFUL in 49s`), `.env` not tracked, `new app/`/`old file/` not tracked, assets media not tracked, no build artifacts tracked, secret scan `[PASS]` |
| Planning docs validator | `py -3.12 "%TEMP%\opencode\validate_plan_phase0.py"` from repo root | **PASSED** | 209 candidate files, 76 links, 0 broken, 0 secret findings, 0 odd-char findings, `.env` present 4 keys/0 non-empty; `TOTAL FAILURES: 0` |
| Live server smoke of Phase 1 API | — | **NOT RUN** | endpoints exercised through FastAPI `TestClient` only; desktop still calls only health |
| Dedicated vulnerability scanners | — | **NOT RUN** | only exact-version OSV.dev queries for the 5 new packages |
| Push & GitHub Actions CI | `git push origin main`; `gh run view 52086988843` | **PASSED** | commits `3801246` + `49d318f` pushed (`origin/main` = `49d318f`, 217 files, 0 forbidden); CI run `52086988843` on `49d318f`: **success**, all 4 jobs passed — backend, desktop-frontend, android-debug-apk (artifact `mr-agentic-ai-debug-apk`, 11,243,502 bytes uploaded), rust-tauri-check |

Not run / blocked and unchanged: Stage 1 S1 (real keys missing in local `.env`), S2 (30 Bengali voice samples + D-024 confirmation), S3–S6 (dependency audits/approvals), Redmi 14C APK sideload (owner action, optional, D-028), emulator/Compose instrumentation tests, interactive `tauri dev`.

## 9. Known Issues

- **No AI, tool, task runner, memory, device or pairing functionality** — Phase 1 is a backend/database foundation; feature flags in `/api/v1/boot/status` are all `false`. A created task stays `queued`; Emergency Stop changes DB state only and cannot interrupt a non-existent worker.
- **Desktop and Android are not wired to the Phase 1 authenticated API** — no token distribution/storage yet; desktop still uses only the token-exempt health route. Tauri CSP remains `null` (Phase 2 hardening).
- **No keychain adapter** — provider keys are read only from process environment variables; local `.env` is not loaded automatically by the backend; no endpoint exists to set keys (requests containing `api_key` are rejected).
- **No live-server smoke** of the authenticated API with a real `MR_AGENTIC_API_TOKEN` was run; verification uses in-process TestClient with isolated temp SQLite DBs. FastAPI/Starlette TestClient emits 1 third-party deprecation warning.
- **Dependency scanning is partial** — OSV.dev exact-version queries were done only for the five new Python packages; no `pip-audit`/`npm audit`/`cargo audit`/Gradle scan is integrated in CI.
- **Pre-migration backup** supports file-based SQLite URLs only; non-SQLite URLs are not supported by the backup routine.
- **CI actions are tag-pinned, not SHA-pinned**; debug-signed APK only; Android/Redmi 14C/emulator/interactive desktop checks remain not run as before.
- **Unused future tables** (`memory_*`, `documents*`, `notes`, `workspace_*`, `devices`, `pairing_sessions`, `remote_commands`, `sync_outbox`, `usage_records`, `provider_models`, `personas`, `agents`, `approvals`, `tool_executions`) exist per schema v1 but no product feature populates/uses most of them yet; they are foundation only.
- **Stage 1 remains open/blocked** (keys, voice samples, spike approvals) — Phase 1 did not require them, and Phase 3 entry still requires S1/key.

## 10. Remaining Work

Phase 1 exit gate is met: implementation committed (`3801246`), documentation committed (`49d318f`), pushed to `origin/main`, and GitHub Actions CI run `52086988843` passed all 4 jobs on `49d318f` (2026-12-27). Evidence: `Documents/TEST_REPORT.md` §8.

Not part of Phase 1 (later phases / owner inputs):

- Phase 2 — Auth, Pairing & Security Foundation (awaits owner go-ahead and dependency audits for any new libraries: keychain/DPAPI adapter, PIN hashing, TLS/cert generation, QR/pairing parsing; Tauri CSP hardening; desktop wiring to the authenticated API).
- Stage 1 S1 (real keys in local `.env`), S2 (30 Bengali voice samples + D-024 confirmation), S3–S6 (audit + owner approval before installing spike libraries).
- Phase 3+ — online AI chat/persona, agent core/task runner/tools/permissions/approvals, memory/RAG, Windows device integration, Android LAN companion.
- Optional owner action: sideload the debug APK on Redmi 14C (D-028).
- Later hygiene: live-server smoke script, dedicated dependency vulnerability scanners in CI, SHA-pinning of CI actions, pre-migration backup for non-SQLite URLs if ever supported.

## 11. Security Review

Implemented and verified in Phase 1 (details in `Documents/SECURITY_REPORT.md` §2.1 and §3):

- **Authentication:** bearer token (`MR_AGENTIC_API_TOKEN`, min 32 chars, validated at settings load) required on all routes except `GET /api/v1/health`; constant-time comparison (`hmac.compare_digest`); `WWW-Authenticate: Bearer` on 401; token never accepted in URLs. Tested for every HTTP route in `test_auth.py`.
- **Host/Origin/CORS:** Host allowlist (`127.0.0.1`, `localhost`, `[::1]` only) rejects malformed/userinfo tricks with 400 `invalid_host`; Origin allowlist rejects unapproved origins with 403 `origin_not_allowed`; CORS preflight allowed only from allowlisted Host+Origin; no wildcard CORS. Guard applies to WebSocket upgrade too (close 1008 before accept).
- **Least exposure:** no API key ever returned (only `configured` boolean and env var name); provider PATCH rejects unknown fields including `api_key`; settings allowlist rejects unknown keys without echoing values; validation errors expose only `loc`/`msg`/`type`; generic 500 without traceback/SQL; `audit_log.ip_address` never serialized; running app's OpenAPI/Swagger/ReDoc endpoints disabled.
- **Error handling/tracing:** all errors use the consistent envelope with `X-Request-Id`; request IDs are unique per request and echoed on responses.
- **Logging:** `RedactingFilter` covers message, args, exception text, formatted tracebacks and stack info; idempotent; tested in `test_phase0.py`.
- **Database integrity:** FK enforcement per connection; CHECK/UNIQUE constraints tested; `audit_log` and `task_events` append-only via DB triggers (UPDATE/DELETE aborted, tested); soft-deleted conversations hidden from API queries; migrations take an integrity-checked SQLite online backup of an existing DB before upgrading.
- **Events/WebSocket:** persisted before publish; monotonic sequence; auth via header or first frame within 5 s; bounded subscriber queue overflow closes 1013; replay/live dedupe tested; no token in query string.
- **Emergency Stop:** transaction-scoped DB state change, critical audit row, persisted event before publication, idempotent repeat; no partial stop of terminal/completed work (tested).
- **Dependency audit:** D-031 license + exact-version OSV.dev checks for the five new packages; secret scan of tracked/candidate files passed (0 findings).

Residual risks / gaps accepted for Phase 1 (not hidden): desktop/Android do not use the authenticated API yet; Tauri CSP is still `null`; no OS keychain storage yet; no real worker to interrupt; no live-server/dynamic test or penetration test; no integrated vulnerability scanner; CI actions tag-pinned; debug keystore only; future tables not yet exercised by product features. Security review found no known unmitigated critical issue within the Phase 1 scope.

## 12. Git Status

- Branch: `main`; remote `origin` → `https://github.com/usajib164-cloud/mr-agentic-ai`.
- Base commit before Phase 1: `47ae598eedf7b63af2cdeb29d4adbf260b53b2be` (Phase 0 + D-029).
- Phase 1 commits: `3801246` — `feat(backend): implement Phase 1 database, API, events and contracts` (backend, migrations, tests, scripts, contracts, CI header comment); `49d318f` — `docs(phase1): record Backend & Database implementation, validation and status` (phase record + docs/plans). A follow-up docs-only commit records this push/CI evidence.
- Push: `git push origin main` succeeded — `47ae598..49d318f main -> main`; remote `origin/main` = `49d318f98808aa6c906c6958b7ebedc4a6daaa46`, **217 tracked files**, remote tree checked: 0 forbidden files (`.env`, `new app/`, `old file/`, `.venv`, media, build outputs, APK, DB files).
- GitHub Actions CI: run [`52086988843`](https://github.com/usajib164-cloud/mr-agentic-ai/actions/runs/52086988843) on `49d318f` — **completed / success**, event `push`, all 4 jobs passed: `backend`, `desktop-frontend`, `android-debug-apk` (artifact `mr-agentic-ai-debug-apk`, 11,243,502 bytes uploaded), `rust-tauri-check`. Recorded in `Documents/TEST_REPORT.md` §8.3.
- Pre-push checks: `git status` clean of forbidden files; full `scripts\validate.ps1` passed (`Validation passed.`, exit 0) on the final content; planning docs validator `TOTAL FAILURES: 0` (209 candidate files, 76 links, 0 broken, 0 secret findings); secret scan 0 findings.
- Phase status after this evidence: **COMPLETED** (2026-12-27).

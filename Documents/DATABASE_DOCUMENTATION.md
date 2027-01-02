# MR.Agentic AI — Database Documentation

> **বাংলা সারসংক্ষেপ:** Phase 1-এ প্রকৃত Local Database Layer তৈরি হয়েছে — SQLite (Python 3.12-এর সাথে bundled 3.49.1, FTS5 সহ), SQLAlchemy 2.1.10 ORM এবং Alembic 1.20.1 Migration। প্রথম প্রকৃত Migration `0001_initial` ২৫টি টেবিল, ৩টি FTS5 Search Table ( `messages_fts`, `document_chunks_fts`, `notes_fts` ), FTS Sync Trigger, `audit_log` ও `task_events`-এর জন্য Append-only Trigger এবং ৪টি নিষ্ক্রিয় Provider Row তৈরি করে। `audit_log` ও `task_events` UPDATE/DELETE করলে Database Trigger নিজেই আটকে দেয়; API কখনো API Key সংরক্ষণ বা ফেরত দেয় না। পুরনো Database আপগ্রেডের আগে Integrity-checked Backup তৈরি হয়। সব Migration ও Constraint Test (৬টি Migration Test, ১০টি Schema/Constraint Test, ৫টি Append-only Test) পাস করেছে।

Last updated: 2026-12-27

## 1. Current status

| Field | Value |
|---|---|
| Database engine | SQLite 3.49.1 (bundled with Python 3.12.10), single local file, WAL mode, FTS5 enabled |
| Default file | `%LOCALAPPDATA%\MR.AgenticAI\data\app.db` on Windows (`MR_AGENTIC_DATABASE_URL` overrides; tests use temporary files) |
| ORM / migrations | SQLAlchemy **2.1.10** + Alembic **1.20.1** (MIT, D-031), Python-side models in `backend/app/db/models/` |
| Migrations in repo | `0000_base` (empty baseline) → `0001_initial` (V1 schema: 25 tables + 3 FTS5 tables + triggers + provider seed) |
| Schema version at runtime | reported by `GET /api/v1/health` and `GET /api/v1/boot/status` as `schema_version` (`"0001_initial"` after migration) |
| Automatic migration | On app startup (`create_app` lifespan) `upgrade_database()` runs; the module-level `app = create_app()` does **not** touch the DB at import time |
| Scripts | `scripts\migrate.ps1 [--database-url URL] [--backup-dir DIR]` → `python -m app.db.migrate` (prints `Migration applied: …` or `Database already at head: 0001_initial`) |
| Status | Phase 1 schema v1 implemented and tested; no AI/memory/device feature uses these tables yet |

## 2. Connection settings and PRAGMAs

`backend/app/db/engine.py` applies these PRAGMAs to every SQLite connection (`connect` event):

| PRAGMA | Value | Why |
|---|---|---|
| `foreign_keys` | `ON` | SQLite does not enforce FKs by default; every FK in the schema is real |
| `busy_timeout` | `5000` ms | Wait briefly for a competing writer instead of failing immediately |
| `journal_mode` | `WAL` | Readers do not block the writer; better local concurrency |
| `synchronous` | `NORMAL` | Durable enough in WAL mode with lower fsync cost |

`backend/app/db/session.py` creates short-lived sessions per request (`expire_on_commit=False`); `app.state.session_factory` holds the factory while the app lifespan is active. Every write that produces an event commits **before** the event is published to WebSocket subscribers (`commit_and_publish`).

## 3. Conventions

- **Primary keys:** UUID strings (TEXT) for normal tables; deterministic UUIDv5 for the four seeded providers (`https://mr-agentic.ai/providers/<provider_id>`); integer `seq` autoincrement primary keys for the append-only logs `audit_log` and `task_events` (used as the global monotonic event sequence).
- **Timestamps:** TEXT, UTC ISO-8601 with `Z` and millisecond precision (e.g. `2026-12-27T09:15:03.123Z`). They sort lexicographically, which keyset pagination relies on.
- **Booleans:** INTEGER `0`/`1` with CHECK constraints where the schema declares them.
- **JSON:** stored as TEXT (`*_json` columns) and parsed by repositories before reaching API schemas.
- **Soft delete:** `deleted_at` on `conversations`, `messages`, `tasks`, `personas`, `agents`, `memory_items`, `documents`, `notes`, `workspace_projects` (and `revoked_at` on devices). Queries filter soft-deleted rows out; the API never returns them.
- **Append-only:** `audit_log` and `task_events` have `BEFORE UPDATE` and `BEFORE DELETE` triggers that call `RAISE(ABORT, …)`; `task_events` has no UPDATE/DELETE code path at all. `conversations`/`messages` are soft-deleted instead of hard-deleted.
- **No secrets in the DB:** no column stores an API key. `providers.key_ref` stores only the environment variable **name**; `devices.token_hash` / `pairing_sessions.pairing_code_hash` are hash columns for future pairing flows (unused in Phase 1); `audit_log.ip_address` exists in the table but is never returned by the API.

## 4. Schema dictionary — `0001_initial` (25 tables)

Table list and columns (source of truth: `backend/alembic/versions/0001_initial.py` and `backend/app/db/models/*.py`):

### 4.1 Identity, settings & providers

| Table | Columns | Notes |
|---|---|---|
| `providers` | `id` PK, `provider_id` UNIQUE, `display_name`, `enabled`, `key_source`, `key_ref`, `base_url_override`, `opencode_mode`, `extra_json`, `last_connection_status`, `last_connection_at`, `created_at`, `updated_at` | CHECK `provider_id IN ('gemini','openrouter','opencode','kilocode')`, `enabled IN (0,1)`, `key_source IN ('env','keychain','none')`, `opencode_mode IS NULL OR IN ('models','go')`. Seeded rows: 4 providers disabled (`enabled=0`, `key_source='none'`, `key_ref` = `GEMINI_API_KEY`, `OPENROUTER_API_KEY`, `OPENCODE_API_KEY`, `KILO_API_KEY`). `key_source='keychain'` is allowed by the schema but no keychain code exists yet. |
| `provider_models` | `id` PK, `provider_id` FK→`providers.id` CASCADE, `model_id`, `display_name`, `context_length`, `capabilities_json`, `pricing_json`, `metadata_json`, `fetched_at` | UNIQUE `(provider_id, model_id)`. Cached model catalogue (unused in Phase 1; Phase 3). |
| `settings` | `id` PK, `key` UNIQUE, `value_json`, `updated_at` | Non-secret app preferences. API allowlist (Phase 1): `profile.display_name`, `chat.default_provider_id`, `chat.default_model_id`, `ui.reduce_motion`; values equal to the default are not stored (row deleted). |
| `personas` | `id` PK, `name`, `description`, `system_prompt`, `language_style`, `voice_profile_json`, `appearance_json`, `is_default`, `is_companion_template`, `deleted_at`, `created_at`, `updated_at` | CHECK flags in `(0,1)`. Optional companion personas (Phase 4+); Phase 1 only validates references. |
| `agents` | `id` PK, `name`, `description`, `role`, `instructions`, `personality`, `goal`, `provider_id` FK→`providers.id` SET NULL, `model_id`, `tool_permissions_json`, `memory_settings_json`, `is_enabled`, `is_builtin`, `version`, `deleted_at`, `created_at`, `updated_at` | CHECK flags in `(0,1)`. Agent profile definitions (Phase 4+); Phase 1 only validates references. |

### 4.2 Conversations & messages

| Table | Columns | Notes |
|---|---|---|
| `conversations` | `id` PK, `title`, `persona_id` FK→`personas.id` SET NULL, `agent_id` FK→`agents.id` SET NULL, `provider_id`, `model_id`, `pinned`, `archived_at`, `deleted_at`, `created_at`, `updated_at`, `last_message_at` | CHECK `provider_id IS NULL OR IN (4 providers)`, `pinned IN (0,1)`. Indexes on `created_at` and `deleted_at` (keyset listing orders by `(created_at, id)`); `deleted_at` soft delete. |
| `messages` | `id` PK, `conversation_id` FK→`conversations.id` CASCADE, `seq`, `role`, `content_text`, `content_json`, `provider_id`, `model_id`, `task_id` FK→`tasks.id` SET NULL, `status`, `token_usage_json`, `error_code`, `reply_to_message_id`, `created_at`, `updated_at`, `deleted_at` | UNIQUE `(conversation_id, seq)`; CHECK `role IN ('system','user','assistant','tool')`, `status IN ('streaming','complete','incomplete','failed','cancelled')`, provider CHECK. Inserts/updates fire `messages_fts` sync triggers. Phase 1 API only inserts `role='user'`, `status='complete'`. |

### 4.3 Tasks, approvals, tools & audit

| Table | Columns | Notes |
|---|---|---|
| `tasks` | `id` PK, `title`, `description`, `priority`, `status`, `progress_mode`, `progress_value`, `progress_label`, `conversation_id` FK→`conversations.id` SET NULL, `agent_id` FK→`agents.id` SET NULL, `provider_id`, `model_id`, `parent_task_id` FK→`tasks.id` SET NULL, `result_json`, `error_json`, `requires_approval`, `due_at`, `started_at`, `completed_at`, `deleted_at`, `created_at`, `updated_at` | CHECK `priority IN ('low','normal','high','urgent')`, `status IN ('queued','running','waiting_approval','paused','completed','failed','cancelled')`, `progress_mode IN ('none','steps','percent')`, provider CHECK. Indexes on `status`, `created_at`, `conversation_id`, `deleted_at` (keyset listing orders by `(created_at, id)`). |
| `task_steps` | `id` PK, `task_id` FK→`tasks.id` CASCADE, `step_index`, `title`, `description`, `status`, `tool_name`, `started_at`, `completed_at`, `result_json`, `error_text` | UNIQUE `(task_id, step_index)`. Created by the future task runner (Phase 4); Phase 1 returns them read-only in task detail. |
| `task_events` | `seq` INTEGER PK AUTOINCREMENT, `id` UNIQUE, `task_id` FK→`tasks.id` CASCADE, `conversation_id`, `device_id`, `type`, `payload_json`, `actor`, `created_at` | **Global monotonic event log** used by `/events/history` and the WebSocket feed. Append-only triggers (`task_events_no_update`, `task_events_no_delete`). Event types emitted in Phase 1: `task.created`, `task.status_changed`, `chat.updated`, `emergency_stop`; payload validated by Pydantic before insert. |
| `approvals` | `id` PK, `task_id` FK→`tasks.id` SET NULL, `tool_execution_id` FK→`tool_executions.id` SET NULL, `kind`, `risk_tier`, `title`, `preview_text`, `details_json`, `status`, `requested_by`, `decided_by`, `decision_note`, `expires_at`, `decided_at`, `created_at` | CHECK `risk_tier IN ('R0','R1','R2','R3')`, `status IN ('pending','approved','denied','expired','cancelled')`. Emergency Stop cancels `pending` rows. |
| `tool_executions` | `id` PK, `task_id` FK→`tasks.id` SET NULL, `step_id` FK→`task_steps.id` SET NULL, `conversation_id`, `tool_name`, `risk_tier`, `arguments_json`, `status`, `result_summary`, `result_json`, `error_text`, `approval_id` FK→`approvals.id` SET NULL, `started_at`, `finished_at`, `created_at` | CHECK risk tier and status. Empty in Phase 1 (no tool execution). Note: `approvals` ↔ `tool_executions` reference each other; migration `downgrade()` handles the cycle in the right order. |
| `audit_log` | `seq` INTEGER PK AUTOINCREMENT, `id` UNIQUE, `category`, `action`, `severity`, `actor_type`, `actor_id`, `target_type`, `target_id`, `risk_tier`, `summary`, `metadata_json`, `task_id`, `device_id`, `ip_address`, `created_at` | CHECK `category IN ('tool','approval','permission','provider_config','device','pairing','remote_command','settings','auth','migration')`, `severity IN ('info','warning','critical')`, `actor_type IN ('user','agent','system','device')`. Append-only triggers (`audit_log_no_update`, `audit_log_no_delete`). Rows written in Phase 1: `schema.migrated` (migration), `provider.updated`, `settings.updated`, `task.cancelled`, `emergency_stop`. API never returns `ip_address`. |

### 4.4 Devices, sync & usage (tables exist; features arrive in later phases)

| Table | Columns | Notes |
|---|---|---|
| `devices` | `id` PK, `device_type`, `name`, `platform`, `app_version`, `public_key_fingerprint`, `token_hash`, `permissions_json`, `status`, `last_seen_at`, `paired_at`, `revoked_at`, `created_at`, `updated_at` | Paired Android/companion devices (Phase 2/7). Only `token_hash` stored, never a raw token. |
| `pairing_sessions` | `id` PK, `pairing_code_hash`, `host`, `port`, `tls_fingerprint`, `status`, `expires_at`, `claimed_at`, `completed_at`, `device_id` FK→`devices.id` SET NULL, `created_at` | Phase 2/7 LAN pairing. |
| `remote_commands` | `id` PK, `device_id` FK→`devices.id` CASCADE, `direction`, `command_type`, `payload_json`, `risk_tier`, `status`, `result_json`, `error_text`, `created_at`, `updated_at`, `completed_at` | CHECK direction/status/risk tier. Emergency Stop cancels `received`/`queued`/`sent` rows (`error_text = "Cancelled by Emergency Stop."`). |
| `sync_outbox` | `id` PK, `device_id` FK→`devices.id` CASCADE, `event_type`, `payload_json`, `created_at`, `delivered_at`, `attempts`, `expires_at` | Future device sync. |
| `usage_records` | `id` PK, `provider_id`, `model_id`, `conversation_id`, `task_id`, `prompt_tokens`, `completion_tokens`, `total_tokens`, `reported_by`, `request_id`, `metadata_json`, `created_at` | CHECK provider and `reported_by IN ('provider','unknown')`; index `(provider_id, model_id)`. Token usage reported by providers in Phase 3+. |

### 4.5 Knowledge, memory & workspace (tables exist; Phase 4/5 features)

| Table | Columns | Notes |
|---|---|---|
| `memory_items` | `id` PK, `scope`, `scope_ref_id`, `kind`, `content`, `source_type`, `source_ref_id`, `importance`, `sensitivity`, `pinned`, `last_used_at`, `use_count`, `created_at`, `updated_at`, `deleted_at` | Long-term memory store. |
| `memory_embeddings` | `id` PK, `owner_type`, `owner_id`, `provider_id`, `model_id`, `dim`, `vector`, `norm`, `created_at` | Embedding vectors for memory items (Phase 5). |
| `documents` | `id` PK, `title`, `source_type`, `source_path`, `mime_type`, `size_bytes`, `sha256`, `status`, `error_text`, `metadata_json`, `created_at`, `updated_at`, `deleted_at` | RAG documents (Phase 5). |
| `document_chunks` | `id` PK, `document_id` FK→`documents.id` CASCADE, `chunk_index`, `heading`, `content`, `char_start`, `char_end`, `token_count`, `page_number`, `created_at` | Chunks; inserts/updates fire `document_chunks_fts` sync triggers. |
| `notes` | `id` PK, `title`, `content_markdown`, `content_text`, `category`, `tags_json`, `pinned`, `favorite`, `source`, `created_by_agent_id`, `deleted_at`, `created_at`, `updated_at` | Notes; inserts/updates fire `notes_fts` sync triggers. |
| `workspace_projects` | `id` PK, `name`, `root_path`, `allowed_operations_json`, `is_active`, `created_at`, `updated_at`, `deleted_at` | Workspace folders the agent may access (Phase 4/6). |
| `workspace_files` | `id` PK, `project_id` FK→`workspace_projects.id` CASCADE, `relative_path`, `kind`, `size_bytes`, `mtime`, `sha256`, `last_indexed_at` | Indexed workspace files. |

## 5. FTS5 search tables and triggers

| FTS5 table | Content table | Tokenizer | Kept in sync by |
|---|---|---|---|
| `messages_fts` | `messages` (`content_text`) | `unicode61 remove_diacritics 2` | `messages_fts_ai` (AFTER INSERT), `messages_fts_ad` (AFTER DELETE), `messages_fts_au` (AFTER UPDATE) |
| `document_chunks_fts` | `document_chunks` (`content`) | same | `document_chunks_fts_ai/ad/au` |
| `notes_fts` | `notes` (`title`, `content_text`) | same | `notes_fts_ai/ad/au` |

External-content FTS5 (`content='<table>'`, `content_rowid='rowid'`) keeps the index in sync through the triggers above; the schema test inserts Bengali and English text and verifies `MATCH` finds both. Phase 1 has no search API — the index exists so Phase 5 memory/RAG does not need a schema change.

## 6. Migrations

| Revision | Down | What it does |
|---|---|---|
| `0000_base` | (root) | Empty baseline; no tables. Used to test upgrading an existing baseline database. |
| `0001_initial` | `0000_base` | Creates 25 tables, indexes, FTS5 tables, triggers; seeds four disabled providers. `downgrade()` drops triggers, FTS tables and tables in dependency order (including `approvals` after `tool_executions`) and empties the data. |

**Backup-before-migrate** (`backend/app/db/migrate.py`):

1. Fresh database (file missing or empty) → upgrade to head, no backup.
2. Database already at head → no-op (`Database already at head: 0001_initial`).
3. Existing non-empty database behind head → SQLite online backup API copies it to `<backup_dir>/app-<UTC timestamp>.db` (default `backups/` next to the DB file; `--backup-dir` overrides), the copy is verified with `PRAGMA integrity_check` and removed again on failure, then Alembic upgrades to head. A successful migration appends an `audit_log` row (`category='migration'`, `action='schema.migrated'`, `metadata={from_revision, to_revision, backup_file}`).

**Restore:** stop the backend, replace `app.db` (and remove stale `app.db-wal`/`app.db-shm` files if present) with the chosen backup file from the backup folder, then start the backend again and check `schema_version` through `/api/v1/health`.

**How to run:**

```powershell
# Apply migrations to the configured database (MR_AGENTIC_DATABASE_URL or the default app data path)
powershell -ExecutionPolicy Bypass -File scripts\migrate.ps1
# Explicit database and backup folder (used for testing)
powershell -ExecutionPolicy Bypass -File scripts\migrate.ps1 --database-url "sqlite:///C:/temp/app.db" --backup-dir "C:/temp/backups"
```

The backend also calls `upgrade_database()` automatically in its startup lifespan, so a normal `scripts\dev-backend.ps1` start migrates the configured DB before serving requests.

## 7. Tests and verification (real runs, 2026-12-27)

| Test file | Tests | What it proves |
|---|---|---|
| `backend/tests/test_migrations.py` | 6 | fresh upgrade; idempotent second run; backup-before-migrate from `0000_base`; full downgrade with seeded rows (incl. `approvals` ↔ `tool_executions` FK cycle) and re-upgrade; PRAGMAs applied; CLI `main()` output/exit code |
| `backend/tests/test_schema_constraints.py` | 10 | CHECK/UNIQUE/FK constraints, cascade/restrict behaviour, FTS5 Bengali+English sync, append-only triggers on `audit_log`/`task_events`, soft-delete filters, ORM metadata matches the migrated tables |
| `backend/tests/test_audit_append_only.py` | 5 | Repository-level append-only guarantees (no update/delete paths, `seq` monotonicity) |

Repositories under `backend/app/db/repositories/`: `audit`, `settings`, `providers`, `conversations`, `messages`, `tasks`, `events`, `approvals`, `remote_commands`. Full test totals are in `Documents/TEST_REPORT.md` §8.

## 8. Not implemented yet

- No memory, document ingestion, notes API or search endpoint (Phase 4–5) — tables and FTS index exist but stay empty.
- No tool execution, task runner, approvals decision API, device pairing or remote-command API (Phase 4–7) — tables exist and Emergency Stop already updates approval/remote-command rows.
- No encryption-at-rest for the SQLite file yet (decision pending; local OS file permissions apply).
- Server Mode (PostgreSQL + pgvector, Phase 11) is out of scope for V1.

## 9. Rules for future schema work

- Every schema change needs a new Alembic migration (`0002_…`), a migration test (upgrade, downgrade, data preservation) and an update to this document.
- Never edit an already-applied migration; add a new revision instead.
- Never store API keys or raw pairing tokens in plain database columns; use env/keychain for keys and hashes for tokens.
- New tables that hold user data must support real deletion (soft delete + verified hard-delete path) and be reflected in `plan/stage2/DATABASE_SCHEMA.md`.
- After changing a model or migration, run `scripts\test-backend.ps1` and confirm `test_schema_constraints.py` still compares ORM metadata with the migrated schema.

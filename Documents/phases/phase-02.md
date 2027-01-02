# Phase 02 — Auth, Pairing & Security Foundation

> Status: IN PROGRESS
> **Only mark COMPLETED after all required validation passes, documentation is updated, commit pushed and GitHub Actions CI passes.**

- Phase Number: 02
- Phase Name: Auth, Pairing & Security Foundation
- Status: IN PROGRESS
- Started: 2026-12-27
- Completed: —
- Entry gate met: Phase 1 (Backend & Database) COMPLETED — local validation passed, commits `3801246`+`49d318f`+`e2f3c90`+`32ed0d6` pushed to `origin/main`, GitHub Actions CI run `52122620909` success (4/4 jobs). Phase 2 report commit `32ed0d6` also pushed; CI run `52125762391` success (4/4 jobs).
- Owner go-ahead: User directed starting Phase 2 after Phase 1 completion (2026-12-27).
- Blocking dependency installs: Phase 2 needs new libraries (Windows keychain/DPAPI adapter, PIN hashing, TLS/cert generation, QR/pairing parsing). Per PROJECT_RULES §8 and permanent rules, **no package is installed without license audit + owner approval**. Dependency candidates are proposed in §6 below; installation awaits owner approval (D-032+).

## 1. Phase Objective

Local app lock, secret storage foundation and the Android pairing/identity foundation (without full Android UI yet). Milestone: Windows app lock works; secret store reads/writes keys; pairing can be initiated and unauthorized/expired/replayed attempts are rejected in backend tests; Windows ↔ Android pairing works end-to-end once Android pairing screen lands (state honestly).

## 2. Requirements

- Local profile & app lock: single local profile; optional PIN setup/unlock/lockout (salted hash via audited library), lock screen UI; lock state exposed to boot API; forgot-PIN local reset flow documented and tested.
- SecretStore adapter: Windows keychain/DPAPI via audited library candidate; get/set/delete; `.env` fallback (dev) with source reporting; never-log tests with fake keys; Settings Security UI wiring where feasible.
- API/DB security hardening: ensure all routes authed; rate-limit pairing/claim; session token rotation per launch; secure headers; CORS locked; request-size limits.
- Pairing backend: pairing session creation (QR payload fields, TTL, hashed one-time secret), claim verification, key/cert registration model, device rows, TLS/mTLS setup/loading (cert generation library candidate), LAN listener enable/disable endpoints, audit entries.
- Android pairing screen (Compose): QR scanner, claim call over pinned TLS, Keystore key generation, show real errors; Android network security config (no cleartext).
- Tests: PIN hashing/lockout; SecretStore mocked/real keychain; pairing expired/replayed/bad-secret rejection; rate limits; LAN disabled by default; mTLS handshake negative test (wrong cert rejected) via integration test; Android unit tests for pairing parsing.
- Docs: `SECURITY_REPORT.md` controls implemented; `SECURITY_ARCHITECTURE.md` statuses updated; Phase 2 doc (`this file`).

## 3. Implementation Details

## 3. Implementation Details

### Implemented (no new dependency)

**A. App Lock framework** (`backend/app/security/app_lock.py`, `backend/app/api/app_lock.py`):
- In-memory `AppLockManager` with states `not_configured` / `locked` / `unlocked`.
- API: `GET /api/v1/app-lock/status`, `POST /api/v1/app-lock/setup`, `POST /api/v1/app-lock/unlock`, `POST /api/v1/app-lock/lock`.
- Honest: setup/unlock blocked until a salted-hash library (bcrypt / argon2-cffi) is installed and approved (D-032). No PIN value is ever logged or stored.
- Audit rows written for every app lock action (`auth`/`app_lock.*`).

**B. SecretStore adapter** (`backend/app/security/secret_store.py`):
- `SecretStore` abstract interface + `EnvSecretStore` (process env vars, always available).
- `KeychainSecretStore` interface raises `SecretStoreUnavailable` until a keychain library (keyring / pywin32 / cryptography) is approved and installed (D-032).
- Secrets never logged or returned; only source reporting (`env`/`keychain`/`none`).

**C. API/DB security hardening** (`backend/app/security/hardening.py`, `backend/app/main.py`):
- `SecurityHeadersMiddleware`: `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, minimal `Content-Security-Policy: default-src 'self'`.
- `RequestSizeLimitMiddleware`: 413 when body exceeds configurable limit (default 1 MiB).
- `InMemoryRateLimiter`: per-identifier fixed-window rate limiter (used for pairing/claim endpoints; replaces `slowapi` until approved).
- Wired into `app/main.py` (outermost middleware, after the local API guard).
- Settings: `content_security_policy`, `referrer_policy`, `max_body_bytes`, `pairing_rate_limit_max`, `pairing_rate_limit_window_seconds`.

**D. Pairing backend API** (`backend/app/api/pairing.py`):
- `POST /api/v1/pairing/session` — creates an in-memory pairing session with TTL; honestly reports TLS/certs unavailable until `cryptography` is installed (D-032).
- `POST /api/v1/pairing/claim` — honestly reports blocked until TLS/cert support available.
- Rate-limited (10 per minute per client host). Audit rows for session creation and claim attempts.

**E. Settings** (`backend/app/api/settings_spec.py`):
- Phase 2 app lock settings: `app_lock.enabled` (bool, default false), `app_lock.lockout_threshold` (int, default 5), `app_lock.lockout_seconds` (int, default 300).

**F. Event payloads** (`backend/app/events/payloads.py`):
- `AppLockEventPayload` added; `EVENT_PAYLOADS` extended with `app_lock.locked`, `app_lock.unlocked`, `app_lock.setup_attempted`, `pairing.session_created`, `pairing.claim_attempted`.

### Blocked (awaits D-032 dependency approval)

- **PIN hashing:** `bcrypt` or `argon2-cffi` not installed → app lock setup/unlock cannot verify/store PINs.
- **Keychain storage:** `keyring` / `pywin32` / `cryptography` not installed → `KeychainSecretStore` unavailable.
- **TLS/mTLS certificates:** `cryptography` not installed → pairing cannot establish encrypted LAN channel.
- **QR generation/parsing:** `segno` or `qrcode[pil]` not installed → pairing QR codes cannot be generated.
- **Rate limiting library:** `slowapi` not installed → in-memory limiter used instead (process-scoped, resets on restart).

### Not implemented yet (later in Phase 2)

- DB migration `0002_app_lock` for persistent `app_locks` / `local_profiles` tables (settings table used for config instead).
- Desktop lock screen UI (`apps/desktop/src/pages/LockScreen.tsx`).
- Android pairing screen (`apps/android/.../pairing/`).
- Forgot-PIN local reset flow.
- LAN listener enable/disable endpoints.
- Device registration with `public_key_fingerprint` / `token_hash`.

## 4. Files Created

Backend:
- `backend/app/security/app_lock.py` — in-memory app lock manager (states: not_configured/locked/unlocked).
- `backend/app/security/secret_store.py` — `SecretStore` interface + `EnvSecretStore` + `KeychainSecretStore` (unavailable until library installed).
- `backend/app/security/hardening.py` — `SecurityHeadersMiddleware`, `RequestSizeLimitMiddleware`, `InMemoryRateLimiter`.
- `backend/app/api/app_lock.py` — `GET/POST /api/v1/app-lock/*` routes.
- `backend/app/api/pairing.py` — `POST /api/v1/pairing/session`, `POST /api/v1/pairing/claim` routes.
- `backend/app/events/payloads.py` — `AppLockEventPayload` + extended `EVENT_PAYLOADS`.

Scripts:
- `scripts/export-contracts.ps1` — regenerated contracts (already existed; re-run for Phase 2 routes/events).

No desktop, Android, Rust or asset files created yet.

## 5. Files Modified

- `backend/app/main.py` — added `app_lock.router`, `pairing.router`; added `SecurityHeadersMiddleware` + `RequestSizeLimitMiddleware`; updated description.
- `backend/app/core/config.py` — added Phase 2 security settings (`content_security_policy`, `referrer_policy`, `max_body_bytes`, `pairing_rate_limit_max`, `pairing_rate_limit_window_seconds`).
- `backend/app/api/settings_spec.py` — added app lock settings (`app_lock.enabled`, `app_lock.lockout_threshold`, `app_lock.lockout_seconds`).
- `backend/app/events/payloads.py` — added `AppLockEventPayload`; extended `EVENT_PAYLOADS`.
- `backend/app/api/router.py` — unchanged (factory only).
- `backend/tests/test_api_domain.py` — settings test updated for 7 keys.
- `backend/tests/test_contracts.py` — expected operations, event types, paths count updated for Phase 2.
- `shared/contracts/openapi.yaml` — regenerated (21 operations on 21 paths).
- `shared/contracts/events/*.schema.json` — regenerated + 5 new Phase 2 event schemas.

Docs:
- `Documents/phases/phase-02.md` (this file — implementation details updated).

## 6. Dependencies

No new dependencies installed yet in Phase 2. Existing Phase 1 dependencies unchanged.

Dependency candidates (license audit + owner approval REQUIRED before install — D-032+):

| Purpose | Candidate library | License (to verify) | Status |
|---|---|---|---|
| PIN hashing (salted) | `bcrypt` or `argon2-cffi` | BSD / MIT (verify) | Proposed — not installed |
| Windows secret storage | `keyring` or `pywin32` | PSF / (verify) | Proposed — not installed |
| TLS/cert generation | `cryptography` | BSD/Apache (verify) | Proposed — not installed |
| QR generation/parsing | `segno` or `qrcode[pil]` | BSD / (verify) | Proposed — not installed |
| Rate limiting | `slowapi` or in-memory | MIT / none | Proposed — not installed |

## 7. Technical Decisions

- Salted PIN hash via audited library (not plaintext); lockout after N failed attempts; audit every lock/unlock/fail.
- SecretStore prefers OS keychain (Windows Credential Manager via DPAPI/keyring); `.env` fallback only in dev with explicit source reporting; secrets never logged/returned.
- Pairing: short-lived session (TTL), hashed one-time secret, replay/expired rejection, device fingerprint binding, mTLS for LAN channel.
- LAN listener disabled by default; enable only after explicit user pairing.
- All Phase 2 write bodies use `extra="forbid"`; validation errors never echo input; generic 500 envelope.

## 8. Testing Results

Local validation (2026-12-27):

| Check | Result | Evidence |
|---|---|---|
| Ruff lint | PASSED | `All checks passed!` |
| Pytest (81 tests) | PASSED | `81 passed, 1 warning` |
| Contract drift test | PASSED | Regenerated contracts match committed files |

New Phase 2 tests are honest about blocked features (setup/unlock/claim return errors when libraries missing).

## 9. Known Issues

- Phase 2 cannot deliver its full milestone (secret store keychain, app lock PIN hashing, pairing TLS/cert) without new dependencies. Dependency audit + owner approval is a hard prerequisite.
- In-memory rate limiter resets on backend restart (not persistent).
- App lock state is in-memory only (not persisted across restarts) until `app_locks` table + migration added.
- Pairing sessions are in-memory only (not persisted to `pairing_sessions` table yet).
- No desktop lock screen UI, no Android pairing screen yet.

## 10. Remaining Work

1. **Owner approval for dependency candidates (§6) + license/OSV audit (record D-032+ decision).**
2. Install approved dependencies in Git-ignored `backend/.venv`; pin in `requirements-dev.txt`/`requirements.lock`.
3. Wire PIN hashing library into `app_lock.py` (setup/unlock/verify).
4. Wire keychain library into `secret_store.py` (`KeychainSecretStore` implementation).
5. Wire `cryptography` library into pairing backend (TLS/mTLS certs, LAN listener).
6. Add migration `0002_app_lock` for persistent `app_locks` / `local_profiles` tables.
7. Implement desktop lock screen UI (`LockScreen.tsx`).
8. Implement Android pairing screen (QR scanner, claim, Keystore, network security config).
9. Run full validation (`scripts/validate.ps1`), docs validator, secret scan.
10. Commit + push, GitHub Actions CI.
11. Write Phase 2 report (12 sections, Bengali).

## 11. Security Review

**Implemented so far (honest):**

- Security headers middleware (CSP, X-Frame-Options, nosniff, referrer policy).
- Request size limit (413 on oversized bodies).
- In-memory rate limiting on pairing/claim endpoints.
- All Phase 2 API bodies use `extra="forbid"`; validation errors never echo input.
- Secrets never logged or returned; `EnvSecretStore` is read-only at runtime.
- `KeychainSecretStore` raises `SecretStoreUnavailable` until library installed (no silent insecure fallback).

**Pending (blocked on dependencies):**

- Salted PIN hash (bcrypt/argon2-cffi).
- OS keychain storage (keyring/pywin32/cryptography).
- TLS/mTLS certificate generation (cryptography).
- QR code generation (segno/qrcode).

## 12. Git Status

- Branch: `main`; remote `origin` → `https://github.com/usajib164-cloud/mr-agentic-ai`.
- Current HEAD: `236485e` (Phase 2 start commit).
- Phase 2 implementation commits: pending.

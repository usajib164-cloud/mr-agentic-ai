# Step 03 — MVP Behavior ও Companion Boundaries

**Status:** COMPLETED — report: `Documents/report/step-03-report.md`
**উদ্দেশ্য:** MVP user journeys, companion persona boundaries, screen states, data ownership matrix এবং non-goals স্পষ্টভাবে নথিভুক্ত করা। `new app/stitch_mr.agentic_ai_workspace/` এর ডিজাইন সিস্টেম অনুযায়ী implementation scope স্থির করা।

---

## ১. MVP User Journeys (Owner-Readable)

| Journey ID | Journey | Entry Point | Key Screens | Success Criteria |
|---|---|---|---|---|
| **J-01** | **First Launch & Local Profile** | App cold start | Welcome → Language select → Local profile (name, avatar optional) → Workspace Home | Profile saved locally; no network call; workspace loads <3s |
| **J-02** | **Chat Setup & Provider Config** | Settings → AI & Intelligence → Model Providers | Provider list (Gemini, OpenRouter, OpenCode, Kilo) → API key entry (OS secure storage) → Connection test → Active badge | Key never in UI/logs; test shows latency; provider switch requires user action |
| **J-03** | **Bilingual Conversation** | Workspace Home → Chat panel (or Android Chat tab) | Composer → Send (Bengali/English) → Streaming response → History persist → Pull-to-refresh | Local DB append; offline queue if no net; no silent fallback |
| **J-04** | **Tool Approval Flow** | Agent proposes tool (file read, shell, web) | Approval toast/modal → Allow / Deny / Always allow for this session → Audit log entry | No auto-execute; user sees tool, args, risk; deny = no side effect |
| **J-05** | **Offline / Error / Empty States** | No network / API error / No history | Chat shows "Offline — queued locally" banner; Empty state illustration; Retry button | Queue persisted; retry exponential backoff; no data loss |
| **J-06** | **Settings & Data Control** | Gear icon → Settings (11 categories) | Search → Category → Sub-page → Toggle/Save → Autosave toast → Back | All changes local-first; export JSON; delete account wipes local + revokes keys |
| **J-07** | **Data Export / Delete** | Settings → Security & Privacy → Data Controls | Export (encrypted zip) → Confirm delete → Type "DELETE" → Wipe local DB, keys, cache | Irreversible; shows what remains on provider side (if any) |

---

## ২. Bengali/English Text Conversation Default

| Aspect | Decision |
|---|---|
| **Default UI Language** | English (structural: nav, buttons, labels) |
| **Conversation Language** | User chooses per chat; default Bengali for Bengali locale |
| **Localization** | Resource files (`.resx` WPF / `strings.xml` Android); no hardcoded strings |
| **Font** | Noto Sans Bengali (headlines/body) + Inter (UI labels) + JetBrains Mono (code) |
| **Text Expansion** | 30% buffer for Bengali; RTL-ready layout (future) |
| **Date/Time/Locale** | `CultureInfo.CurrentCulture` (WPF) / `Locale.getDefault()` (Android) |

> **Note:** Localization implementation detailed in Step 16; MVP ships with English UI + Bengali conversation support.

---

## ৩. Virtual Companion Persona — Fictional, User-Controlled

| Attribute | Rule |
|---|---|
| **Identity** | Clearly labeled "AI Companion" / "Virtual Assistant" — never "human", "girlfriend", "partner" |
| **Tone** | Professional, helpful, concise; configurable: `Professional` / `Friendly` / `Minimal` |
| **Memory** | User-controlled: ON/OFF per chat; retention slider (1 day – 1 year – ∞); export/delete anytime |
| **Boundaries** | No emotional coercion, no dependency encouragement, no consent-less data collection |
| **Disable Controls** | Global: `Settings → AI & Intelligence → Companion Behavior → Disable Companion`; Per-chat: "Pause persona" |
| **Avatar** | 2D/3D optional (Phase 9+); MVP shows placeholder with "Planned" badge |
| **Voice** | Opt-in only; mic indicator visible; recording default OFF; wake-word separate consent (Phase 8+) |

---

## ৪. Explicit Non-Goals (MVP Scope Boundary)

| Category | Out of MVP | Phase |
|---|---|---|
| **Autonomous Execution** | Silent shell commands, background file access, cron jobs | 4+ |
| **Always-On Sensors** | Hotword/wake-word, background mic, continuous location | 8+ |
| **Mandatory Cloud** | Hosted AI required, forced sync, account lock-in | — |
| **Unverified 3D** | Godot/3D avatar, physics, spatial audio | 9+ |
| **Team/Multi-user** | Shared workspaces, org billing, RBAC | 11+ |
| **Plugin Marketplace** | Third-party plugin install, sandbox runtime | 15+ |
| **Advanced RAG** | Vector DB, document ingestion, semantic search | 5+ |
| **Windows Device Control** | PowerShell/WMI automation, driver install | 6+ |
| **Android Pairing/LAN** | QR pairing, LAN command relay, device mirroring | 7+ |

---

## ৫. Screen State Matrix (Per Journey)

| Screen / Component | Loading | Empty | Error | Disabled / Planned | Ready |
|---|---|---|---|---|---|
| **Workspace Home** | Skeleton cards | "Your AI companion here" illustration + Bengali text | Toast "Failed to load workspace" | N/A | Live status, quick actions |
| **Chat Panel** | Streaming dots | "No messages — start a conversation" | "Send failed — retry / queue offline" | "AI Chat · Planned" badge | Streaming bubbles, copy, regenerate |
| **Settings (11 cat)** | Spinner per section | "No settings in this category" | Inline error + retry | Items marked `PLANNED`/`NOT CONNECTED` | Autosave pill "Saved" |
| **Provider Config** | Keyring read spinner | "No providers configured" | "Invalid key / network error" | Provider row `PLANNED` if not implemented | Green dot "Connected" |
| **Tool Approval** | N/A | N/A | "Approval timeout — action cancelled" | N/A | Modal with tool, args, risk, Allow/Deny |
| **Offline Banner** | N/A | N/A | Persistent banner "Offline — queued" | N/A | Auto-hide on reconnect |
| **Data Export** | Progress bar + % | N/A | "Export failed — check storage" | N/A | Share sheet / save location |
| **Delete Account** | N/A | N/A | "Delete failed — try again" | N/A | Type "DELETE" confirm → progress → done |

---

## ৬. Data Collection, Permissions & Ownership Matrix

| Data Type | Collected? | Where Stored | User Consent | Retention | Export | Delete |
|---|---|---|---|---|---|---|
| **Local Profile (name, avatar)** | Yes (opt-in) | Local SQLite | Explicit at first launch | Until delete | Yes (JSON) | Yes (wipe) |
| **Conversation History** | Yes | Local SQLite (FTS5) | Implicit by chatting | User slider (1d–∞) | Yes (JSON/MD) | Yes (per chat / all) |
| **API Keys** | Yes (user entered) | OS Secure Storage (Keychain/Keystore/DPAPI) | Explicit per provider | Until revoked | No (secret) | Yes (revoke) |
| **Tool Approvals** | Yes (audit) | Local SQLite (append-only) | Implicit by approval | 1 year (audit) | Yes (audit log) | No (audit integrity) |
| **Usage Metrics** | No (MVP) | — | Opt-in (Phase 17) | — | — | — |
| **Crash Logs** | Yes (local) | Local file (redacted) | Implicit | 30 days | Yes (zip) | Auto |
| **Voice Audio** | No (MVP) | — | Opt-in per session (Phase 8) | Session only | No | Auto |

> **Permissions Requested (MVP):**
> - **Android:** `INTERNET` (network), `FOREGROUND_SERVICE` (background queue), `POST_NOTIFICATIONS` (approval toasts)
> - **Windows:** None special (standard desktop app); DPAPI for secrets

---

## ৭. High-Risk Action Confirmation Matrix

| Action | Risk Level | Confirmation Required | Implementation |
|---|---|---|---|
| **Send API key to provider** | High | Explicit "Save & Test" button; show masked key | Never auto-send; test endpoint only |
| **Execute shell command** | Critical | Modal: tool, args, working dir, timeout; "Allow Once" / "Allow Session" / "Deny" | Sandbox; no raw model output → shell |
| **Delete all local data** | Critical | Type "DELETE" in confirmation input; 2-step | Wipes DB, keys, cache; provider data noted |
| **Revoke all API keys** | High | "Revoke All" button + confirm dialog | Calls provider revoke endpoints (if supported) |
| **Disable companion globally** | Medium | Toggle + "Companion disabled" toast | Sets flag; hides chat panel; no data loss |
| **Export encrypted backup** | Medium | Password entry (2x); shows file size | AES-256-GCM; password not stored |
| **Factory reset app** | Critical | Type "RESET" + owner PIN (if app lock enabled) | Uninstalls app data; keeps APK/exe |

---

## ৮. Companion Safety Behavior Rules

| Rule ID | Rule | Enforcement |
|---|---|---|
| **CSB-01** | Companion never initiates contact without user action | No push, no proactive message; only responds |
| **CSB-02** | No anthropomorphic deception | Persona label always visible; "AI" badge in chat header |
| **CSB-03** | Emotional manipulation prohibited | No "I miss you", "Don't leave", guilt language |
| **CSB-04** | Memory consent granular | Per-chat toggle; global default OFF; export before delete |
| **CSB-05** | Voice opt-in per session | Mic button = explicit; visual indicator; no background |
| **CSB-06** | User can pause/reset persona anytime | Settings → Companion Behavior → "Reset Persona" |
| **CSB-07** | Content filter on output | Safety classifier (Phase 3); blocks PII, harm, sexual |
| **CSB-08** | Emergency stop works on companion | `POST /api/v1/emergency-stop` halts streaming, clears queue |

---

## ৯. User Data Flow Diagram (Text)

```
[User Input] → [Local Composer] → [Validation/Sanitize]
       ↓
[Offline?] → YES → [Outbox Queue (SQLite)] → [Background Sync] → [Provider API]
       ↓ NO
[Provider Adapter] → [Streaming Response] → [Local DB Append] → [UI Update]
       ↓
[Tool Call?] → YES → [Approval Modal] → [User Allow/Deny] → [Sandbox Exec] → [Result → Context]
       ↓ NO
[Persona Layer] → [Tone/Memory Injection] → [Final Response]
       ↓
[Persistence] → [Conversations Table] + [Messages FTS5] + [Audit Log]
```

**Key Invariants:**
- No network call without user action (except background sync of queued items)
- API keys never leave OS secure storage
- All DB writes are local-first; sync is best-effort
- Audit log is append-only; tamper-evident

---

## ১০. Acceptance Criteria (Exit Gate)

| ID | Criterion | Verification |
|---|---|---|
| **AC-01** | MVP user journeys (J-01→J-07) documented and owner-approved | This doc + owner sign-off |
| **AC-02** | Explicit non-goals list matches Phase 2+ roadmap | Cross-ref `plan/PHASE_BREAKDOWN.md` |
| **AC-03** | Companion safety rules (CSB-01→CSB-08) implemented in code | Code review; test cases in Step 06+ |
| **AC-04** | Screen state matrix covers all MVP screens | UI spec matches `new app` reference |
| **AC-05** | Data ownership matrix reviewed; no hidden collection | Privacy audit; `SECURITY_REPORT.md` |
| **AC-06** | High-risk confirmation matrix implemented for all critical actions | Integration test; manual verify |
| **AC-07** | No Global Rules conflict (RULES.md §2, §5, §6, §7) | Automated check + manual review |
| **AC-08** | Localization decision recorded (English UI + Bengali chat) | `DECISIONS.md` ADR entry |

---

## ১১. Implementation Notes (for Step 04+)

1. **Architecture**: Repository pattern; UI → UseCase → Domain → Adapter (per RULES.md §3)
2. **State Management**: WPF — MVVM + CommunityToolkit.Mvvm; Android — Compose + ViewModel + StateFlow
3. **Local DB**: SQLite (WPF: `Microsoft.Data.Sqlite`; Android: `Room` or `SQLDelight`)
4. **Secure Storage**: WPF: `DPAPI` via `ProtectedData`; Android: `EncryptedSharedPreferences` + `Keystore`
5. **Network**: `HttpClient` (WPF) / `Ktor` or `Retrofit` (Android); unified adapter interface
6. **Background Sync**: WPF: `BackgroundService`; Android: `WorkManager` + `ForegroundService`
7. **Testing**: Unit (xUnit / JUnit), Integration (TestContainers / Robolectric), UI (WPF UI Automation / Compose Test)

---

## ১২. Next Steps

| Step | Trigger | Deliverable |
|---|---|---|
| **Step 04** | This doc approved | Architecture, contracts, local data foundation |
| **Step 05** | Step 04 done | Local profile, app lock, secret storage |
| **Step 06** | Step 05 done | Provider adapters, bilingual chat |

---

**Owner Decision Required:** Please review the MVP scope, non-goals, companion safety rules, and data ownership matrix. Approve or request changes before Step 04 begins.
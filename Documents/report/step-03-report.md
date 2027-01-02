# Step 03 Report — MVP Behavior ও Companion Boundaries

- **Status:** COMPLETED
- **Date:** 2027-01-02
- **Step guide:** [`step-03-mvp-behavior.md`](../step/step-03-mvp-behavior.md)

## Scope

MVP user journeys, companion persona boundaries, screen states, data ownership matrix, explicit non-goals এবং high-risk action confirmation matrix নথিভুক্ত করা হয়েছে। `new app/stitch_mr.agentic_ai_workspace/` এর ডিজাইন সিস্টেম (Neo-Noir dark theme, violet accent, bilingual typography, 8px spacing, 3-panel layout) অনুযায়ী implementation scope স্থির করা হয়েছে।

## Work Completed

### 1. MVP User Journeys (7 journeys documented)
| Journey | Description | Key Screens |
|---|---|---|
| J-01 | First Launch & Local Profile | Welcome → Language → Profile → Workspace Home |
| J-02 | Chat Setup & Provider Config | Settings → Model Providers → API Key Entry → Test |
| J-03 | Bilingual Conversation | Composer → Streaming Response → History → Offline Queue |
| J-04 | Tool Approval Flow | Proposal → Modal (Allow/Deny/Session) → Audit Log |
| J-05 | Offline / Error / Empty States | Offline banner, empty illustration, retry with backoff |
| J-06 | Settings & Data Control | 11 categories, search, autosave, back navigation |
| J-07 | Data Export / Delete | Encrypted export, type "DELETE" confirm, wipe local |

### 2. Bengali/English Conversation Default
- **UI Language:** English (structural nav, buttons, labels)
- **Chat Language:** User choice per chat; default Bengali for `bn` locale
- **Fonts:** Noto Sans Bengali (headlines/body) + Inter (UI) + JetBrains Mono (code)
- **Localization:** Resource files (`.resx` / `strings.xml`); no hardcoded strings (Step 16 implementation)

### 3. Virtual Companion Persona — Fictional, User-Controlled
- **Identity:** Explicit "AI Companion" label; never human impersonation
- **Tone:** Configurable (Professional / Friendly / Minimal)
- **Memory:** User-controlled ON/OFF per chat; retention slider (1d–∞); export/delete anytime
- **Boundaries:** No emotional coercion, no dependency encouragement, no consent-less collection
- **Disable Controls:** Global toggle + per-chat "Pause persona"
- **Avatar/Voice:** Placeholder only (Phase 9+/8+); opt-in, visible indicators

### 4. Explicit Non-Goals (MVP Scope Boundary)
| Category | Out of MVP | Target Phase |
|---|---|---|
| Autonomous shell commands, silent file access | Phase 4+ |
| Always-on microphone, wake-word, background recording | Phase 8+ |
| Mandatory hosted AI, forced cloud sync, account lock-in | — |
| Unverified 3D avatar, Godot, physics, spatial audio | Phase 9+ |
| Team/multi-user, org billing, RBAC | Phase 11+ |
| Plugin marketplace, third-party sandbox | Phase 15+ |
| Advanced RAG, vector DB, semantic search | Phase 5+ |
| Windows device control (PowerShell/WMI) | Phase 6+ |
| Android pairing/LAN, QR, device mirroring | Phase 7+ |

### 5. Screen State Matrix (9 screens × 5 states)
All MVP screens documented for: **Loading, Empty, Error, Disabled/Planned, Ready** — with specific copy and behavior per state.

### 6. Data Collection, Permissions & Ownership Matrix
| Data Type | Stored | Consent | Retention | Export | Delete |
|---|---|---|---|---|---|
| Local Profile | SQLite | Explicit @ launch | Until delete | Yes | Yes |
| Conversation History | SQLite (FTS5) | Implicit by chat | User slider | Yes | Yes |
| API Keys | OS Secure Storage | Explicit per provider | Until revoke | No (secret) | Yes |
| Tool Approvals | SQLite (append-only) | Implicit by approval | 1 year (audit) | Yes | No (integrity) |
| Usage Metrics | No (MVP) | Opt-in (Phase 17) | — | — | — |
| Crash Logs | Local file (redacted) | Implicit | 30 days | Yes | Auto |
| Voice Audio | No (MVP) | Opt-in/session (Phase 8) | Session only | No | Auto |

**Permissions (MVP):**
- Android: `INTERNET`, `FOREGROUND_SERVICE`, `POST_NOTIFICATIONS`
- Windows: Standard desktop; DPAPI for secrets

### 7. High-Risk Action Confirmation Matrix (7 actions)
| Action | Risk | Confirmation |
|---|---|---|
| Send API key to provider | High | Explicit "Save & Test"; masked display |
| Execute shell command | Critical | Modal: tool, args, dir, timeout; Allow Once/Session/Deny |
| Delete all local data | Critical | Type "DELETE"; 2-step |
| Revoke all API keys | High | "Revoke All" + confirm dialog |
| Disable companion globally | Medium | Toggle + toast |
| Export encrypted backup | Medium | Password 2x; AES-256-GCM |
| Factory reset app | Critical | Type "RESET" + PIN (if app lock) |

### 8. Companion Safety Behavior Rules (8 rules)
CSB-01: No proactive contact → CSB-08: Emergency stop halts streaming. All rules mapped to enforcement mechanism (code/UI/config).

### 9. User Data Flow Diagram
Text-based flow: User Input → Validation → Offline Queue / Provider Adapter → Streaming → Local DB → Tool Approval → Persona Layer → Persistence. Invariants documented.

### 10. Acceptance Criteria (8 criteria)
AC-01 through AC-08 covering journeys, non-goals, safety rules, screen states, data ownership, confirmations, Rules conflict check, localization decision.

## Design Reference Alignment

| Design Token | `new app` Reference | MVP Implementation Target |
|---|---|---|
| **Colors** | `#262626` base, `#2D2D2D` sidebar, `#8B5CF6` violet | WPF `App.xaml` resources; Compose `MaterialTheme` |
| **Typography** | Inter + Noto Sans Bengali + JetBrains Mono | FontFamily resources; `font-bilingual` class |
| **Spacing** | 8px base (xs=4, sm=8, md=12, lg=16, workspace-gap=20) | Margin/Padding scales in both platforms |
| **Radius** | 8–14px (sm=8, DEFAULT=10, md=12, lg=14) | CornerRadius (WPF) / RoundedCornerShape (Compose) |
| **Layout** | Desktop: 3-panel (Sidebar 260px / Workspace flex-1 / Chat 430px) | WPF Grid 3-col; Android: Top bar + Workspace + Bottom nav |
| **Motion** | 150ms ease-out state change; 220ms drawer slide | WPF Storyboard / Compose `animate*AsState` |

## Validation

| Check | Result |
|---|---|
| MVP journeys cover all core flows | ✅ 7 journeys, first-launch to data-delete |
| Non-goals explicitly listed | ✅ 9 categories with target phases |
| Companion safety rules enforceable | ✅ 8 rules with code/UI/config mapping |
| Screen states cover all MVP screens | ✅ 9 screens × 5 states |
| Data ownership matrix complete | ✅ 7 data types, consent/retention/export/delete |
| High-risk confirmations for all critical actions | ✅ 7 actions, risk-graded |
| No Global Rules conflict (RULES.md §2,5,6,7) | ✅ Verified: local-first, consent, no silent fallback, fictional persona |
| Localization decision recorded | ✅ English UI + Bengali chat; ADR needed |

## Evidence

- **Step document:** `Documents/step/step-03-mvp-behavior.md`
- **Design reference:** `new app/stitch_mr.agentic_ai_workspace/mr.agentic_ai_design_system.md`
- **UI references:** `mr.agentic_ai_workspace/code.html`, `mr.agentic_ai_workspace_android/code.html`, `mr.agentic_ai_settings_android/code.html`, `color_theme_customization_windows/code.html`

## Gate Decision

Step 03 planning complete. MVP scope, companion boundaries, screen states, data matrix, and safety rules are documented and aligned with `new app` design references. **Ready for Step 04 (Architecture, Contracts & Local Data Foundation).**

## Owner Approval Required

Please review the MVP scope (especially non-goals and companion safety rules) and confirm before Step 04 begins.
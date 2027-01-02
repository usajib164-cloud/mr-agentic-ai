# MR_Agentic_Ai — Greenfield Product Roadmap

> **Status:** পরিকল্পনা; কোনো feature implemented বলে দাবি করা হচ্ছে না। এই roadmap নতুন করে শুরু হওয়া Windows + Android AI companion-এর জন্য। বিদ্যমান source code না থাকলে প্রথম ধাপে যাচাই করে repository ও development skeleton তৈরি হবে।

## 1. Product Goal

একটি open-source AI Companion Operating System তৈরি করা, যেখানে user বাংলা ও English-এ chat/voice করতে পারবেন, নিজের পছন্দের AI provider/model বেছে নেবেন, অনুমোদিত tools দিয়ে Windows/Android কাজ করাবেন, personal memory ব্যবহার করবেন এবং device-গুলো নিরাপদে pair/sync করবেন। App Apache-2.0 হবে; paid SaaS বা proprietary API core dependency হবে না। External hosted provider ঐচ্ছিক adapter; self-hosted/local path থাকবে।

**Architecture:** Modular Monolith, adapter-based, local-first, hybrid deployment, plugin-extensible।

## 2. Delivery Strategy

একবারে সব feature নয়; প্রতিটি ধাপে চালানো যায় এমন vertical slice। প্রথমে foundation ও trust boundary, তারপর chat, তারপর permission-gated tool execution; voice/avatar এবং multi-agent পরে। প্রতিটি phase-এর নির্দিষ্ট exit gate না পেরোলে পরের phase শুরু হবে না।

## 3. Phased Roadmap

| Phase / কখন | কী তৈরি হবে | কীভাবে তৈরি হবে | Exit gate |
|---|---|---|---|
| **0 — Project foundation** প্রথমে | Git repo structure, Apache-2.0, README, `.gitignore`, CI, docs, coding rules, versioning, threat model, design system tokens | Windows desktop ও Android shell আলাদা app; shared contracts; branch/PR flow; dependency/license inventory; responsive wireframes | clean checkout থেকে documented build; CI green; কোনো secret নেই; source-of-truth docs আছে |
| **1 — Technical spikes & architecture lock** Phase 0-এর পরে | target hardware profile, backend/client communication, SQLite strategy, provider adapter spike, Android↔Windows LAN pairing spike, localization + voice feasibility | throwaway spike branch; metrics/risks লিখে; license/security audit শেষে candidate বাছাই; D-ADR decision records | প্রতিটি core uncertainty-তে লিখিত ফল; MVP scope এবং tested technology matrix অনুমোদিত; unsupported choice বাদ |
| **2 — Secure local app shell + profile** | Windows/Android navigation, unified theme, local profile, lock/unlock, settings, error/loading/empty states, localization infrastructure | UI token/component library আগে; backend auth boundary; OS secret storage abstraction; repository/service pattern; no tool execution | desktop/mobile shell build; profile persistence; lock behavior; accessibility & responsive review; secret never in logs |
| **3 — Provider-independent AI chat (MVP)** | text chat, conversation persistence, streaming, model/provider picker, Bengali/English system behavior, persona config (“virtual companion”), cancel/retry | backend-only provider adapters; typed request/response; client never stores provider keys; first provider mock contract then optional live provider; attribution and usage limits | stream/cancel/error tests; provider switch; offline UI; privacy consent; prompt injection baseline; no silent fallback |
| **4 — Agent runtime & permission engine** | task lifecycle, planner, tool registry, approval UI, audit events, emergency stop, bounded retries/timeouts | AI produces typed proposed action; policy evaluates scope; user approves sensitive actions; isolated executor runs; result sanitized and recorded | default-deny tests; no direct model-to-shell path; deny/approve/cancel/timeout; worker truly stops; audit trace complete |
| **5 — Memory, files & RAG** | user notes, selected-file ingestion, chunk/search, citations, memory controls, export/delete | local DB + FTS first; embedding adapter optional after benchmark; ingestion sandbox; provenance retained; retrieval scoped to current permissions | citation/source display; delete/export; access control; malformed/large file handling; backup/restore checked |
| **6 — Windows control** | app discovery/launch, selected-folder file operations, window/context actions; later notification actions | Rust/Tauri platform adapter or narrowly scoped backend service; capability allowlists; preview before changes; explicit approval for write/delete/run | path traversal and privilege tests; no arbitrary shell by default; destructive confirmation; emergency stop and audit |
| **7 — Android companion + paired device** | Android notification features, selected file/share actions, task relay, device pairing, revoke, sync queue | Android runtime permissions on demand; Keystore device identity; QR bootstrap + authenticated TLS channel; LAN disabled before explicit pairing; idempotent outbox | wrong/expired/replay rejection; revoked device blocked; reconnect/offline sync without duplicates; user sees permission/sync state |
| **8 — Voice assistant** | push-to-talk bilingual live conversation; streaming STT/LLM/TTS; interrupt/barge-in; later optional wake word | independent STT/TTS adapters; benchmark actual Bengali/English samples; mic indicator and explicit consent; process locally where feasible; document hosted data path | latency/quality targets measured on target devices; interruption; noisy network recovery; no recording by default; permission lifecycle tests |
| **9 — 2D virtual companion** | 2D avatar states synced to listening/thinking/speaking; personalization | lightweight licensed/project-owned assets; animation state machine isolated from chat; reduced-motion and static fallback | low-end device performance; asset provenance; accessibility; no avatar state presented as real emotion/identity |
| **10 — Optional 3D companion** | 3D avatar/scene, only if target device budgets support it | renderer spike and license review; 2D remains default; load assets asynchronously; performance/battery budgets | measured FPS/memory/thermal on minimum device; graceful 2D fallback; install-size budget met |
| **11 — Multi-agent & workflow** | specialist agents, bounded delegation, resumable workflows, shared approval/audit | same permission engine and tool registry; explicit capabilities per agent; quotas, loop limits, deterministic task graph | delegation cannot widen permissions; failure/cancel recovery; budget enforcement; full trace and replayable test fixtures |
| **12 — Hybrid/self-hosted production** | optional self-hosted API/sync, local model runtime adapter, signed packaging/update, backup/recovery, admin policy | deployment profiles (local-only / self-hosted); no mandatory cloud; migration and rollback plan; SBOM and reproducible builds | clean install/update/uninstall; restore drill; security review; compatibility matrix; release checks all pass |

## 4. MVP Definition

MVP শেষ হবে Phase 4-এর নিরাপদ vertical slice-এ: Windows ও Android shell; এক local profile; provider-abstracted bilingual text chat; conversation save/load; companion persona settings; permission engine; সীমিত non-destructive tool execution; audit/stop; offline-safe UI। Android pairing ও device control পরের milestone, তবে architecture-এ শুরু থেকেই প্রস্তুত থাকবে।

MVP-তে local LLM runtime বাধ্যতামূলক না করলেও adapter contract প্রথম থেকে রাখতে হবে, যাতে পরে provider বদলানো যায়। Hardware support না জানা পর্যন্ত local runtime/3D performance guarantee দেওয়া যাবে না।

## 5. Cross-platform Module Map

- `clients/windows`: Tauri shell, UI, Windows capability adapters
- `clients/android`: Compose shell, Android capability adapters
- `core/domain`: entities, policies, use cases, typed errors (platform-neutral)
- `core/application`: chat/task orchestration, repositories/interfaces
- `services/api`: local API, auth, events, provider routing
- `modules/chat`, `modules/agents`, `modules/memory`, `modules/devices`, `modules/voice`, `modules/persona`
- `adapters/providers/*`, `adapters/storage/*`, `adapters/platform/*`
- `shared/contracts`: versioned API/event schemas; generated clients only where reliable
- `docs`: central docs, phase records, ADRs, threat model, privacy/data lifecycle

UI database access করবে না। UI → use case/service → repository interface → adapter/database এই dependency direction বজায় থাকবে। Circular dependency নিষিদ্ধ।

## 6. Phase-by-phase Routine

প্রতি phase-এ: (1) source/status inspect, (2) docs ও prior exit gate যাচাই, (3) scope/acceptance criteria লিখে, (4) dependency/license/security review, (5) architecture/API/UI design, (6) ছোট implementation slices, (7) unit/integration/security/UI tests, (8) accessibility/performance review, (9) docs/status/ADR update, (10) full relevant validation, (11) diff ও secret scan, (12) commit; user/repo policy অনুযায়ী PR/review; (13) push কেবল সফল validation ও অনুমোদিত repository workflow-তে। Failure হলে phase `BLOCKED`/`TESTING` থাকবে, Passed বলা যাবে না।

## 7. Timeline Policy

Calendar duration এখন অনুমান করা হবে না—team size, hardware, provider credentials ও feature depth অজানা। কাজকে phase এবং exit gate দিয়ে মাপা হবে। Phase 0 ও spike-এর পর task estimate ও milestone calendar তৈরি হবে। Voice ও 3D-র সময় benchmark না হওয়া পর্যন্ত commitment নয়।

## 8. Open Product Decisions

- Minimum Windows/Android OS, RAM, CPU/GPU target.
- Local LLM runtime MVP-তে, নাকি Phase 12-এ; self-hosted server প্রথম release-এ কতটা জরুরি.
- Virtual companion persona-র boundary, memory consent এবং user-controlled tone.
- Bengali UI এখনই, নাকি English UI + Bengali/English AI conversation; Arabic/Hindi localization কোন milestone-এ.
- Voice push-to-talk MVP, wake-word later—অনুমোদন দরকার.
- প্রথম Windows/Android actions এবং কোনগুলোর জন্য প্রতিবার confirmation.
- প্রথম sync LAN-only, নাকি self-hosted internet relay-ও প্রথম release-এ.
- Project repository visibility: private (আপনার দেওয়া নিয়ম), existing repository থাকলে সেটি আগে যাচাই.


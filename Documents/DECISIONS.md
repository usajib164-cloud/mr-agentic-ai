# MR.Agentic AI — Decisions (Documentation Copy)

> **বাংলা সারসংক্ষেপ:** প্রকল্পের সব গুরুত্বপূর্ণ সিদ্ধান্তের সারসংক্ষেপ। মূল ও বিস্তারিত তালিকা: `plan/DECISION_LOG.md`।
> **Authoritative source:** [`plan/DECISION_LOG.md`](../plan/DECISION_LOG.md)

Last updated: 2026-12-27

## Locked / Completed

| ID | Decision | Status |
|---|---|---|
| D-001 | Windows: Tauri 2 + React + TypeScript; Android: Kotlin + Jetpack Compose; Avatar: Godot (future). No Flutter. | Approved |
| D-002 | Non-coder owner; AI-assisted development (AI writes code/tests/docs; owner approves/verifies). | Approved |
| D-003 | V1 priorities: Core AI Agent System → Windows Device Integration → Android Companion; 3D Office optional later. | Approved |
| D-004 | Distribution: GitHub Releases + direct APK sideload first; Play Store later; respect Android restricted APIs/background limits. | Approved |
| D-005 | Local-first, single-user; no mandatory cloud account; no Billing/Subscription/Team; optional user-provided cloud API. *(amended by D-019)* | Approved (amended) |
| D-006 | Dev hardware: i5-10310U, 16 GB RAM (15.8), no dGPU, Windows 11 Pro 23H2 (22631); Android test: Redmi 14C, Android 16, 6 GB. | Approved |
| D-007 | Bengali voice important; no local voice models in V1; online provider path; owner provides 30 Bengali voice samples. *(amended by D-018/D-019)* | Approved (amended) |
| D-008 | Device page = Windows local device: status, permissions, resource usage, active tasks, control, working Emergency Stop. | Approved |
| D-009 | Virtual Computer = truthful AI Workspace (no VM in V1); no fake activity; future VM interface kept open. | Approved |
| D-010 | Remote access V1 = same LAN/Wi-Fi only, authenticated + encrypted + permissioned; internet relay later. | Approved |
| D-011 | Optional configurable Companion Persona (name/voice/appearance changeable; 2D first, 3D later; CC0/CC-BY or own assets). | Approved |
| D-012 | Main license Apache-2.0; no GPL/AGPL in core; no non-commercial-only weights; verify every dependency/model/asset license. | Approved |
| D-013 | Copyright: **Copyright 2026 MR.Agentic AI**. | Approved |
| D-014 | Documentation language: Bengali + English. | Approved |
| D-015 | App UI language: **English only**. *(Amended by D-029: the Home hero heading/greeting may be Bengali exactly as in the owner-approved design; all other UI labels stay English.)* | Approved (amended by D-029) |
| D-016 | GitHub repo `mr-agentic-ai`; local root `C:\MR.Agentic AI`; `plan/` for plans, `Documents/` for docs, app code at root; `new app/` and `old file/` never pushed. | Approved |
| D-017 | GitHub public repo `usajib164-cloud/mr-agentic-ai`; git author `MR.Agentic AI` / `usajib164-cloud@users.noreply.github.com`. | Approved |
| D-018 | Stage 1 revised: no local model downloads; isolated Python venv; owner-provided 30 voice samples; Android test on Redmi 14C via USB Debugging; Godot not installed now. | Approved |
| D-019 | **No local AI models in V1**; online AI via user-provided API key; provider-agnostic adapter; local-first applies to data/storage/control. | Approved |
| D-020 | New UI design rules (2026-12-26) discarded; earlier UI plan retained (`plan/Home.md`, `plan/text 1.txt`, screenshots). *(Visual direction superseded by D-029; three-panel layout and full-page Settings retained.)* | Approved (visual direction superseded by D-029) |
| D-021 | Permanent engineering rules: Documents structure, English code comments, Git policy, validation, phase reports, no fake work. | Approved |
| D-022 | Legacy `C:\mr-agentic-ai` moved to `old file/` (32,769 files, ~2.97 GB); source folder removed; excluded from Git. | Completed |
| **D-023** | **Online AI providers & model choice:** first-release providers **Google Gemini, OpenRouter, OpenCode, Kilo Code** — all four supported; user freely chooses the model (dynamic provider catalog + custom model ID); no hardcoded single model, no silent fallback. Plan: `plan/PROVIDER_INTEGRATION_PLAN.md`. Live verification pending real keys (S1). | Approved |
| **D-025** | **API key delivery:** local `.env` at repo root created (Git-ignored) with four empty placeholders (`GEMINI_API_KEY`, `OPENROUTER_API_KEY`, `OPENCODE_API_KEY`, `KILO_API_KEY`); tracked `.env.example` template; owner fills real keys locally; OS keychain in app (planned). Real keys not yet added. | Approved — template created; keys pending |
| **D-026** | **Assets folder:** `assets/` with `windows/`, `android/`, `branding/`, `voice-samples/` (READMEs tracked); media files Git-ignored by default; provenance register + license audit before any asset is committed; provider logos not bundled. | Approved — folder created |
| **D-027** | **Planning before code:** complete all planning docs before any application code; Phase 0 starts only after owner approves the complete plan. | Approved — owner approved starting Phase 0 on 2026-12-26 |
| **D-028** | **Android testing & delivery via APK:** Android verification uses built installable APK (debug/release) sideloaded on the Redmi 14C; it must not depend on permanent USB Debugging/PC connection. ADB/USB is optional only; automated checks via JVM unit tests and emulator where available. | Approved |
| **D-029** | **UI design source & layout (2026-12-27):** owner-provided designs in local `new app/` are the visual/layout reference and supersede D-020's visual direction. Monochrome gray + violet palette (`#262626` base, `#2D2D2D` panel, `#363636` elevated, `#8B5CF6`/`#7C3AED` accent). Desktop: sidebar + workspace + AI Chat; Home hero may use the designed Bengali heading/greeting (limited D-015 exception). **Settings opens as a separate full-window page**; Android bottom nav = Workspace / AI Chat / Agents / Terminal with **Settings as a separate full-screen page**. All unbuilt settings and demo values in the designs (billing, fake usage/charts, demo agents, profile/plan) are shown honestly as planned / local-only / not available, never simulated; `new app/` media is not copied into the repo. Implemented in the Phase 0 shell. | Approved — implemented in Phase 0 shell |
| **D-030** | **Phase 1 starts while Stage 1 spikes stay open (2026-12-27):** owner directed starting Phase 1 now; UI design improvements are deferred. Phase 1 (Backend & Database) proceeds without keys/voice data; Stage 1 S1–S6 and `TECHNOLOGY_LOCK_REPORT.md` remain open (S1 needs `.env` keys, S2 needs 30 voice samples + D-024, S3–S6 need audits/approvals); no spike is waived; Phase 3 entry still requires S1/key. | Approved — Phase 1 started |
| **D-031** | **Phase 1 backend dependencies (2026-12-27):** approve SQLAlchemy 2.1.10, Alembic 1.20.1, PyYAML 6.0.5 (transitive Mako 1.4.3, MarkupSafe 3.0.4) after audit — MIT/BSD-3-Clause, OSV no advisories at audit time, pinned in `requirements-dev.txt`/`requirements.lock`, installed only in local `backend/.venv`. | Approved |

## Pending

| ID | Topic | Needed |
|---|---|---|
| D-024 | 30 Bengali voice samples | Owner confirms location (proposed: `assets/voice-samples/`, local + Git-ignored) and places the 30 samples |

## How to add a decision

1. Record it in `plan/DECISION_LOG.md` with next ID, status, date and rationale.
2. Update this summary table.
3. Update affected docs (`DOCUMENT.md`, `PROJECT_STATUS.md`, plan).

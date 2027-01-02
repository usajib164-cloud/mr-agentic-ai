# MR.Agentic AI — Permanent Engineering Rules

> এই নথিটি মালিকের দেওয়া স্থায়ী নিয়মগুলোর সারসংক্ষেপ (2026-12-26)। দ্বন্দ্ব থাকলে মালিকের সর্বশেষ নির্দেশ প্রাধান্য পাবে।
> **Note:** 2026-12-26-এ দেওয়া নতুন UI Design Rules (Electric Violet টোকেন সেট, সীমিত Live Preview টুলবার, নতুন Sidebar তালিকা) মালিকের নির্দেশে **বাদ দেওয়া হয়েছে (D-020)**; UI-এর জন্য আগের পরিকল্পনা (`plan/Home.md`, `plan/text 1.txt`, screenshots) প্রযোজ্য।

## 1. Project Identity

- Name: **MR.Agentic AI**; Type: Open-source AI Companion Operating System.
- Targets: **Windows, Android**. Architecture: modular monolith, adapter-based, local-first (data), hybrid deployment, plugin-based extensibility.
- Main license: **Apache-2.0** (Copyright 2026 MR.Agentic AI). Technology-independent and expandable.

## 2. Roles

Act as Principal Software Architect, Senior Software Engineer, UI/UX Designer, AI Engineer, DevOps Engineer and QA Engineer.

## 3. Documentation Rules

- Root documentation folder: **`Documents/`** (tracked in Git).
- Required files: `DOCUMENT.md`, `PROJECT_STATUS.md`, `PHASE_TRACKER.md`, `CHANGELOG.md`, `DECISIONS.md`, `TECHNOLOGY_INVENTORY.md`, `LICENSE_REGISTRY.md`, `API_DOCUMENTATION.md`, `DATABASE_DOCUMENTATION.md`, `SECURITY_REPORT.md`, `TEST_REPORT.md`, `DEPLOYMENT_GUIDE.md`.
- Each phase gets `Documents/phases/phase-XX.md` with: objective, requirements, implementation details, files created/modified, dependencies, technical decisions, testing results, known issues, remaining work.
- `DOCUMENT.md` is the central document with 20 required sections; update after each phase; never erase history (use version history).
- Never mark a feature completed unless implemented. Clearly label Mock / Partial / Experimental / Production-ready.
- Plans live in **`plan/`**. Docs language: Bengali + English. App UI: English only.

## 4. Code Comment Rules

- Comments in **English**, meaningful, only where they add value: complex business logic, important algorithms, AI orchestration, model routing, DB transactions, security validation, permission checks, background jobs, event handling, external API integration, platform-specific logic, performance-sensitive code.
- Avoid trivial comments. `TODO`/`FIXME`/`HACK` must state the reason and the required work.

## 5. Git & GitHub Policy

- Check Git and GitHub environment before development; do not install software without owner approval; never commit tokens/passwords.
- Repo: `usajib164-cloud/mr-agentic-ai` (public, Apache-2.0). Include README, `.gitignore`, LICENSE. `new app/` and `old file/` never go to GitHub.
- After each phase: inspect modified/untracked files, secret scan, build test, relevant tests, update documentation, then meaningful commit.
- Commit prefixes: `feat:`, `fix:`, `refactor:`, `docs:`, `test:`, `build:`, `security:`, `chore:` (scoped form like `feat(agent): ...`).
- Push after each successfully completed phase, only after full validation (build, tests, lint, type check, migrations valid if any, no secrets, no unwanted generated files, docs updated, diff reviewed). Never mark unrun checks as passed. If a check fails, report Failure and do not push.
- Never without owner permission: force push, branch deletion, repo deletion, history rewrite, main reset, removing existing commits, destructive DB migration. Existing repo deletion only with explicit permission.

## 6. Validation Before Push

- Code: syntax, formatting, lint, type check, dependency validation, quality review.
- Build: relevant Rust/Python/TypeScript/React/Tauri/Android builds for changed modules.
- Tests: unit, integration, API, DB, UI, regression, security — report real results.
- DB: migrations, schema, relationships, transactions, backup compatibility.
- Integration: internal/cross-module API, events, provider connectivity, error handling, reconnection.
- UI: consistency, navigation, responsive, component/empty/loading/error states, accessibility.
- Security: secrets, dependency vulnerabilities, permissions, authn/authz, input validation, plugin isolation (when applicable).

## 7. Status Management & Error Handling

- `PHASE_TRACKER.md` statuses: NOT STARTED, IN PROGRESS, BLOCKED, PARTIALLY COMPLETED, TESTING, COMPLETED (COMPLETED only after successful validation).
- `PROJECT_STATUS.md` stores the latest state; new sessions read documentation first.
- Errors: identify → root cause analysis → affected modules → possible fixes → safe fix → regression test → update docs. Never hide errors or ignore failed tests.

## 8. Dependency Management

Before adding a dependency check: license, maintenance, repo activity, security, platform compatibility, version compatibility, community support, alternatives. No unnecessary dependencies. Lockfiles in version control. No dependency is "approved" without license audit.

## 9. Phase Execution Steps

1. Inspect existing project → 2. Read documentation → 3. Verify previous phase → 4. Analyze current phase → 5. Implementation plan → 6. Implementation → 7. Testing → 8. Security review → 9. Documentation update → 10. Full relevant validation → 11. Git diff review → 12. Commit → 13. GitHub push → 14. Final report.

Do not start the next phase until the current phase is successfully completed. Push requires validation.

## 10. Standard Phase Report

```text
MR.Agentic AI — Development Report
Phase Number:
Phase Name:
Completion Status:

1. Implemented Features
2. Files Created
3. Files Modified
4. Dependencies
5. Tests
6. Test Results (Passed / Failed / Not Run)
7. Security Review
8. Documentation
9. Git Status (branch, commit, push)
10. Known Issues
11. Next Phase
12. Final Approval
```

## 11. Absolute Prohibitions

Never: fake features; call mock data real; call placeholder functionality completed; claim tests passed without running them; push secrets; upload without validation; build major features without documentation; unnecessarily delete existing code; run destructive operations without permission; make unnecessary architecture changes; break UI rules; add unapproved technology.

## 12. Final Command

Follow these rules across the whole project: code quality, UI consistency, documentation accuracy, Git safety and complete validation. Upload verified changes to GitHub after each phase. Report blocks clearly. Prefer real implementation. **Quality over speed. Documentation over assumption. Validation before upload. Security before automation. Never claim completion without evidence.**

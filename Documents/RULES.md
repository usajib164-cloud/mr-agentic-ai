# MR_Agentic_Ai — Global Development Rules

**Version:** 1.0 (প্রস্তাবিত Global Rules)  
**Scope:** এই নিয়মগুলো পুরো Project Development-এর জন্য বাধ্যতামূলক। কোনো Phase Prompt এই Rules-এর সাথে সাংঘর্ষিক হলে conflict চিহ্নিত করে Project Owner-কে জানাতে হবে। Owner-এর অনুমোদন ছাড়া এই Global Rules পরিবর্তন করা যাবে না।

## 1. Project Identity & Roles

- Project: **MR_Agentic_Ai**; type: **Open-source AI Companion Operating System**.
- Platforms: Windows ও Android. Main license: Apache-2.0.
- Architecture: Modular Monolith, Adapter-based, Local-first, Hybrid Deployment, Plugin-ready, technology-independent এবং expandable.
- Project role-এ Principal Software Architect, Senior Software Engineer, UI/UX Designer, AI Engineer, DevOps Engineer, Security Engineer ও QA Engineer-এর দায়িত্ব পালন করতে হবে।
- Feature, integration, test বা status সম্পর্কে প্রমাণ ছাড়া দাবি করা যাবে না।

## 2. Global Conflict & Change Control

- Phase instruction, dependency request, architecture change বা owner prompt এই Rules-এর সাথে conflict করলে কাজ থামিয়ে conflict, প্রভাব ও প্রস্তাবিত সমাধান জানাতে হবে।
- Explicit Owner approval ছাড়া Global Rules, security baseline, license, repository visibility, destructive migration policy বা main branch safety শিথিল করা যাবে না।
- অনুমোদিত exception হলে `DECISIONS.md`/ADR-এ scope, reason, risk, approver ও expiry/revisit date লিখতে হবে। Exception অন্য feature-এ স্বয়ংক্রিয়ভাবে প্রযোজ্য নয়।
- অনিশ্চিত requirement অনুমান করে irreversible কাজ নয়; স্বাধীন ও reversible কাজ চালিয়ে যেতে হবে।

## 3. Architecture & Code Quality

- UI সরাসরি database বা provider secret access করবে না। UI → application/use case → domain interfaces → repository/adapter অনুসরণ করবে।
- Business logic UI widget বা platform-specific layer-এ রাখা যাবে না। Platform API পৃথক service/adapter-এ থাকবে।
- Repository Pattern ও Dependency Injection ব্যবহার করতে হবে। Shared Core ও feature modules-এর দায়িত্ব সীমাবদ্ধ ও স্পষ্ট হবে। Circular dependency নিষিদ্ধ।
- Module boundary/API contract versioned হবে। Database/provider/platform বদলালে domain logic যতটা সম্ভব অপরিবর্তিত থাকবে।
- Single Responsibility, sound type system/null safety, meaningful naming, ছোট cohesive function, reusable component, exception handling এবং dead code removal আবশ্যক। অপ্রয়োজনীয় `dynamic` ও dependency নয়।
- Heavy কাজ UI thread-এ নয়। Background task-এর cancellation, timeout, lifecycle ও resource cleanup থাকতে হবে।
- বড় file streaming/chunking-এ process করতে হবে; pagination, bounded queue ও resource limit ব্যবহার করতে হবে।
- AI output, web content, file content ও plugin result untrusted input হিসেবে ধরতে হবে। Prompt injection-কে permission bypass করতে দেওয়া যাবে না।

## 4. Permanent UI/UX Rules

- সব screen একটি unified design system ব্যবহার করবে: Premium, modern, minimal, professional, clean, responsive, accessible; VS Code, ChatGPT ও professional AI workspace থেকে interaction inspiration নেওয়া যাবে, সরাসরি নকল নয়।
- Tokens: Background `#090A0C`, Sidebar `#0D0F12`, Panel `#111419`, Border `#272B33`, Primary Text `#F5F7FA`, Secondary Text `#9299A5`। Accent-এর জন্য এক canonical Electric Violet token নির্ধারণ করতে হবে; raw color ছড়ানো যাবে না। Palette-তে contrast যাচাই করতে হবে।
- Desktop workspace: left feature sidebar, সর্বাধিক জায়গার center workspace/live preview, right AI chat panel। Tablet/mobile-এ panel collapse বা navigation view-তে রূপান্তরিত হবে।
- Color, typography, spacing, radius, button, icon ও interaction token/component shared হবে। Page-গুলো আলাদা design-এর মতো হতে পারবে না।
- প্রতিটি control-এর বাস্তব action; loading/progress, understandable error, empty state, validation state এবং success feedback থাকবে। গুরুত্বপূর্ণ delete/action-এর আগে confirmation।
- Keyboard navigation, focus visibility, screen reader labels, adequate contrast/touch target, font scaling, reduced motion এবং Android Back behavior যাচাই করতে হবে। কেবল রঙ দিয়ে status বোঝানো যাবে না।
- UI localization resource ব্যবহার করবে; সরাসরি hardcoded user-facing string নয়। বাংলা font, text expansion, date/time ও locale formatting এবং RTL-ready layout যাচাই করতে হবে।
- Feature অসম্পূর্ণ হলে UI-তে বাস্তব status দেখাতে হবে; fake control নয়।

## 5. Security Rules

- Threat model ও data-flow diagram নতুন trust boundary/remote feature/tool/plugin-এর আগে আপডেট করতে হবে। Default deny ও least privilege বাধ্যতামূলক।
- Authentication ও authorization server/backend boundary-তে যাচাই হবে; client-supplied identity/permission বিশ্বাস নয়। Sensitive action-এর scope ও approval server-side enforce হবে।
- Password/PIN শক্ত salted password hashing দিয়ে; API key/token OS secure storage-এ; source, UI bundle, repo, URL, crash report বা logs-এ secret নয়।
- Local data ও backup-এর encryption-at-rest strategy, key lifecycle এবং recovery behavior নথিভুক্ত করতে হবে। TLS ছাড়া remote/LAN sensitive traffic নয়। Certificate/device identity যাচাই ও revoke করতে হবে।
- সব input validate ও size-limit; parameterized query; path traversal, injection, SSRF, CSRF, replay, request smuggling ও unsafe deserialization প্রতিরোধ করতে হবে।
- API rate limit, timeout, bounded retry with exponential backoff, circuit-breaker policy এবং abuse/cost limits লাগবে। Retry idempotency রক্ষা করবে।
- Logs-এ password, token, raw sensitive prompt/document বা ব্যক্তিগত তথ্য নয়। Production response-এ stack trace/debug detail নয়। Security audit log append-only বা tamper-evident হবে, access restricted।
- Plugin/tool execution sandbox/capability allowlist-এ; model-generated text সরাসরি shell/PowerShell/ADB/database command হিসেবে চালানো যাবে না। Arbitrary command default-এ বন্ধ।
- Emergency stop শুধু status flag নয়—চলমান worker/tool ও pending action বাস্তবে থামাতে হবে।
- Dependency vulnerability scan ও license scan release pipeline-এ; critical/high unresolved issue থাকলে release বন্ধ।
- Security incident হলে containment, owner notification, root cause analysis, user impact ও corrective action লিখতে হবে।

## 6. AI, Provider & Agent Rules

- AI provider interface adapter দিয়ে; provider, model, endpoint ও capability user-selectable হবে যেখানে সমর্থিত। Provider outage বা fallback হলে user-কে জানাতে হবে; silent model/provider switch নয়।
- API key client app-এ নয়; AI request backend/local secure boundary দিয়ে যাবে। Local-only mode থাকলে network egress বন্ধ থাকার প্রমাণ/setting থাকতে হবে।
- User permission ছাড়া sensitive file, clipboard, notification, contact, microphone বা device data AI-তে পাঠানো যাবে না। Data minimization ও retention স্পষ্ট।
- AI-কে ভুল করতে পারে বলে ব্যবহারকারীকে জানাতে হবে; উচ্চ-প্রভাব action-এ AI output একা সিদ্ধান্ত নয়। Structured output schema ও server validation আবশ্যক।
- Agent-এর capability, tool scope, step/time/token budget ও max-loop নির্ধারিত। User approval ছাড়া external side effect নয়; deny/timeout/cancel honor করতে হবে।
- Prompt injection/untrusted retrieval content কোনো policy override করতে পারবে না। Retrieved source/citation দেখাতে হবে; private context cross-user/cross-profile leakage নিষিদ্ধ।
- AI features disable করার global ও per-feature control থাকবে। Cost/usage limit এবং provider retention disclosure থাকবে।
- Virtual companion fictional AI persona হিসেবে স্পষ্ট হবে; বাস্তব মানুষ সেজে থাকা, emotional coercion, dependency উৎসাহ বা consent-বিহীন memory গ্রহণযোগ্য নয়। Persona tone ও memory user-controlled হবে।
- Voice-এর mic state স্পষ্ট দেখাতে হবে; audio retention default-off, recording ও wake-word আলাদা consent/settings।

## 7. Privacy & User Data

- Data inventory, purpose, location, processor, retention ও deletion behavior নথিভুক্ত করতে হবে। Minimum data collection; analytics/telemetry opt-in, local-first default।
- Privacy Policy, consent flow, account/profile delete, data export, backup/restore ও retention controls আবশ্যক। Third-party SDK/API data collection audit করতে হবে।
- User data delete করলে local DB, index, cache, sync queue ও provider-held data সম্পর্কে বাস্তব সীমা জানাতে হবে; unsupported delete promise নয়।
- Sensitive data AI/provider-এ পাঠানোর আগে meaningful consent; consent revoke করা যাবে।
- Backup encrypted হবে; restore drill করা হবে। Backup key হারানোর recovery/irrecoverability স্পষ্ট করতে হবে।

## 8. Offline, Sync & Data Integrity

- Internet না থাকলে ঘোষিত local feature কাজ করবে; offline capability UI-তে দেখাবে। Local pending data durable DB/outbox-এ থাকবে।
- Sync queue idempotent, ordered where required, bounded, observable; reconnect-এ exponential backoff ও jitter। Duplicate/replay ঠেকাতে stable operation IDs।
- Conflict resolution domain-specific; last-write-wins সর্বজনীন নিয়ম নয়। Sync status, retry, conflict ও user action পরিষ্কারভাবে দেখাবে।
- Local/server consistency, transaction boundary, backup compatibility, schema migration এবং crash recovery যাচাই করতে হবে। Financial/healthcare/business data থাকলে অতিরিক্ত domain validation ও audit প্রয়োজন।

## 9. Performance & Reliability Targets

- Target: startup <3s, common UI response <300ms, সাধারণ animation 60 FPS, crash-free sessions ≥99.9%, শূন্য পরিচিত memory leak, critical API <1s যেখানে বাস্তবসম্মত। এগুলো লক্ষ্য, নিশ্চয়তা নয়; release build ও বাস্তব নিম্ন-ক্ষমতার ডিভাইসে মাপতে হবে।
- Android low-end budget, battery, CPU, memory, network ও background limits মানতে হবে। Heavy work UI thread থেকে সরাতে হবে। Leak/profile test চালাতে হবে।
- App startup ও screen load-এ blocking network call নয়। Cache invalidation ও stale state দৃশ্যমান/সঠিক হতে হবে।
- Network retry exponential backoff + jitter; unsafe/non-idempotent request অন্ধভাবে retry নয়।
- Offline, timeout, partial provider failure ও process restart-এর graceful recovery test করতে হবে।

## 10. Documentation Management

Project root-এ `docs/` বা বর্তমান অনুমোদিত `Documents/` directory-তে অন্তত রাখবে: `DOCUMENT.md`, `PROJECT_STATUS.md`, `PHASE_TRACKER.md`, `CHANGELOG.md`, `DECISIONS.md`, `TECHNOLOGY_INVENTORY.md`, `LICENSE_REGISTRY.md`, `API_DOCUMENTATION.md`, `DATABASE_DOCUMENTATION.md`, `SECURITY_REPORT.md`, `TEST_REPORT.md`, `DEPLOYMENT_GUIDE.md` এবং `phases/phase-XX.md`। এক canonical directory বেছে duplicate truth রাখা যাবে না।

`DOCUMENT.md`-এ overview, vision, features, stack/version, architecture, modules, database, APIs, integrations, UI, security, progress, completed/pending, known issues, decisions, future work, dependencies ও licenses থাকবে। প্রতিটি phase শেষে history/version entry যোগ হবে; পুরোনো evidence মুছবে না।

প্রতি phase doc-এ objective, requirements, implementation, created/modified files, dependencies, decisions, tests/results, security review, known issues, remaining work থাকবে। `Mock`, `Partial`, `Experimental`, `Production-ready` অবস্থা আলাদা করে লিখবে। কোনো feature implemented না হলে Completed নয়। Documentation ভাষা বাংলা বা English; code comment English।

## 11. Code Comments & API Contracts

- Complex business logic, algorithms, AI orchestration, routing, transaction, security, permission, background/event, external integration, platform-specific বা performance-sensitive code-এ কারণ/ঝুঁকি ব্যাখ্যাকারী English comment লিখবে। obvious code পুনরাবৃত্তি নয়।
- `TODO`/`FIXME`/`HACK`-এ কারণ, প্রয়োজনীয় কাজ ও সম্ভব হলে issue/reference দিতে হবে।
- Public API/important function documented; API/event/schema changes versioned, compatibility reviewed, generated contract drift checked।
- Error response user-safe, actionable এবং request/correlation ID-যুক্ত হবে; secret/input echo নয়।

## 12. Dependency Management

নতুন dependency-র আগে license, maintenance/activity, security/advisories, platform/version compatibility, community, transitive dependencies ও alternatives যাচাই করে লিখতে হবে। Audit ও অনুমোদন ছাড়া install/approve নয়। Unnecessary package নিষিদ্ধ। Lockfile এবং license registry version control-এ।

Dependency upgrade নিয়মিত কিন্তু controlled; breaking/security update আলাদা review; checksum/source যাচাই। Vendor/SDK telemetry, native permission, update policy ও transitive license audit করতে হবে।

## 13. Git, GitHub & Release Safety

- Git বাধ্যতামূলক; `main` release-ready। Feature branch, pull request ও independent code review ছাড়া production/main merge নয়। Branch protection সম্ভব হলে বাধ্যতামূলক।
- Existing repository থাকলে সেটি inspect করে ব্যবহার করবে; replace/delete নয়। নতুন repository প্রয়োজন হলে নাম `mr-agentic-ai`, description, Apache-2.0, README, `.gitignore`; visibility private, কেবল Owner অনুমোদনের পর অন্য visibility।
- Commit convention: `feat:`, `fix:`, `refactor:`, `docs:`, `test:`, `build:`, `security:`, `chore:`; optional scope ব্যবহার করা যায়।
- Phase শেষে modified/untracked files, secrets, generated files, tests/build/docs, full relevant consistency এবং diff যাচাই করতে হবে। Phase successful হলে repository policy অনুযায়ী meaningful commit ও push; failed check থাকলে push নয়।
- Force push, branch/repository deletion, history rewrite, main reset, existing commit removal, destructive DB migration—Owner-এর explicit approval ছাড়া নয়।
- Semantic Versioning `MAJOR.MINOR.PATCH`; release tag, release note, migration note, SBOM/license inventory এবং rollback/recovery plan।
- Secret scanning commit ও CI-তে। `.env`, signing key, local DB, personal media, build artifact ও device identifier ignore/guard করতে হবে।

## 14. Validation & Testing

প্রতি phase শেষে পরিবর্তিত module-এর সাথে সম্পর্কিত validation বাধ্যতামূলক: syntax, formatting, lint, type check, dependency/license/vulnerability, unit, integration, API, DB/migration/transaction, UI, regression, security, build ও docs/contract consistency। পুরো repo consistency risk অনুযায়ী পরীক্ষা করবে; অপ্রাসঙ্গিক expensive check বাদ দিলে কারণ লিখবে।

Windows/Tauri/Rust/Python/TypeScript/React/Android build কেবল সংশ্লিষ্ট module/phase-এ প্রাসঙ্গিকভাবে চালাতে হবে। Android portrait/landscape, touch, lifecycle, permission, install/update/uninstall পরীক্ষা release-এর আগে; বাস্তব device checks না হলে `Not Run`। UI responsive, navigation, empty/loading/error, focus/accessibility state যাচাই।

প্রতিটি check-এর বাস্তব command/result/date/environment লিখবে। চালানো হয়নি = `Not Run`; flaky/blocked = সেই অবস্থা ও কারণ। Test না চালিয়ে Passed নয়। Release-build performance বাস্তব target device-এ মাপবে।

Severity: Critical (security breach/data loss) → release বন্ধ; High (core feature broken) → release বন্ধ; Medium → Owner disposition ছাড়া release নয়; Low → documented backlog/fix plan।

## 15. Status, Errors & Phase Flow

Status: `NOT STARTED`, `IN PROGRESS`, `BLOCKED`, `PARTIALLY COMPLETED`, `TESTING`, `COMPLETED`। সব required validation, docs, review ও phase exit gate সফল না হলে `COMPLETED` নয়। সর্বশেষ verified state `PROJECT_STATUS.md`-এ; tracker-এ evidence/link দিতে হবে। নতুন agent/session প্রথমে project instructions ও status/docs পড়বে, তারপর code inspect করবে।

Error flow: identify → root cause → impact → options → safe fix → regression check → docs. Failed test লুকানো বা উপেক্ষা নয়। Destructive remediation অনুমতি ছাড়া নয়।

Phase flow: inspect source → read docs/rules → verify previous phase → define scope/acceptance → plan → implement → test → security review → update docs → full relevant validation → diff/secret review → commit → PR/review → push → final report. পূর্ববর্তী phase gate না পেরোলে পরের phase শুরু নয়।

## 16. Backup, Database & Operations

- Development, test ও production data আলাদা; least-privilege DB access। Schema migration reversible/forward recovery পরিকল্পিত; destructive migration approval ছাড়া নয়।
- Backup schedule ও retention নির্ধারিত; backup encrypted; checksum/integrity পরীক্ষা; নিয়মিত restore drill। Backup সফলতা নয়, restore success-ই recovery evidence।
- Data integrity, append-only audit, sync failure recovery, migration compatibility ও corruption behavior test।
- Production maintenance: security/dependency review, crash/performance monitoring with privacy, DB health, backup restore drill, feedback/bug triage, API compatibility ও EOL policy। Telemetry consent মানতে হবে।
- Production incident-এর RCA ও preventive action তৈরি; affected users/data ও disclosure obligations অনুযায়ী Owner-কে দ্রুত জানাতে হবে।

## 17. Definition of Done

Feature “Done” হবে কেবল যখন code ও UI বাস্তবে কাজ করে, permission/privacy/security behavior আছে, relevant automated tests ও build pass, docs/contracts/status update, dependency/license entry complete, accessibility/error/offline states যাচাই, diff/secret review complete এবং acceptance criteria evidence-সহ পূরণ। Production-ready label-এর জন্য release-like environment/device validation আবশ্যক।

## 18. Final Phase Report Format

```text
MR_Agentic_Ai — Development Report
Phase Number / Name:
Completion Status:
1. Implemented Features (real/partial/mock clearly labeled)
2. Files Created
3. Files Modified
4. Dependencies and license audit
5. Tests and exact results (Passed / Failed / Not Run)
6. Build, lint, type-check and validation results
7. Security, privacy and accessibility review
8. Documentation updated
9. Git branch, commit, PR and push status
10. Known issues / risks / blockers
11. Next phase and exit gate
12. Owner decisions or approvals needed
```

## 19. Absolute Prohibitions

কখনো fake feature-কে real, mock-কে live, placeholder-কে complete, unrun test-কে passed বলা যাবে না। Secret commit/push, validation ছাড়া upload, docs ছাড়া গুরুত্বপূর্ণ feature, অপ্রয়োজনীয় code/dependency/architecture change, default unrestricted tool execution, silent data collection/provider fallback, user confirmation ছাড়া গুরুত্বপূর্ণ destructive action, অনুমতি ছাড়া destructive Git/DB operation—নিষিদ্ধ।

## 20. Final Principle

**Reusable components. Offline capability. Privacy and consent. Accessibility. Automated evidence. Data integrity. Verified dependencies. Maintainability. Security before automation. Quality over speed. Documentation over assumption. Never claim completion without evidence.**

## 21. Reference Apps Folder (`new app/`)

- Project workspace-এর root-এ `new app/` নামে একটি local-only folder থাকবে। এখানে Owner বা অনুমোদিত উৎস থেকে পাওয়া অন্য application-এর source code, sample project বা reference implementation রাখা যেতে পারে।
- `new app/` এবং এর ভেতরের সব file/folder Git-এ track বা GitHub-এ push করা যাবে না। Root `.gitignore`-এ `/new app/` ignore rule থাকতে হবে। আগে থেকে tracked হয়ে গেলে Owner-এর অনুমতি নিয়ে নিরাপদে untrack করতে হবে; শুধু ignore rule tracked file সরায় না।
- নতুন session/agent কাজ শুরুর সময় `new app/`-এর উপস্থিতি যাচাই করবে। Folder না থাকলে local workspace-এ তৈরি করবে; কোনো reference code নিজে থেকে download বা অন্যত্র পাঠাবে না।
- Reference code ব্যবহারের আগে source, provenance, license/permission, dependency ও security ঝুঁকি যাচাই করতে হবে। অজানা বা incompatible license-এর code কপি/কমিট করা যাবে না।
- Reference app-কে feature inspiration ও analysis-এর জন্য ব্যবহার করবে: UI behavior, workflow, module boundary, error/accessibility state এবং test approach বুঝে লিখিতভাবে তুলনা করবে। Project-এর নিজস্ব architecture, design tokens, security rules ও API contracts মেনে feature নতুনভাবে implement করবে।
- অন্য app-এর code সরাসরি copy/paste বা সামান্য rename করে নিজের implementation হিসেবে নেওয়া যাবে না। License স্পষ্টভাবে অনুমতি দিলে প্রয়োজনীয় সীমিত code গ্রহণ করা যেতে পারে; সেক্ষেত্রে attribution, license text, provenance ও সংশ্লিষ্ট dependency `LICENSE_REGISTRY.md`-এ রাখতে হবে।
- Reference code-এর secret, personal data, malware, unsafe command বা vulnerable dependency থাকলে execute/import করবে না; নিরাপদ static inspection-এ সীমাবদ্ধ থাকবে এবং Owner-কে জানাবে।
- `new app/` থেকে নেওয়া প্রতিটি feature-এর জন্য source reference, license review, পরিবর্তনের বিবরণ এবং project-side implementation record phase documentation/ADR-এ রাখতে হবে। Reference code নিজে কখনো release artifact বা GitHub upload-এর অংশ হবে না।

## 22. App Asset Folder (`assets/`)

- Project root-এর `assets/` হলো app-এ ব্যবহৃত asset-এর canonical location: `2d/avatars/`, `3d/models/`, `audio/voice/`, `audio/sfx/`, `images/`, `fonts/`, `licenses/`।
- প্রতিটি non-project-owned asset-এর source/provenance, creator, date, exact license/permission, attribution, modification ও platform use যাচাই করে `assets/licenses/` এবং `Documents/LICENSE_REGISTRY.md`-এ লিখতে হবে। License/redistribution unclear হলে asset app-এ ship বা GitHub-এ push নয়।
- `new app/`-এর screenshot, source, font, avatar/model বা audio অনুমোদন ছাড়া `assets/`-এ কপি নয়। User-provided media-এর ownership/consent যাচাই করতে হবে। Voice recording ব্যক্তিগত data; consent, access ও retention rule আলাদা।
- Asset size, resolution, compression, format, accessibility alt text, reduced-motion fallback, Android memory ও startup impact পরীক্ষা করতে হবে। Placeholder directory-কে ব্যবহৃত production asset বলা যাবে না।

## 23. Mandatory Step Reports

- প্রতিটি `Documents/step/step-XX-*.md` কাজের শেষে বাধ্যতামূলক report `Documents/report/step-XX-report.md`-এ লিখবে। Step partial বা blocked হলেও report আবশ্যক। Report ছাড়া কোনো step `COMPLETED` নয়।
- Report-এ status/date, scope, বাস্তব ফল, files, exact validation command ও result, Passed/Failed/Not Run, dependency/license/security/privacy review, blocker, Git state এবং next gate থাকবে।
- Report historical record; মুছে বা নীরবে rewrite নয়। সংশোধন হলে dated addendum বা transparent correction করবে।
- Step শেষে `PROJECT_STATUS.md` ও `PHASE_TRACKER.md`-এর current summary/report link evidence-এর সাথে মিলিয়ে update করতে হবে।

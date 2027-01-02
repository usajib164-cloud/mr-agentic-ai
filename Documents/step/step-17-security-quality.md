# Step 17 — Security, Privacy, Performance ও Release QA

**উদ্দেশ্য:** release candidate-এর end-to-end quality proof।

## কাজ

1. Secret scan, dependency/license/advisory scan, SBOM, API authz, input/path validation ও plugin isolation tests।
2. Install/update/uninstall, account/profile, offline, backup/restore, sync conflict, provider outage, permission revoke।
3. Desktop keyboard/responsive/accessibility; Android portrait/landscape/lifecycle/background/battery/device permission।
4. Release build-এ startup, screen response, memory, FPS, CPU/network/battery লক্ষ্য মাপা—target device report সহ।
5. Critical security breach/data loss/high core failure release blocker; Medium disposition Owner-এর; Low backlog-এ evidence।
6. Crash report/telemetry consent এবং data minimization যাচাই।

## Exit gate

সব required checks ফলাফলে নথিভুক্ত; critical/high issue নেই; restore drill pass; threat review ও Owner release decision প্রস্তুত। Unrun checks স্পষ্ট `Not Run`।


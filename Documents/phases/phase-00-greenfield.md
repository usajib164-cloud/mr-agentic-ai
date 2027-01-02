# Greenfield Phase 00 — Native App Foundation

- **Status:** IN PROGRESS. Windows WPF shell built successfully. Android Compose source created; Android build blocked by current environment.
- **Started:** 2026-12-28
- **Objective:** Start fresh Windows and Android native clients, matching the owner's local design references, with Settings as a separate page.

## Design reference reviewed

Read `new app/stitch_mr.agentic_ai_workspace/mr.agentic_ai_design_system.md` and inspected the Windows workspace, Windows Settings, Android workspace, and Android Settings screenshots. The native clients use the reference's graphite surfaces, violet accent, Bengali companion heading, desktop three-panel workspace, Android bottom navigation, and separate Settings page. The reference folder is local-only and remains ignored by Git.

## Implemented in this slice

- Windows native WPF client: workspace shell, sidebar, center companion preview state, right chat status panel, and separate Settings page with back navigation.
- Android native Kotlin/Compose client: Bengali workspace, bottom navigation, honest planned states, and separate full-screen Settings page with Android Back handling.
- Root README and Apache-2.0 license for the new greenfield app.
- No runtime permissions, provider keys, network calls, database, or real AI/device features.

## Files created or replaced

- `apps/windows/` — WPF project, XAML app shell, workspace/settings views, project-local NuGet configuration and README.
- `apps/android/` — Compose app source, manifest, Gradle build declarations, dependency review and README.
- Root `README.md`, `LICENSE`, and build-output ignore rules.
- `apps/workspace/` web-only preview was removed at the owner's request; it was created by this agent during the previous step.

## Dependency review

- Windows: .NET 8 WPF, no third-party application dependency.
- Android: AGP 8.13.2, Kotlin 2.3.0, Compose BOM 2026.03.01, Activity Compose 1.13.0. License basis and official version compatibility references are recorded in `apps/android/DEPENDENCIES.md`. Advisory scan remains not run, so these are declared but not marked security-approved. No package was downloaded or installed during this step.

## Validation results

- Windows build: PASSED using .NET SDK 8.0.428 with process-scoped `DOTNET_ROOT`, `MSBuildSDKsPath`, and project-local NuGet config. Output: `MR.Agentic AI.dll`, 0 warnings, 0 errors.
- Android build: NOT RUN / BLOCKED. Android SDK path exists but has no platform tools/platform directory in this environment; cached Gradle 8.14.4 also failed to start with `Failed to load native library 'native-platform.dll'`.
- Android wrapper generation: NOT RUN / BLOCKED by the same Gradle native library failure.
- UI visual check on device: NOT RUN. No emulator/device is available; earlier local browser preview was removed.
- Dependency vulnerability scan, UI instrumentation, accessibility and responsive device checks: NOT RUN.

## Git safety

The previous tracked source files remain absent and are not restored. The current `new app/` reference folder is untouched and ignored. Only the former agent-created `apps/workspace/` preview was removed. Old tracked deletions are not committed or pushed because Android validation and the overall phase exit gate are incomplete.

## Next steps

1. Make Android SDK/Gradle available and generate a Gradle wrapper, then build and validate the Android client.
2. Run dependency advisory/license scans and record outcomes.
3. Add shell-level automated navigation tests and inspect native screenshots at desktop, phone, and tablet sizes.
4. Add local profile/auth foundation before connecting AI providers, files, microphone, or device controls.

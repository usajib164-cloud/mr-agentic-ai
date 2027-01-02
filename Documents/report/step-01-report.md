# Step 01 Report — Workspace Baseline ও Safe Starting Point

- **Status:** COMPLETED
- **Date:** 2026-12-28
- **Step guide:** [`step-01-workspace-baseline.md`](../step/step-01-workspace-baseline.md)

## Scope

বর্তমান greenfield workspace, Git index/worktree, native client paths, asset/reference ignore rules এবং build prerequisites যাচাই করা হয়েছে। কোনো app feature বা dependency যোগ করা হয়নি।

## Verified baseline

- Branch `main`, tracking `origin/main`.
- Previous source restore করা হয়নি। Git index-এ **210 staged entries**, এর মধ্যে **198 staged deletions**; 12 tracked entry changed/replaced হয়েছে, যেমন fresh Android shell paths। Commit/push করা হয়নি।
- `apps/windows/`-এ WPF project; `apps/android/`-এ Kotlin/Compose source। Browser prototype `apps/workspace/` নেই।
- `new app/` root `.gitignore` দিয়ে ignored; `assets/README.md` ignored নয়। Asset folders-এ README আছে, production media/model/font/audio নেই।
- `.idea/` untracked; ownership নিশ্চিত নয়, তাই untouched রাখা হয়েছে।
- `dotnet`, Java, Rust/Cargo, Node ও pnpm PATH-এ আছে; Gradle ও adb PATH-এ নেই। Android SDK root আছে, কিন্তু `platforms/`, `platform-tools/`, `build-tools/` folder খালি। `apps/android/gradlew.bat` এবং wrapper properties অনুপস্থিত।
- WPF `.NET 8.0.428` build passed (0 warning/0 error; Phase 00 report)। Android Gradle 8.14.4 startup-এ `Failed to load native library 'native-platform.dll'`; APK build `Not Run/Blocked`।

## Validation

| Check | Result |
|---|---|
| `git status --short --branch` ও staged count | Passed — values above |
| `git diff --check` | Passed — no output |
| `git diff --cached --check` | Passed — no output |
| `git check-ignore -v -- 'new app/'` | Passed — root `.gitignore` match |
| `git check-ignore -- assets/README.md` | Passed — asset is not ignored |
| Windows build | Passed earlier; see `phases/phase-00-greenfield.md` |
| Android APK/device build | Not Run / Blocked — empty SDK directories, missing wrapper, Gradle native-library startup failure |

## Safety and dependencies

- No old source restored; no current workspace file deleted.
- No software/dependency installed; no provider credential, network integration or Android permission used.
- Git global ignore lookup prints a permission warning for the user's global config; repository-level ignore checks return the expected result.

## Gate decision

Step 01 baseline is documented and complete. Step 02 remains partial until Android build prerequisites work and both native shells pass their acceptance gates. No commit/push was made.

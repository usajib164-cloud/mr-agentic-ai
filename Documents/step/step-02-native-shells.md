# Step 02 — Native App Shell ও Separate Settings

**Status:** COMPLETED — report: `Documents/report/step-02-report.md`  
**উদ্দেশ্য:** Windows WPF এবং Android Compose-এ launchable native shell, reference-aligned workspace navigation এবং আলাদা Settings page স্থাপন করা।

## Entry condition

Step 01-এর workspace safety record সম্পন্ন। Reference হিসেবে `new app/stitch_mr.agentic_ai_workspace/` পড়তে হবে; সেই folder GitHub-এ যাবে না।

## কাজ

1. Windows `.NET 8 WPF`, Android `Kotlin + Jetpack Compose`; UI-তে CDN বা mandatory paid SDK নয়।
2. `new app` reference-এর graphite/dark surfaces, restrained violet accent, Bengali workspace heading এবং typography hierarchy native token-এ রূপান্তর করো।
3. Desktop: sidebar, center workspace/preview, right chat panel। Android: compact top bar, workspace content, bottom navigation।
4. Settings button থেকে separate full content page/route খুলবে; Back/Escape/system Back workspace-এ ফেরাবে। Modal-only settings নয়।
5. Chat, agent, avatar, device controls-এ বাস্তব implementation না থাকলে `Planned`/`Not connected`; fake online, fake task, demo answer নয়।
6. Focus, screen-reader name, text scaling, reduced motion, orientation ও narrow-window behavior রাখো।
7. UI screen ও navigation test; Windows build; Android APK build; বাস্তব device/emulator-এ screenshot review।

## Exit gate

দুই client clean checkout থেকে build; navigation ও আলাদা Settings test pass; phone/tablet/desktop layout review; build outputs ignore; feature status honest। Device check অনুপস্থিত হলে step complete নয়।

## বর্তমান প্রমাণ/বাকি

`apps/windows/` WPF build পাস। `apps/android/` Compose source আছে, APK build blocked: Gradle `native-platform.dll` এবং local SDK/platform tools সমস্যা। Android wrapper ও device verification বাকি।


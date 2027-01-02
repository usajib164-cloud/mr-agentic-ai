# MR.Agentic AI

Open-source AI companion app for Windows and Android.

The project is being rebuilt as native clients. The Windows client uses WPF and the Android client uses Kotlin with Jetpack Compose. The first slice focuses on the workspace shell and a separate Settings page; AI, memory, agents, voice, device control, and synchronization are not connected yet.

## Current build state

- Windows: native WPF shell; local build succeeds with .NET SDK 8.0.428.
- Android: native Compose shell source is in progress. Android SDK platform tools are not available in the current workspace environment, so APK build is not verified.
- No provider credentials, device permissions, or network services are used by these shells.

See [Documents/PRODUCT_ROADMAP.md](Documents/PRODUCT_ROADMAP.md), [Documents/RULES.md](Documents/RULES.md), and [Documents/PROJECT_STATUS.md](Documents/PROJECT_STATUS.md).

## Windows

Open `apps/windows/MrAgenticAi.Windows.csproj` in Visual Studio or run it with a .NET 8 Windows SDK installation.

## Android

Open `apps/android/` in Android Studio with Android SDK Platform 36 and JDK 17 installed. The Compose screen source and Gradle build declarations are present; the current environment cannot produce or verify an APK yet.

## License

Apache-2.0. See [LICENSE](LICENSE).

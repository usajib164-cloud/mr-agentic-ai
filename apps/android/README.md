# Android Client

Native Android application source using Kotlin and Jetpack Compose. The first screen follows the local Android reference with a compact header, Bengali workspace heading, companion preview, and bottom navigation. Settings opens as its own full-screen page; Android Back returns to the workspace.

The current shell requests no runtime permissions and has no AI, storage, voice, pairing, or device-control implementation.

Android build prerequisites: Android SDK Platform 36, JDK 17, and a working Gradle 8.14.4 distribution. The project pins AGP 8.13.2, Kotlin 2.3.0, Compose BOM 2026.03.01, and Activity Compose 1.13.0. This workspace could not generate or run the Gradle wrapper because Gradle failed to load `native-platform.dll`; no APK build is claimed.

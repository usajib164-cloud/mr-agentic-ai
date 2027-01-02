# Step 18 — Packaging, Deployment ও Release

**উদ্দেশ্য:** Windows installer ও Android APK/AAB নিরাপদে build, sign ও বিতরণ।

## কাজ

1. Reproducible build input, version `MAJOR.MINOR.PATCH`, changelog, signed artifact strategy।
2. Windows installer/update, file association, data migration, uninstall-data policy।
3. Android APK install/sideload first; release signing key secure storage; debug key never release; Play upload optional and requires explicit authorization।
4. Build provenance/SBOM/license notices, checksums, upgrade/rollback, migration backup।
5. Release channel, supported OS/device matrix, user-facing known issue/privacy/security notes।
6. Public GitHub release/publishing or external store upload-এর আগে Owner authorization ও final action review।

## Exit gate

Clean machine/device install-update-launch-uninstall, signature, migration/rollback, backup restore ও release notes validated; no secrets in artifacts।


# Step 05 — Local Profile, App Lock ও Secret Storage

**উদ্দেশ্য:** AI key বা personal data যোগের আগে identity ও local security boundary।

## কাজ

1. Single-device local profile/first-run flow; profile delete ও recovery limits স্পষ্ট।
2. App lock PIN/biometric policy; salted, slow password hash; throttling/lockout; plaintext PIN নয়।
3. Windows Credential Manager/DPAPI এবং Android Keystore adapter evaluate/audit; dev env secret আলাদা।
4. Secrets source code, UI process, URL, logs, crash dumps বা telemetry-তে যাবে না।
5. Data-at-rest, backup key, restore/irrecoverability, key rotation ও secure deletion threat review।
6. Authentication/authorization server-side/use-case boundary-তে; UI state একা unlock authority নয়।

## Exit gate

PIN brute-force/lockout, restart persistence, unauthorized access, secret redaction, backup/restore ও deletion tests pass; dependency/license/security audit নথিভুক্ত।


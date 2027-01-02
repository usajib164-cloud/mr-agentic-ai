# Step 10 — Android Permissions ও Secure Pairing

**উদ্দেশ্য:** Android capability ব্যবহার ও Windows pairing-এ explicit consent।

## কাজ

1. Android runtime permission শুধুমাত্র feature ব্যবহারের সময়; explanation, denial, revoke ও settings recovery UI।
2. Device identity/private key Android Keystore-এ; QR bootstrap-এ short-lived, one-time secret; secret QR-এ সীমিত সময়।
3. LAN listener default-off; TLS peer identity validation; replay, expiry, rate limit, revoke, device rename/remove।
4. Notification read/reply, files/share intents—প্রতিটি capability পৃথক ও minimal scope।
5. Pairing UI-তে Windows device identity, requested scope, expiry ও revoke status।
6. Cleartext, wildcard trust, token-in-URL বা silent background access নিষিদ্ধ।

## Exit gate

Real Windows↔Android pairing e2e; expired/wrong/replayed/revoked device reject; TLS negative tests; runtime permission deny/revoke; Android lifecycle tests pass।


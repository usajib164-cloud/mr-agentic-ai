# Step 11 — Offline Queue ও Cross-device Sync

**উদ্দেশ্য:** offline data integrity বজায় রেখে paired devices-এর sync।

## কাজ

1. Durable outbox, stable operation ID, idempotent delivery, ordering/causal constraints।
2. Retry exponential backoff+jitter, bounded queue, cancellation, dead-letter inspection ও manual retry।
3. Domain-specific conflicts; last-write-wins default নয়। Conflict preview ও resolution user-facing।
4. End-to-end encryption architecture ও key agreement review; relay/self-hosted topology optional, mandatory SaaS নয়।
5. Sync state, last-success, pending count, remote deletion, device revoke ও offline behavior UI।
6. Crash/restart/network-switch/duplicate/out-of-order/partial sync tests।

## Exit gate

No data loss/duplicate under retry; conflict cases deterministic; revoked device sync blocked; encrypted transport/data flow verified; restore/reconciliation tests pass।


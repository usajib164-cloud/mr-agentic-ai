# Step 09 — Windows Capability Tools

**উদ্দেশ্য:** অনুমোদিত Windows কাজগুলো সীমিত OS adapter দিয়ে করানো।

## কাজ

1. প্রথমে low-risk tools: allowlisted app discover/launch, user-picked folder read/list।
2. Windows API/PowerShell execution পৃথক adapter ও capability policy-তে; arbitrary shell off।
3. File write/move/delete বা settings change আগে exact target/impact preview ও approval।
4. Path canonicalization, symlink/reparse point, traversal, race, elevation ও process injection threat test।
5. Tool result sensitive content minimize/redact করে; AI context-এ পাঠানোর আগে consent boundary।
6. Emergency stop ও audit test বাস্তব process/action-এ।

## Exit gate

Least-privilege, allowlist, denied path, cancellation, restart, audit ও destructive-confirm tests pass; no admin privilege by default।


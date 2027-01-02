# Step 15 — Plugin System ও Multi-agent Workflow

**উদ্দেশ্য:** extensibility যোগ করা কিন্তু core permissions bypass না করা।

## কাজ

1. Plugin manifest, signed/provenance metadata, version compatibility, capability declaration।
2. Out-of-process sandbox, resource quotas, network/filesystem deny-by-default; install/enable/uninstall review।
3. Agent delegation bounded DAG/task graph, per-agent capability, shared approval propagation, loop/time/token budgets।
4. Plugin update signature/rollback এবং dependency/license inventory; marketplace public হলে separate risk/owner review।
5. Untrusted plugin output schema validate এবং prompt-injection resistant।

## Exit gate

Sandbox escape/permission widening, malicious manifest, timeout, revoke, version mismatch এবং workflow replay tests pass।


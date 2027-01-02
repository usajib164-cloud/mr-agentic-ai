# Step 07 — Agent Runtime, Tools ও Approval Policy

**উদ্দেশ্য:** agent action-কে inspectable, bounded ও user-authorized করা।

## কাজ

1. Task state machine: proposed → awaiting approval → running → completed/failed/cancelled।
2. Model output typed tool request; policy engine scope, identity, risk ও context যাচাই করবে।
3. Default-deny tool registry; per-tool capability, input/output schema, path/resource boundary, timeout ও quota।
4. High-impact action-এ preview, impact summary, one-shot approval; permanent permission আলাদা explicit setting।
5. Cancellation, emergency stop, worker interruption, event log ও append-only audit।
6. Untrusted web/file/model output কখনো policy/permission পরিবর্তন করতে পারবে না। Arbitrary shell default-এ বন্ধ।

## Exit gate

Allow/deny/approval timeout/revoke/cancel/replay/loop budget/security tests pass; worker সত্যিই থামে; audit trace ও user confirmation স্পষ্ট।


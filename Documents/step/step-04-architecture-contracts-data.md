# Step 04 — Architecture, Contracts ও Local Data Foundation

**Status:** COMPLETED — report: `Documents/report/step-04-report.md`
**উদ্দেশ্য:** feature implementation-এর আগে modular boundaries ও stable contracts করা।

## কাজ

1. Modular monolith module map: identity, chat/providers, agents/tools, memory, devices/sync, voice/persona, audit।
2. Domain/use-case/repository/platform-adapter boundaries; UI সরাসরি DB/provider/OS capability নয়।
3. Windows WPF ও Android Compose client-এর local-service boundary এবং future self-hosted boundary লিখো।
4. Typed API/event schema, error envelope, correlation ID, pagination, cancellation, idempotency ও version strategy নির্ধারণ।
5. Local database বাছাইয়ের আগে workload, encryption, FTS, migration, backup/restore spike; schema migration review।
6. Data flow/threat model এবং provider/device trust boundary চিত্রিত করো।
7. নতুন dependency candidate license, activity, advisory, platform fit audit না হওয়া পর্যন্ত install নয়।

## Exit gate

ADR approved, contract examples, module dependency direction, schema lifecycle এবং threat model review সম্পন্ন; কোনো circular dependency নেই।


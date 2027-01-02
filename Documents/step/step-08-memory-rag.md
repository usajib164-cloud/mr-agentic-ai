# Step 08 — Personal Memory ও RAG

**উদ্দেশ্য:** user-controlled local knowledge ও cited retrieval।

## কাজ

1. User-created notes first; file ingestion পরে, user-selected file/folder scope-এ।
2. File type/size/decompression limits, malware-safe parsing, sandbox, provenance ও content hash।
3. Local FTS baseline; embedding/vector adapter কেবল benchmark ও dependency audit-এর পর।
4. Retrieval current profile/permission boundary-তে filter; source citation, date, document title দেখাও।
5. Memory create/edit/pin/forget/export/clear/retention controls; AI write আলাদা consent।
6. Prompt injection in documents/data treated as untrusted content।

## Exit gate

Citation correctness, permission filtering, delete propagation (DB/index/cache), malformed/large file, backup/restore এবং export tests pass।


# Step 06 — Provider Adapters ও Bilingual AI Chat

**উদ্দেশ্য:** provider-independent, user-directed chat; প্রথম working AI vertical slice।

## কাজ

1. `LLMProvider` interface: model capability, streaming, cancellation, timeout, usage, typed error, health।
2. Local/self-hosted adapter contract প্রথম থেকেই; runtime আলাদা feasibility step ও hardware gate ছাড়া বাধ্যতামূলক install নয়।
3. API key secure store থেকে backend/service boundary-তে; client-side hardcode নয়।
4. Provider/model user বেছে নেবে; custom model ID; fallback বা routing পরিবর্তন হলে আগে দৃশ্যমান consent।
5. Bengali ও English text, code-switch, long response, markdown, retry, offline, provider-down, cancel UI।
6. Chat persistence ও retention UI; sensitive context পাঠানোর আগে scope/consent; prompt injection baseline।
7. Companion persona controls: fictional identity, tone, boundaries, memory consent, disable/reset।

## Exit gate

এক real provider opt-in smoke + adapter contract tests; streaming/cancel/error/provider switch; secret redaction; multilingual quality sample report; user-visible provider/model/source status।


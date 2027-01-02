# Step 12 — Voice Assistant

**উদ্দেশ্য:** consent-based, interruptible Bengali/English voice conversation।

## কাজ

1. Push-to-talk first; wake word hands-free পরে আলাদা threat, battery ও consent gate-এ।
2. STT, LLM streaming, TTS আলাদা adapters; user-selectable provider/locale/voice।
3. Mic indicator, recording state, stop button, barge-in, lock-screen/background policy; record-by-default নয়।
4. Bengali/English sample set consent/provenance সহ; WER/quality, latency, noise ও device benchmark।
5. Hosted voice service-এ audio/text retention disclosure; sensitive audio third party-তে পাঠানোর আগে consent।
6. Offline/degraded state, Bluetooth route, interruption ও permission revoke tests।

## Exit gate

Target devices-এ quality/latency report; mic lifecycle/accessibility; barge-in/cancel; privacy/retention review ও dependency/service terms recorded।


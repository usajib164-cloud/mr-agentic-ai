# Step 16 — Localization, Accessibility ও Adaptive Layouts

**উদ্দেশ্য:** সকল screen-এ Bengali/English ব্যবহার ও accessible Windows/Android interaction।

## কাজ

1. UI strings resource catalog-এ; বাংলা (bn), English (en); Arabic/Hindi পরে একই policy-তে যোগ হবে।
2. Locale switch-এর পর screen/state refresh; date/time/number locale formatting; font fallback ও Bengali line-height।
3. RTL readiness: directional icon, nav order, gestures, text alignment, layout mirroring।
4. Keyboard tab order/shortcuts/focus, Android back, screen reader semantics, contrast, 48dp touch, scalable text, reduced motion।
5. Long strings, landscape, compact phone, tablet, resizable desktop, high DPI review।

## Exit gate

Automated semantics checks plus manual TalkBack/Windows screen-reader walkthrough; bn/en/RTL layouts reviewed; no status conveyed by color alone।


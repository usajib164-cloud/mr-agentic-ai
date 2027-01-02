# Step 13 — 2D Virtual Companion

**উদ্দেশ্য:** lightweight 2D states-এ companion presence যোগ, app interaction বাধাগ্রস্ত না করে।

## কাজ

1. Idle/listening/thinking/speaking/error states explicit; backend সত্যি state না দিলে animation state বানিয়ে দেখাবে না।
2. Static reduced-motion fallback, screen reader text alternative, battery/thermal limit।
3. Asset হবে project-created বা লিখিতভাবে compatible license-যুক্ত; provenance, author/source, license, modifications `assets/licenses/`-এ।
4. Responsive crop, transparency, theme contrast এবং Android memory budget পরীক্ষা।
5. Persona fictional AI—avatar-কে real human identity বা guaranteed emotion হিসেবে উপস্থাপন নয়।

## Exit gate

Windows/Android assets attribution verified; low-end performance, reduced motion, accessibility ও asset license scan pass।


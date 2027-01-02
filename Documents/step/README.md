# MR_Agentic_Ai — Step-by-step Build Guide

এই folder-এ app তৈরির কাজ শুরু থেকে release ও maintenance পর্যন্ত আলাদা, ক্রমানুসারী step রাখা হয়েছে। প্রতিটি step আলাদা কাজ, entry condition এবং exit gate নির্ধারণ করে। কোনো step gate পূরণ না হলে তার ওপর নির্ভরশীল পরের step শুরু হবে না।

## Roadmap index

| Step | কাজ | বর্তমান অবস্থা |
|---|---|---|
| 01 | Workspace baseline ও safe starting point | COMPLETED |
| 02 | Native Windows/Android shell ও আলাদা Settings page | COMPLETED — Windows build PASS, Android APK 11.8 MB, navigation + Settings verified |
| 03 | MVP product behavior ও companion boundaries | COMPLETED — 7 journeys, companion safety rules, screen states, data matrix, non-goals documented |
| 04 | Architecture, contracts ও local data foundation | COMPLETED — SQLite repo, DI, services, ViewModels, design tokens, Windows build PASS |
| 05 | Local profile, app lock ও secret storage | NOT STARTED |
| 06 | Provider adapters ও bilingual chat | NOT STARTED |
| 07 | Agent runtime, tools ও approval policy | NOT STARTED |
| 08 | Personal memory ও RAG | NOT STARTED |
| 09 | Windows capability tools | NOT STARTED |
| 10 | Android permissions ও device pairing | NOT STARTED |
| 11 | Offline queue ও cross-device sync | NOT STARTED |
| 12 | Voice assistant | NOT STARTED |
| 13 | 2D companion | NOT STARTED |
| 14 | Optional 3D companion | NOT STARTED |
| 15 | Plugin system ও multi-agent workflow | NOT STARTED |
| 16 | Localization, accessibility ও adaptive layouts | NOT STARTED |
| 17 | Security, privacy, performance ও release QA | NOT STARTED |
| 18 | Packaging, deployment ও release | NOT STARTED |
| 19 | Maintenance, incident response ও end-of-life | NOT STARTED |

## Rules for using the steps

- নতুন session/agent আগে `Documents/RULES.md`, `Documents/PROJECT_STATUS.md`, এই index এবং **শুধু বর্তমান step-এর** file পড়বে।
- প্রতিটি step-এর scope ছোট রাখবে; পরের step-এর কাজ আগেভাগে টেনে আনবে না।
- প্রতিটি step শেষে `Documents/report/step-XX-report.md` বাধ্যতামূলক; partial/blocked step-এর report-ও লিখবে। Report না থাকলে step complete নয়।
- প্রতিটি step file-এ acceptance gate ও failure handling আছে। Gate-এর evidence `Documents/PROJECT_STATUS.md`, `Documents/PHASE_TRACKER.md` ও সংশ্লিষ্ট phase report-এ লিখতে হবে।
- সাধারণ implementation সিদ্ধান্ত step-এ নির্ধারিত default অনুযায়ী নেওয়া হবে, যাতে একই বিষয় বারবার জিজ্ঞাসা করতে না হয়। Security boundary, privacy/permission expansion, destructive data/Git action, নতুন external service, অর্থব্যয়, public publishing বা Global Rules conflict হলে থেমে Owner-কে জানাতে হবে।
- Step সম্পন্নের আগে বাস্তব test/build result লিখবে। Android device/SDK বা external provider অনুপস্থিত হলে `BLOCKED`/`NOT RUN`, কখনো `PASSED` নয়।
- Dependency install-এর আগে license/security/maintenance/platform audit ও decision record আবশ্যক।

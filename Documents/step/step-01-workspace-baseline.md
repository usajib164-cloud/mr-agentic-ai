# Step 01 — Workspace Baseline ও Safe Starting Point

**Status:** COMPLETED — report: `Documents/report/step-01-report.md`  
**উদ্দেশ্য:** বর্তমান working tree-কে নিরাপদ, যাচাইযোগ্য starting point হিসেবে নথিভুক্ত করা। এই step-এ পুরো product plan লিখবে না এবং বড় feature implement করবে না।

## Entry condition

- Owner নতুন greenfield app শুরু করতে বলেছেন; আগের source restore করা যাবে না।
- `new app/`-এর UI references local-only; `assets/` নতুন তৈরি হয়েছে।
- Previous tracked source deletions stage হয়েছে; নতুন native source একই path-এ থাকলে Git replacement হিসেবে দেখায়। কোনো commit/push এখনো নয়।

## কাজ

1. প্রথমে `Documents/RULES.md` ও `Documents/PROJECT_STATUS.md` পড়ে বর্তমান সত্যতা নিশ্চিত করো।
2. `git status --short --branch`, staged diff, ignored paths ও `new app/` content দেখো। কোনো পুরোনো source restore বা নতুন/current file delete করবে না।
3. Windows WPF app path `apps/windows/`; Android Compose path `apps/android/`; browser-only prototype থাকবে না।
4. `new app/` উপেক্ষিত আছে এবং `assets/` source asset-এর জন্য unignored আছে—এগুলো পরীক্ষা করো।
5. Windows/Android build tools, SDK, emulator ও device availability লিখে রাখো। Machine configuration install/change করবে না।
6. বর্তমান workspace-এ যেসব source file বাস্তবে আছে তার তালিকা ও missing prerequisites নথিভুক্ত করো।

## এই step-এর বাইরে

Provider/API key, app lock, permissions, database, AI, pairing, voice বা tool execution implement করবে না। Project-এর সব feature-এর বিস্তারিত design এই step-এ লিখবে না; পরের step file-গুলোতে নিজস্ব scope আছে।

## Exit gate

- Current branch/index/worktree এবং staged deletion count report-এ মেলে।
- `new app/` ignored, `assets/` unignored, current source paths অক্ষত।
- Windows/Android tooling availability এবং blockers evidence-সহ নথিভুক্ত।
- `PROJECT_STATUS.md` ও phase report পরস্পর সামঞ্জস্যপূর্ণ।
- `Documents/report/step-01-report.md` আছে এবং validation/blocker evidence লিখেছে।

## Blocker handling

Git index write denied হলে permission bypass করবে না; Owner-কে জানাবে। Android SDK/Gradle unavailable হলে Windows কাজ চালিয়ে যাবে, Android gate `BLOCKED` রাখবে।

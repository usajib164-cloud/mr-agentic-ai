# Project Assets

এই folder-এ MR.Agentic AI app-এ সত্যিই ব্যবহৃত এবং license/provenance যাচাইকৃত visual, audio, font ও model asset রাখা হবে। Reference-only design ও sample `new app/`-এ থাকবে; তা app asset হিসেবে কপি হবে না।

## Folders

- `2d/avatars/` — 2D avatar source, sprite, state illustration ও export.
- `3d/models/` — 3D model, texture, rig, animation ও source file.
- `audio/voice/` — consented voice sample, STT/TTS test material এবং licensed voice asset.
- `audio/sfx/` — app sound effect; audio provenance আবশ্যক.
- `images/` — app UI-তে ব্যবহৃত raster/vector image.
- `fonts/` — shipped font file কেবল redistribution license মেনে.
- `licenses/` — asset-এর license, attribution, source ও permission record.

প্রতিটি asset record-এ ID/name, path, author/owner, source/creation method, acquisition date, exact license/permission, attribution, modification, intended platform/use, redistribution right ও reviewer/date থাকবে। Details `Documents/LICENSE_REGISTRY.md`-এও রাখো।

License বা provenance review অসম্পূর্ণ হলে asset app-এ ship বা GitHub-এ push নয়। User-provided asset-এর ownership অনুমান নয়। App-এর নিজস্ব media এখানে থাকবে; `new app/`-এর reference asset এখানে যাবে না। বর্তমানে কোনো production media যোগ করা হয়নি।

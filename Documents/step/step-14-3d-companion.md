# Step 14 — Optional 3D Companion

**উদ্দেশ্য:** hardware ও performance প্রমাণ থাকলে 3D avatar যোগ। 2D fallback সবসময় থাকবে।

## কাজ

1. Renderer/format shortlist, license and security audit, Android GPU/RAM/thermal spike।
2. No proprietary cloud/render service; offline-capable asset load; bounded texture/mesh/animation।
3. Model, texture, rig, animation ও source project `assets/3d/`-এ provenance সহ।
4. Low-end Android, integrated-GPU Windows, suspend/resume, orientation ও battery profile।
5. Reduced-motion/static mode এবং 2D fallback; app startup-এ বড় model blocking load নয়।

## Exit gate

Minimum target hardware budget measured and approved; license/provenance complete; crash/memory/thermal/FPS checks pass। Gate না পেলে 3D বাদ থাকবে।


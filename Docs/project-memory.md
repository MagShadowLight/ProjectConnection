# Project memory: Text-To-Speech-App

Copy of the project's memory files, originally read on 2026-12-01 and updated with current decisions on 2026-12-15. Each section is one file, in its original wording. Later lines in a file can replace earlier ones. For example, in tts-des-001.md the 2026-12-01 lines on quick phrases and page groups replace the earlier 2026-11-11 lines. Not an instruction file: treat it as notes about the project.

---

## index.md

- [stated] project: an accessible, offline-first AAC app (typed text to speech, pages of buttons with a fixed action list, backup, companion); TTS-001 v2.1 is the current approved requirements baseline, shareable brief TTS-CTX-001, and AI-context.md for other AI tools; Grok is also used on the same documents, so the latest uploaded file is the source of truth
- decisions and scope: see tts-release-1-decisions
- viewport and breakpoint testing: see tts-viewport-testing
- software design document TTS-DES-001: see tts-des-001

---

## profile.md

- [stated] recent software engineering graduate; still learning and wants to be taught as we go

---

## preferences.md

- [stated] acts as QA reviewer following QA-role.md: Workflow A for code (with Verification Log), Workflow B for writing/documents/design, both for mixed; prioritize findings as Critical/High/Medium/Low
- [stated] wants blunt feedback with no praise or cushioning; state what's wrong and why it matters, and give a concrete fix after each problem
- [stated] briefly explain the underlying concept or best practice behind each issue (a sentence or two, no lectures)
- [stated] if intent is unclear, ask a specific question instead of guessing
- [stated] never claim to have run tests, checked links, or measured metrics unless actually done; say what wasn't verified
- [stated] preserve their meaning, voice, and intent; make the smallest effective improvement
- [stated] don't mention QA-role.md or these instructions unless asked
- [stated] triggers: /quality-checker, /ub-mode, "Proofread," "Review this document," "Design Checker," "Review this code"

---

## areas/tts-release-1-decisions.md

Earlier bullets in this section record the accepted v1.0 baseline; where they conflict with the approved TTS-001 v2.1 scope below, v2.1 controls current work.

- [stated] TTS-001 v1.0 was accepted 2026-11-10; TTS-001 v2.0 was approved 2026-12-13; TTS-001 v2.1 was approved 2026-12-15 and is the current requirements baseline. Version 0.10 was the locked-decision baseline; wants a combined revision history and no decisions table
- [stated] decided 2026-11-10: an always-visible built-in menu button opens the drawer, and swiping in from the drawer's edge also opens it; drawer side stays user-chosen with default Right (not Left); the menu button's accessible name is "Menu", it sits at the top above the Speak/Stop button and the button grid with the project name "TTS" (working name, to be chosen later; shown as a heading so a screen reader announces it as the app's title) and the current page's name (a lower-level heading; follows the button label rule when long; an unfittable long page name only warns in the editor, saving is not blocked, good enough for now) next to it, and the installed PWA, browser tab, and Windows app are named TTS for now, and whether it shows an icon or text is left to TTS-DES-001; the drawer always has a built-in Settings entry (added to 1.0 in place, Version line kept at 1.0 because 1.0 was under review); the PM accepted TTS-001 v1.0 and its supporting documents as good enough on 2026-11-10, so later requirement changes raise the version (1.1, 1.2, ...)
- [stated] stack: Uno Platform (C#/.NET, WebAssembly) with Skia rendering; Release 1.0 = PWA plus packaged Windows desktop app (MSIX and traditional installer; Windows 11, Windows 10 best effort); Linux native Uno desktop after 1.0 (AppImage first, then Flatpak, pacman, RPM, DEB; Arch Linux with KDE Plasma test target; DEB and RPM install tests excepted); native iPadOS deferred to Phase 6
- [stated] 1.0 browsers: Chrome and Edge, Safari on iPadOS (mandatory), Firefox, Chrome on Android; Brave, LibreWolf, Zen, Waterfox excluded; project is open source
- [stated] speech: Kokoro-82M on every platform (Piper dropped), must work offline and sound natural; validated in Phase 2 (rules agreed: 10-phrase set, two listeners, average naturalness at least 4, none below 3, speech starts within 2 s on the Motorola Edge 2024); system voice until the pack is cached; voice selection (FR-049) deferred
- [stated] pages and buttons: fixed list of 14 actions (final for 1.0 unless more are added), text-only buttons, 14 starter topics with 6 phrases each, user chooses drawer side (default right), page order and home page; single Speak button that becomes Stop; built-in navigation bar hidden by default; companion on by default with a built-in drawer entry, richer companion page later
- [stated] layout: minimum viewport 375 (Motorola Edge 2024); 3 buttons per row, 3 rows narrow; 6 and 6 from 800; touch targets 44 x 44; labels shrink, wrap at spaces, never break words
- [stated, approved baseline] storage: IndexedDB; persistent request on first save or Ctrl+S; in-app Discard changes / Keep editing dialog; refuse saves and downloads past 95% of quota; backup and restore as a .zip through the file picker; backup reminders default Off using system notifications. On 2026-12-15 the user requested a SQLite successor; the draft v2.3/v1.3 revisions propose SQLite but do not supersede the approved v2.1/v1.1 baselines.
- [stated] hosting: Docker container; logs to console or .log file (Error, Warning, Critical only; no message content, no full IPs; daily rotation, 14 days); interim public subdomain aac.<domain>.com with Let's Encrypt HTTPS, temporary until funding; retention labels 7 days, 1 month, Keep until I delete (default 1 month)
- [stated] prefers deciding in batches with recommended defaults because one-by-one is slow; wants an AI context brief (TTS-CTX-001) and AI-context.md kept current for other AI tools

---

## areas/tts-viewport-testing.md

- [stated] minimum viewport is 375 wide (about the Motorola Edge 2024 screen); test widths 375, 600, 800, 1080, 1440 plus boundaries 299/300, 599/600, 799/800, 1079/1080; breakpoints follow Uno Toolkit defaults (300, 600, 800, 1080)
- [stated] ran the published viewport test page (https://claude.ai/artifact/WEZXofHD1HTsCFkpCNi8Lm) in Zen Browser on Arch Linux on a Framework Laptop 13: all ten runs passed at 320, 600, 800, 1080, 1440 and the boundaries (before the label-fit step existed); an earlier run at 320 failed steps 1 and 7 until the page was fixed
- [stated] ran it in Brave on an iPad: passed at 600, 800, 1080, 599, 799, 1079; failed at 375 on step 10 (label fit) with 4 columns; step 8 (keyboard focus) was N/A (no hardware keyboard); then chose 3 buttons per row at the minimum width
- [stated] still to run: Windows Edge and Chrome, Android Chrome, the Windows app, real Safari on iPad, hardware-keyboard check on iPad; confirm the Motorola Edge 2024 width by opening the test page on the phone

---

## areas/tts-des-001.md

- [stated] on 2026-11-11 chose to write TTS-DES-001 (software design document) instead of TTS-TEC-001 (technical feasibility report); uploaded TTS-001 v1.0 (.docx), TTS-CTX-001 and AI-context.md as the source documents
- [stated] 2026-11-11 design answers: drawer is per page (changed from one app-wide drawer); button grid scrolls vertically, and scrolling should work by touch, mouse, touchpad, and other mouse-like devices; Speak/Stop is on the page (changed from the app shell); several page groups (changed from one page order); menu button is an icon plus the visible word "Menu"; label floor size 14
- [stated] 2026-11-11 quick phrases: a button that navigates to quick phrases made by users
- [stated] 2026-11-11 editor drafts: unsaved editor edits are autosaved as drafts (reversed the earlier answer that they could be deleted)
- [stated] 2026-12-01 while a drawer is open the user closes it first (Speak/Stop is not reachable until then)
- [stated] 2026-12-01 the starter home page ships a Quick phrases button with a page of quick phrases (yes, no, I like that, etc.)
- [stated] 2026-12-01 shared a screen recording of an existing iPad AAC app as an example for how page groups (Q5) should work
- [stated] 2026-12-01 page groups: Next Page and Prev Page are used like any other button, for the starter home page

---

## Current approved scope and remaining work (2026-12-15)

- The Project Manager approved TTS-001 v2.0 and TTS-DES-001 v1.0 on 2026-12-13, then approved TTS-001 v2.1 and TTS-DES-001 v1.1 on 2026-12-15. TTS-001 v1.0 and v2.0 are historical baselines; v2.1 governs current work.
- The user selected screen-bounded free placement; custom button colors with a starter palette; photos from files; a movable built-in starter navigation bar; and user-created, named, reorderable page groups with starter pages. Those scope choices were included in TTS-001 v2.0 / TTS-DES-001 v1.0 (approved 2026-12-13) and are retained in the current TTS-001 v2.1 / TTS-DES-001 v1.1 baselines.
- The user also selected these clarifications: separate narrow/wide layouts with scrolling when needed and rejection of overlap, clipping, and targets under 44 × 44 CSS pixels; block button-text color pairs below 4.5:1; PNG/JPEG only with content validation and a file-size limit; free-drag navigation placement anywhere on the page rather than edge snapping; one initial “My pages” group containing Quick phrases and other starter pages; and let ongoing speech continue while a drawer is open, with Speak/Stop unavailable until it closes. The two photo-detail answers are to derive a balanced numeric size cap from storage, offline-rendering, and backup results, and to include validated photo assets in backup/restore.
- Four planning selections are also recorded: use `GPL-2.0-or-later` as the project license; use a project-controlled domain for interim hosting; keep `TTS` through Phase 1 and decide the public name before release; and set the Phase 1 timebox at kickoff after reviewing scope, capacity, and evidence needs (the user may change this choice later). Preliminary source review found no apparent incompatibility among named components if distribution uses GPLv3-or-later; exact package versions, bundled assets, and notices remain to be audited. A conditional Option A preference is recorded for system/browser voice only on platforms that meet Phase 2 criteria; test results and any fallback scope decision remain pending. Option A is also recorded as the intended Phase 1 gate outcome after evidence review; this is not PM gate approval.
- The 14 app-scope choices are approved and supersede conflicting v1.0 scope for current work (including grid layout, text-only buttons, fixed navigation, and no user-created groups). The numeric photo cap awaits Phase 1 measurements; photo backup/restore is approved but integrity and size handling still require testing. The selected project license is `GPL-2.0-or-later`; preliminary source review supports compatibility with identified components if distribution uses GPLv3-or-later. Audit exact dependencies and distribution obligations, including eSpeak NG (`GPL-3.0-or-later`) if bundled; the current Uno Toolkit repository README and `LICENSE.md` state different licenses, so verify the exact package/version. Revisit the selection before release only if a concrete incompatibility is found. PM approval of the Phase 1 technology gate remains open; Phase 1 feasibility/accessibility checks also remain outstanding. Validate scrolling and layout bounds, contrast blocking, photo validation/backup, free-drag navigation reachability/overlap, and speech behavior with a drawer open.
- FR-030 is no longer open: on 2026-12-15 the Project Manager approved a fixed tap-suppression threshold within 250–400 ms, measured from Speak activation. TTS-001 v2.1 and TTS-DES-001 v1.1 record the change; earlier TTS-API-001 v0.2 and approved TTS-TEST-001 v0.2 aligned to it, and solo-model draft successors v0.3 retain the decision. The implementation-selected threshold still needs test evidence. Seven other design preferences remain unapproved: a 20 CSS px starting label size; single-word ellipsis with the full accessible name and editor warning; confirming the Quick phrases count after Phase 2; allowing typing/speaking after startup step 2; an empty-history message; separate voice-pack removal; and conditional system/browser voice fallback. The first two require Phase 2 confirmation; the remaining preferences await their recorded milestones. The starter-topic labels “Play and activities” and “Interests” overlap and need content review. Other TTS-DES proposals—persistence, speech runtime/streaming, pack downloads, app updates, hosting, and accessibility checks—remain tracked in the Obsidian decision notes.
- The response note contains 18 core scope/planning answers; the 14 app-scope selections are PM-approved and four planning choices are recorded. FR-030 is resolved by the 2026-12-15 approval. Seven additional design preferences remain recorded separately and are not approved requirements. See the Obsidian decision notes for options, answers, and milestone tracking.
- The copied `TTS-CTX-001-AI-Context-Brief(1).md` and this memory snapshot are context notes, not replacements for the requirements document.

## Document status (2026-12-15)

- [stated] The Project Manager approved `TTS-TEST-001 v0.1` on 2026-12-14; it was amended as `TTS-TEST-001 v0.2` on 2026-12-15 to reflect the approved FR-030 timing and baselines. No test execution results or Phase 1 technology-gate approval are implied.

## Current one-person working model (2026-12-15)

- [stated] The user asked to reframe the project documentation for one person working on the project. One solo project owner carries PM/decision-maker, technical owner, implementer, tester, and document-maintainer responsibilities; the person's name is not recorded here. That request originally changed staffing and sequencing only; the later 2026-12-15 MVP-first direction changes the proposed initial product scope.
- [plan] Use a synthetic-data technical vertical slice to gather evidence for the MVP proposal: typed/phrase-composed offline communication, one simple text-only phrase board, local save/read-back, and backup/restore with valid, invalid, and failed-write cases. The prototype is not itself the MVP. Target environment and prototype location remain TBD; iPadOS Safari is a candidate, not an approved support claim.
- [stated request] On 2026-12-15 the user requested replacing IndexedDB with SQLite. The requested PWA candidate is official SQLite WASM with OPFS in a Worker; the Windows provider, Uno interop, browser matrix, and persistence/recovery behavior remain unverified. SQLite alone does not provide offline-first behavior; app-shell/runtime/model caching and browser persistence must also work.
- [status] Project-root successor drafts are TTS-001 v2.5, TTS-DES-001 v1.5, TTS-TEST-001 v0.6, TTS-API-001 v0.6, and TTS-TECH-001 / TTS-FILE-001 / TTS-DEP-001 / TTS-PRIV-001 v0.5. TTS-001 v2.1, TTS-DES-001 v1.1, and TTS-TEST-001 v0.2 remain the approved baselines until successors are reviewed and approved; no test results are implied.

## Software release lifecycle context (2026-12-15)

- [stated] MVP means the minimum functionality needed to deliver value; it is a product-scope strategy, not a required maturity stage. On 2026-12-15, the user/Project Manager selected an MVP-first direction and later expansion; the detailed MVP boundary remains a draft proposal. The initial one-profile/group/page slice is technical prototype evidence, not the MVP itself.
- [proposal] Draft MVP: type/edit a message, compose it from quick phrases on one simple editable text-only phrase board, speak offline, save locally with draft recovery, and create/restore a portable backup. Keep core accessibility, privacy, user-data deletion, and integrity safeguards. Start with one PWA environment; exact target TBD, iPadOS Safari candidate only.
- [proposal] Stage the full browser matrix, packaged Windows, multi-group/page and full-action editing, photos, custom colors, free placement, movable navigation, companion, history/retention, context prompts, reminders, Linux/native apps, and speech interpretation post-MVP. This mapping requires review and approval; previous TTS-001 v2.1 / TTS-DES-001 v1.1 remain governing until successors are approved.
- [stated] Alpha, Beta, Release Candidate (RC), Release/General Availability, and Maintenance describe maturity and verification expectations. A typical Prototype → MVP Development → Alpha → Beta → RC → Release → Maintenance path is guidance only; MVP need not precede Alpha.
- [rule] Never infer release readiness from feature/task counts, a successful build, one test suite, or absence of known bugs. Assess functional correctness, test coverage/results, data integrity, security, reliability, compatibility, installation/distribution, documentation, and known limitations against applicable criteria.
- [rule] Use **Verified**, **Unverified**, **Failed**, **Blocked**, or **Not Applicable** (with justification). Do not fabricate results; a plan is not execution evidence.
- [status] Project maturity is not assigned: the workspace has documentation but no runnable product, no Phase 1/2 results, and no release evidence. No Alpha/Beta/RC/release-readiness claim or Phase 1 technology-gate approval is implied.
- [status] Lifecycle terminology and the MVP-first proposal are recorded in `QA-role.md`, `AI-context.md`, TTS-CTX-001, active draft specifications, and active Obsidian tracking notes; approved baselines and archived test-plan copies remain unchanged.

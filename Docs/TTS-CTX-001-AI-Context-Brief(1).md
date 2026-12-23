# TTS-CTX-001 — AI Context Brief

**Last updated:** 2026-12-15  
**Current approved requirements:** TTS-001 v2.1 (approved by the Project Manager 2026-12-15; supersedes v2.0 for current work). The project-root requirements file contains draft successor v2.5; v2.2-v2.4 were earlier solo, SQLite, and lifecycle drafts. None is approved. TTS-001 v2.0 was approved 2026-12-13; v1.0 was accepted 2026-11-10 and remains historical.  
**Current approved design:** TTS-DES-001 v1.1 (approved by the Project Manager 2026-12-15); the project-root file `TTS-DES-001-Software-Design-Document-v0_6.docx` contains draft successor v1.5; v1.2-v1.4 were earlier solo, SQLite, and lifecycle drafts. The existing filename preserves its original version token.  
**Document owner / Phase 1 decision-maker:** Solo project owner / Project Manager (same person; name not recorded here)  
**Status field (v1.0):** "Requirements baseline" (was "Draft for Discussion"). **Version numbering:** dotted, not decimal. 0.9 → 0.10 → … → 0.30 → 0.31 → … → 0.39 → 0.40 → 1.0. The document became 1.0 on 2026-11-10, when no decision was open, and the PM accepted it on 2026-11-10. After 1.0, each approved change to a requirement or a recorded decision raises the number after the dot (1.1, 1.2, ...) and is recorded in the revision history (Section 13). Version 0.10 is the locked-decision baseline; later versions are patches on it.

Use this brief so other AI models do not re-litigate decided items or invent conflicting scope.

---

## 0. Read this first

1. This brief summarizes **decisions only**. It does not contain full requirement text or acceptance criteria.
2. **TTS-001 v2.1 is the current approved source of truth.** If you do not have it, ask for it. Do not infer FR wording, numbering, or acceptance criteria from this brief. TTS-001 v1.0 is historical; v2.0 is superseded for current work.
3. If a suggestion conflicts with a **Decided** item below, flag the conflict and ask the Project Manager. Do not silently override it.
4. Prefer the smallest change that preserves intent. Record any Release 1.0 scope change in the revision history.
5. This is a one-person project: one solo project owner carries the Project Manager/decision-maker, technical owner, implementer, tester, and document-maintainer responsibilities. The person's name is not recorded here; do not invent one or assume a staffed team.
6. Use a synthetic-data technical vertical slice to gather evidence for the MVP proposal: typed/phrase-composed offline communication, one simple text-only phrase board, local save/read-back, and backup/restore. Record valid, invalid, and failed-write/restore outcomes. The prototype is not itself the MVP; target environment remains TBD, with iPadOS Safari only a candidate.
7. New solo-model, storage-direction, lifecycle-context, and MVP-first document revisions are drafts; the prior approved TTS-001 v2.1, TTS-DES-001 v1.1, and TTS-TEST-001 v0.2 remain the governing baselines until successors are reviewed and approved. No test results, independent review, or release approval are implied.

---

## 1. What this project is

Accessible communication app (AAC-style): typed text → speech, quick phrases, message builder, local message history, optional context prompts, personalized vocabulary, import/export, offline-first, interactive non-blocking companion.

- **Document ID:** TTS-001  
- Informal earlier name “Bro’s Voice” does **not** override TTS-001  

---

## 2. Historical TTS-001 v1.0 baseline (superseded where changed by approved v2.1)

| Item | Decision |
|------|----------|
| PWA framework and language | **Uno Platform** (C#/.NET, WebAssembly). One framework for the project. |
| Release 1.0 delivery | **True PWA** + **packaged Windows desktop** (native Uno, Skia; FR-038). Both MSIX and traditional installer. |
| Rendering mode for the PWA | **Skia** (non-negotiable unless PM decides after FR-023/024 failure on iPadOS) |
| Linux packaging | **Native Uno desktop** (no Electron/Tauri), **after** Release 1.0. AppImage first, then Flatpak/Flathub, pacman, RPM, DEB. Test target: **Arch Linux + KDE Plasma**. |
| Not in Release 1.0 | Electron/Tauri, Linux packages, native iPadOS |
| iPadOS Safari | **Mandatory** in R1.0 matrix (tab + Home Screen where supported), VoiceOver + hardware keyboard |
| **R1.0 supported PWA browsers** | **Chrome and Edge; Safari on iPadOS (mandatory; macOS Safari not committed); Firefox; Chrome on Android** |
| **Browsers excluded from R1.0** | **Brave, LibreWolf, Zen, Waterfox** (may be added later after speech and compatibility are verified) |
| **In-app offline speech engine** | **Kokoro-82M on every platform** (PWA and Windows desktop), so users hear one voice across devices. Piper is not used. Kokoro relies on espeak-ng (`GPL-3.0-or-later`) for some words and languages, so the project license must be GPL-3.0-compatible if espeak-ng is bundled. This historical v1.0 compatibility constraint is addressed by the v2.0 `GPL-2.0-or-later` selection, subject to the pending package and distribution audit. Phase 1 reviews the license chain and covered languages; Phase 2 validates quality, latency, size, and storage on iPadOS Safari and Windows (repeated in the Windows app in Phase 4, verified at the Release 1.0 gate); system voices only as a possible fallback. **R1.0 voice design:** Kokoro primary; filtered normal system/browser voices selectable; in-app Kokoro pack download/cache with size indication, storage check, and plain-language failure; no third-party cloud voice catalog. |
| **Speech validation timing** | Moved from Phase 1 to **Phase 2** (Project Manager decision). Phase 2 exit needs the Kokoro validation results and the system-voice fallback decision; speech is built behind the common speech interface so the engine can be swapped; final FR-007 verification at the Release 1.0 gate. |
| **Pages, buttons, button actions (FR-040 to FR-044)** | In Release 1.0: customizable pages of buttons with an action editor. **Fixed list of actions only**: no user-written scripts or arbitrary code. One event (Selected). Initial actions (PM's names, 14): OpenPage(page), GoHome(), GoBack(), NextPage(), PrevPage(), OpenDrawer(), CloseDrawer(), OpenDialog(dialog), CloseDialog(), SpeakText(), SpeakLabel(), InsertText(), InsertLabel(), ClearMessage(). SpeakText and InsertText use the button's own text field. NextPage/PrevPage close the current page and open the next/previous page in the user's page order. GoHome opens the page the user chose as home (default: a built-in starter page, a grid of topic buttons that each open a page for that topic; 14 topics with 6 starter phrases each, English, text only). Users arrange pages into an order; NextPage/PrevPage follow it and wrap around at the ends. The message window has one built-in Speak button that becomes Stop while speech plays and returns to Speak when speech finishes (not a button action; cannot be removed or hidden by editing pages; taps in the first moment after speech starts are ignored). Translate(language, text) is deferred (must be on-device). A drawer is a side panel holding a list of buttons (can show section headings) over a dimmed page; the user chooses Left or Right (default Right); Uno Toolkit DrawerControl as reference. **Menu button (FR-051, decided 2026-11-10):** a built-in menu button is always visible on every page, cannot be removed or edited away, is at least 44 x 44, has the accessible name "Menu", sits at the top of the page above Speak/Stop and the button grid, shows the project name next to it ("TTS", a working name, as a heading so a screen reader announces it as the app's title) with the current page's name beside it as a lower-level heading (it follows the button label rule when long: shrink, wrap at spaces, never break words, editor warns at 375), and opens the drawer; whether the button shows an icon or text is left to TTS-DES-001; swiping in from the drawer's edge (Left or Right as chosen, default Right) also opens it; a swipe is never the only way. The drawer always holds three built-in entries: Settings (the same settings as the navigation bar's Settings control), show or hide the navigation bar, and companion on or off. The accessible name of the menu button is "Menu". Drawers and dialogs must work without swipe gestures, with keyboard and screen reader (focus moves in and stays, Escape closes, focus returns, background unreachable). Buttons link to pages by stable ID. Names are working names; the project uses its own labels and layout. |
| **Minimum viewport** | **375 wide** (about the Motorola Edge 2024 screen; confirm on the phone, lower if narrower). At that size pages show **3 buttons per row**; wider screens show **6 per row** from the Wide breakpoint (800). Each page shows **3 rows** on narrow screens and **6** on wider ones. Label rule: shrink text to a floor, wrap at spaces, never break words, editor warns when a label does not fit at 375, columns never change automatically. Button positions differ between sizes; the order stays the same. Test widths 375, 600, 800, 1080, 1440 plus breakpoint boundaries (Uno Toolkit defaults 300/600/800/1080). |
| **Touch targets (FR-025)** | **44 × 44 CSS pixels** for Speak and phrase/page buttons (PM). |
| **App name (FR-009, FR-051)** | Working name **TTS** (PM will choose the real name later). The installed PWA and the browser tab title are named TTS for now. The Windows app name, window title, and package display name are TTS for now too (FR-038). |
| **Hosting and logs** | The PWA is served from a **Docker container**; logs go to the console or to a file with a .log extension (configurable). Interim (temporary until funding and resources allow production): served at a subdomain **`aac.<domain>.com`**, where `<domain>` is the domain the project ends up using. Logs: Error, Warning, Critical only; no message content; no full IPs. **HTTPS via Let's Encrypt** and the subdomain is **public for now** (PM decisions; temporary). Offline, install, and persistent-storage features need HTTPS. App files and the voice pack come from the app's own origin (FR-031). |
| **Export/import format** | A **.zip** file with manifest.json (format version, app version, date), one JSON file per data type, no voice model; import checks version, allowed names, size limits, and schema. Not encrypted unless implemented and tested. |
| **Browser storage** | **IndexedDB** for communication data (through Uno LocalFolder in the WebAssembly app); the Kokoro voice model cached via the Cache API or IndexedDB directly; request persistent storage mode; localStorage only for small flags. |
| **Save, discard, storage-full, reminders (FR-045 to FR-048)** | Save control and Ctrl+S (Cmd+S on Apple keyboards); the first save requests persistent storage. Leaving unsaved edits inside the app shows the app's own two-button dialog ("Discard changes" / "Keep editing"); the browser leave-page prompt is not used (unsaved edits autosave as a draft). Saves and voice downloads are refused automatically when storage would pass 95% of the browser-reported quota, with a message and links to official documentation. Backup reminders: **default Off**; user can turn on and set any number of days; delivered as system notifications (Windows toast in Release 1.0; freedesktop notifications for KDE Plasma and Mako in Phase 5; Apple notifications with native iPadOS in Phase 6); the PWA shows them in the app only (browsers cannot schedule notifications days ahead without a push server, which conflicts with FR-031). Notification text contains no message content. |
| **Backup and restore (FR-039)** | Settings: one action creates a zip backup, one restores it, both through the system file picker (reaches cloud apps' folders). Direct cloud-provider connections (OneDrive, Google Drive, iCloud Drive, Nextcloud) only after Release 1.0, each with a privacy review. |
| **Navigation bar (FR-050)** | A built-in bar with Home, Back, and Settings; the user can show or hide it from the drawer (opened with the menu button, FR-051); hidden by default. |
| **Buttons** | Text only in Release 1.0 (pictures after release; the data model keeps an optional image field). When a page has more rows than the screen shows the editor warns and never splits the page. |
| **Native iPadOS** | Future evaluation after funding — **not** Release 1.0 (PWA remains R1.0 delivery on iPadOS Safari) |
| Analytics / telemetry | **None** in R1.0 (FR-031). Future needs privacy review + approved change. |
| Draft preservation | Continuous autosave + restore (FR-028) |
| Message-history retention | **7 days / 1 month / Keep until I delete**; default **1 month** (FR-035) |
| Companion | In R1.0, **on by default** (PM changed from off), interactive, keyboard-operable + accessible name, non-blocking; a built-in drawer entry (not an action) turns it off and on (FR-037); a companion page with more interaction is a later idea. Reference device: Motorola Edge (2024); threshold: ≤100 ms added to speech start and ≥30 fps while animating (PM). |
| **Project license** | **Open source.** Phase 1 records the chosen license and verifies every speech/voice dependency license against it. |
| Offline speech failure | If no environment passes intelligibility/naturalness, **PM decides** scope response (FR-007) |
| Decision-maker | **Project Manager** |

---

## 2.1 TTS-001 v2.1 approved baseline (2026-12-15)

The Project Manager approved TTS-001 v2.0 on 2026-12-13, including the fourteen app-scope selections: screen-bounded free placement; custom button colors with a starter palette; photos from files; a movable built-in starter navigation bar; user-created, named, reorderable groups; separate narrow/wide layouts with scrolling when needed and rejection of overlap, clipping, or targets below 44 × 44 CSS pixels; blocking button-text color pairs below 4.5:1; PNG/JPEG with content validation and a file-size limit; free-drag navigation anywhere on the page; one initial “My pages” group containing Quick phrases and other starter pages; ongoing speech while a drawer is open, with Speak/Stop unavailable until it closes; a balanced photo-size cap derived from storage, offline-rendering, and backup tests; and inclusion of validated photos in backup/restore. On 2026-12-15, the Project Manager approved TTS-001 v2.1, which retains those scope choices and changes FR-030 to a fixed tap-suppression threshold within 250–400 ms from Speak activation. The implementation records its selected value and verifies it in tests. The numeric photo cap remains unset pending Phase 1 measurements.

Before implementation, complete Phase 1 feasibility/accessibility checks and obtain Project Manager approval of the Phase 1 technology gate. Option A is recorded as the intended gate outcome—approve the proposed technology and platform plan after evidence review—but this is not gate approval. Four planning choices are recorded: use `GPL-2.0-or-later` as the project license; use a project-controlled domain for interim hosting; keep `TTS` through Phase 1 and decide the public name before release; and set the Phase 1 timebox at kickoff after reviewing scope, capacity, and evidence needs (the user may change this choice later). A preliminary source review found no apparent conflict among named components if distribution uses GPLv3-or-later, but exact package versions, bundled assets, and notices are not available for a complete audit. Verify the exact dependency and distribution chain; revisit the license choice before release only if a concrete incompatibility is found. The photo-size method is answered (balanced cap based on measurements); the numeric cap awaits Phase 1 results. Including validated photos in backup/restore is approved, with integrity and size handling still to be tested. Validate layout scrolling, contrast blocking, photo validation and backup/restore, free-drag navigation reachability and overlap behavior, and continued speech while a drawer is open. TTS-001 v2.1 and TTS-DES-001 v1.1 are approved; the Phase 1 technology gate and technical feasibility remain open.

**Additional design preferences and details to resolve:** Seven recorded preferences remain unapproved: confirm the Quick phrases count after Phase 2 testing; allow typing/speaking after startup step 2 if evidence supports it; show an empty-history message; offer voice-pack removal separately from user-data deletion; start labels at 20 CSS px; use ellipsis with the full accessible name and editor warning for single-word overflow; and use system/browser voice only on platforms that meet Phase 2 criteria. The 20 CSS px and overflow preferences require Phase 2 confirmation; fallback qualification depends on Phase 2 results, and any scope change remains a PM decision. FR-030 is no longer an unapproved preference: TTS-001 v2.1 and TTS-DES-001 v1.1 define a fixed tap-suppression threshold within 250–400 ms from Speak activation. The selected implementation threshold still requires test evidence. Other proposals cover persistence, speech runtime/streaming, voice-pack transfer, app updates, static-server configuration, and accessibility checks; see the Obsidian decision notes for options and milestone tracking. These preferences and proposals do not reopen approval of TTS-001 v2.1 or TTS-DES-001 v1.1.

---

## 2.2 Requested SQLite direction in draft successors (2026-12-15)

The user requested replacing IndexedDB with SQLite. Draft successors record SQLite for structured user data; the PWA candidate is the official SQLite WASM build using OPFS in a Worker, and the packaged Windows provider remains TBD. This is not yet a replacement of approved TTS-001 v2.1 / TTS-DES-001 v1.1. SQLite alone does not make the product offline-first: the app shell, runtime, database, and required assets must all be available offline. SQLite's current documentation says its standard OPFS VFS is incompatible with Safari versions below 17; it describes alternatives for Safari 16.4+ and notes separate COOP/COEP and portability constraints for WASMFS, including ARM64 concerns in its last reported test. Validate the selected VFS on the actual iPadOS Safari and Android targets. OPFS/browser compatibility, Uno interop, quota/eviction and private/guest behavior, migrations, and restore recovery require Phase 1 evidence. ZIP/JSON backup remains separate from the local database. Reference: https://sqlite.org/wasm/doc/trunk/persistence.md.

## 2.3 Software lifecycle and release readiness (2026-12-15)

Keep product scope separate from software maturity. **MVP** means the minimum functionality that delivers meaningful value; it is a product strategy, not a mandatory stage. The user/Project Manager selected an MVP-first direction on 2026-12-15; the draft MVP boundary below is a proposal, while the one-profile/group/page save-and-restore slice remains a technical prototype. **Alpha** is early internal testing; **Beta** is wider usability, compatibility, and reliability validation with planned functionality substantially complete; **RC** is a build suitable for final verification if no release-blocking defects are found; **Release/General Availability** is production distribution after applicable criteria and artifacts are verified; **Maintenance** is ongoing bug fixes, security updates, compatibility, reliability, and technical-debt work. A typical prototype → MVP development → Alpha → Beta → RC → Release → Maintenance path is guidance only; MVP need not precede Alpha.

### MVP-first scope proposal (2026-12-15)

Proposed minimum user outcome: enter/edit a message, compose it from quick phrases on one simple editable text-only phrase board, and speak it offline after setup. Retain one local profile, local save and draft recovery, portable backup/restore, and core accessibility, privacy, and data-integrity safeguards. Start with one PWA environment; the exact target is TBD pending evidence, and iPadOS Safari is only a candidate. Stage the full browser matrix, Windows, optional personalization, companion/history, reminders, and other advanced features post-MVP. The feature-to-FR mapping and target remain subject to review; no support, runtime result, or release readiness is implied.

Do not assign a lifecycle stage or claim release readiness from feature/task counts, a successful build, one test suite, or absence of reported bugs. Consider functional correctness, test coverage/results, data integrity, security, reliability, compatibility, installation/distribution, documentation, and known limitations against applicable criteria. Use **Verified**, **Unverified**, **Failed**, **Blocked**, or **Not Applicable** (with justification) for verification status; a test plan is not execution evidence. This workspace has no runnable implementation or Phase 1/2 results, so project maturity is unassigned and no Alpha, Beta, RC, or release-readiness claim is warranted. The Phase 1 technology gate remains pending.

## 3. Deferred

- Native iPadOS — Phase 6  
- Speech interpretation of unclear speech — Phase 7  
- Linux packaged release — Phase 5 after R1.0
- iPadOS Safari tab vs Home Screen storage-sharing check — after Release 1.0 (safeguard: one-time notice + backup/restore)  

---

## 4. Open decisions and scheduled work

**Historical v1.0:** no decision was open when it was accepted on 2026-11-10. The menu-button decision is closed: see FR-051. **Current approved v2.1:** the fourteen app-scope selections and the FR-030 timing/reference update are approved; the numeric photo-size limit awaits Phase 1 measurements, while its measurement method and photo inclusion in backup/restore are decided. Four planning selections are also recorded: project-controlled interim domain; keep `TTS` through Phase 1 and decide the public name before release; set the timebox at kickoff after reviewing scope and capacity (the user may change this choice later); and use `GPL-2.0-or-later` as the project license. Option A is recorded as the intended Phase 1 technology-gate outcome after evidence review; actual PM gate approval remains open. A preliminary source review found no apparent conflict among named components if distribution uses GPLv3-or-later; exact package versions, bundled assets, and notices remain to be audited. If that audit identifies a concrete incompatibility, return for an explicit decision before release. The Phase 1 technology gate remains open; technical/accessibility validation is not yet complete.

**Recorded planning selections and scheduled work:**
- Planning selections: use a project-controlled domain for interim hosting; keep `TTS` through Phase 1 and choose the public name before release; set the Phase 1 timebox at kickoff after reviewing scope, capacity, and evidence needs (the user may change this choice later); use `GPL-2.0-or-later` as the project license. The license is selected, not an unanswered choice. Preliminary source review supports compatibility with the named components if the combined distribution uses GPLv3-or-later; verify the exact dependency and distribution versions, including eSpeak NG (`GPL-3.0-or-later`) and third-party notices, before release. The current Uno Toolkit repository README and `LICENSE.md` state different licenses, so verify the actual package/version. The project root has no dependency manifests or pinned package versions, so this is not a complete audit. Revisit the selection only if the full audit finds a concrete blocker. The numeric timebox remains deferred to kickoff.
- Phase 1 validation: review the Kokoro license chain and covered languages; validate Uno on Linux (X11/Wayland, speech, screen reader); confirm where Windows application data lives for the traditional installer; record exact browser versions.
- Phase 2: speech validation and storage persistence tests using the rules in Section 10.1 and 10.2 of TTS-001; write the starter phrases (14 topics x 6); check the Uno Toolkit DrawerControl.
- Phase 2 speech fallback: the user recorded a conditional Option A preference to use a system/browser voice only on platforms that meet the documented criteria. Phase 2 results must identify qualifying platforms; if none meets criteria, the Project Manager decides the scope response under FR-007.
- Viewport runs on the supported matrix (include the menu button and the edge swipe on each touch environment); confirm the 375 minimum on the Motorola Edge 2024 via the viewport test page; hardware-keyboard check on iPad.
- TTS-FILE-001 details (manifest, file names, schema, size limits); TTS-DEP-001 (automatic Let's Encrypt renewal).
## 5. Do not

- Add Electron/Tauri, Linux packages, or native iPadOS to Release 1.0  
- Treat native iPadOS as Release 1.0 (it is future only)
- Claim support for browsers outside the decided matrix (Chrome/Edge, Safari on iPadOS, Firefox, Chrome on Android); Brave/LibreWolf/Zen/Waterfox stay out of R1.0
- Use Piper, or a different speech engine per platform, without a Project Manager decision and a requirements revision  
- Replace Uno without PM decision + requirements revision  
- Add user-written scripts, arbitrary code execution, or imported actions outside the fixed list
- Send message text to a cloud translation service (Translate, if added, must be on-device)
- Use the browser leave-page prompt for unsaved edits
- Use localStorage for communication data or the voice model
- Claim SQLite alone makes the app offline-first or guarantees durable browser storage; verify the complete shell/runtime/database/assets path on each supported target.
- Add direct cloud-provider backup connections to Release 1.0
- Defer speech validation past Phase 2 without a Project Manager decision
- Weaken FR-028  
- Remove, hide, or make editable the built-in menu button, or make a swipe the only way to open the drawer  
- Claim offline speech without real-device intelligibility **and naturalness** tests  
- Add analytics or third-party CDNs to R1.0  
- Hide the interactive companion from assistive technology  
- Use retention label “Never” (use “Keep until I delete”)  
- Ship dependencies whose licenses conflict with the open-source project license  

---

## 6. Document set

| ID | Purpose |
|----|---------|
| TTS-001 | Requirements (current approved baseline **v2.1**, approved 2026-12-15; **v2.5** is a draft successor, superseding drafts v2.2-v2.4) |
| TTS-001 v1.0 / v2.0 | Historical accepted/approved baselines (2026-11-10 / 2026-12-13), superseded where changed by v2.1 |
| TTS-001 v2.5 | Draft successor proposes MVP-first scope and later expansion, alongside lifecycle/readiness and SQLite direction; exact MVP mapping, approval, and feasibility remain pending |
| TTS-DES-001 v1.1 | Current approved design (approved 2026-12-15), aligned to TTS-001 v2.1 |
| TTS-DES-001 v1.5 | Draft successor proposes an MVP-first design boundary alongside lifecycle/readiness and SQLite feasibility; approval and target validation remain pending |
| TTS-TEST-001 v0.2 | Current approved test plan (amended 2026-12-15); no test results recorded |
| TTS-TEST-001 v0.6 | Draft successor prioritizes MVP verification and stages broader full-scope coverage post-MVP; no results recorded |
| TTS-API-001 v0.6 | Draft API specification aligns internal contracts to the proposed MVP-first scope; provider and implementation validation remain open |
| TTS-TECH-001 / TTS-FILE-001 / TTS-DEP-001 / TTS-PRIV-001 v0.5 | Draft supporting specifications align to the MVP-first proposal; exact scope, storage, deployment, and privacy behavior remain open |
| TTS-CTX-001 | This brief |
| TTS-DES-001 / TTS-TEC-001 / TTS-API-001 / TTS-FILE-001 / TTS-TEST-001 / TTS-DEP-001 / TTS-PRIV-001 | As listed in TTS-001 §14 |

---

## 7. Verification state (what is not yet proven)

- Technical feasibility is **unverified** until Phase 1 completes: SQLite WASM/OPFS and Uno interop, offline app-shell/database persistence across the required browsers, the Windows SQLite provider, offline speech with Kokoro on iPadOS Safari and Windows, storage persistence of the voice model, Uno WebAssembly (Skia) size/load time and VoiceOver behavior, and Uno desktop on Linux.
- Project maturity is **not assigned**: the workspace contains documentation rather than a runnable product, and no Phase 1/2 execution results or release evidence are recorded. MVP-first direction is selected, but the detailed MVP scope and target remain draft proposals; do not label the prototype slice as the MVP or infer Alpha/Beta/RC status.
- Uno documentation (read 2026-10-25) lists Skia screen-reader support as working on WebAssembly, Windows, and macOS, and as **planned, not available, for Linux**.
- Browser voice lists are limited: desktop Chrome and Edge natural voices need the internet, and Safari does not expose its downloadable voices to the Web Speech API. This is why an in-app engine was chosen.
- Edge swipe to open the drawer may conflict with browser or system gestures (for example Safari on iPadOS or Android gesture navigation); unverified until tested. The menu button is the guaranteed way in.
- Do not describe any platform as supported until it passes the documented test.

---

## 8. How the user wants reviews and edits handled

- Act as a QA reviewer: prioritize findings as **Critical, High, Medium, Low/Optional**, and do not inflate severity.
- Be blunt: no praise or cushioning. After each problem give a concrete fix and a one- or two-sentence explanation of the concept. The user is a recent software engineering graduate and wants to learn.
- Ask a specific question when intent is unclear. Never claim to have run tests or checks you did not run.
- Preserve the user's meaning and intent; make the smallest effective change. Before editing a shared document, read the latest version: other AI tools have overwritten earlier fixes before.

---

*End of TTS-CTX-001*

---
sessionId: session-261230-105553-1w6v
---

# Requirements

### Goal
Add automated coverage for Alpha 0.2 behaviors in `review-task.md` whose expected outcomes are already defined, then implement the explicitly requested local-restore safety fix, language-selection fallback correction, and accepted Adult age-group default. Add a C# comment inside every new test method: `// Junie-generated test: please review this test before relying on it.`

### Scope
- Cover backup archive/restore safety, preference persistence and fallbacks, selector initialization behavior, and localization resource completeness where those contracts are explicit.
- The completed test steps remain tests-only; the restore-fix step may change only the production restore behavior needed for failure preservation and staging cleanup. This follow-up explicitly permits a minimal language-selection behavior correction for the reported null/unsupported preference cases. Do not introduce a new test framework.
- Do not invent contracts for backup-retention policy, factory-reset data scope, age-group purpose or behavior beyond the newly accepted `Adult` default for an unset value, or unresolved defaults. This follow-up defines missing source `Photos` as an allowed backup omission and confirms the existing flat photo-storage contract. Do not turn visual/platform checks into assertions in the headless suite; leave those items pending acceptance/manual verification.
- Existing tests not created or rewritten for this task do not need the Junie disclaimer.

# Technical Design

### Current Implementation
- `ProjectConnection.Tests/ProjectConnection.Tests.csproj` targets `net11.0` and uses NUnit, NUnit3TestAdapter, and FluentAssertions. `LocalBackupServiceTests.cs` uses focused test methods and a temporary-directory fixture.
- `LocalBackupService` stages archives using static `ProjectConnectionFilePaths` and currently replaces profile/database data and deletes photos before all restore work has succeeded. Photo paths are built as `Photos/<fileName>`; backup and restore copy top-level photo files, and restore leaves live photos unchanged when an archive omits `Photos`.
- `MainModel` contains the preference handlers and resolves selected values through `JsonStore<Profile>`. `SelectedAgeGroup` currently falls back to the first option (`Young Child`), while `Profile` initialization and factory reset use `Adult`; the accepted default requires aligning the selected-value fallback. `App.OnLaunched` reads the profile and applies accent/font/language settings; theme application is coordinated after navigation.
- `JsonStore<T>` and `ProjectConnectionFilePaths` use the app-wide local data directory, so preference and restore tests must never mutate a developer's real app data.

### Proposed Test Changes
- Organize changed and new test fixtures in feature-specific subfolders under `ProjectConnection.Tests`, matching the feature sections in `review-task.md`; do not reorganize unrelated existing root-level tests.
- Move the existing `LocalBackupServiceTests.cs` into the `Backup` test folder and add deterministic round-trip, encrypted archive, missing-archive-`Photos`, malformed/incomplete archive, failure-preservation, and staging-cleanup cases there.
- Add distinct fixtures for settings persistence, accent color, interface font, font size, theme, and language/resource checks in their corresponding folders. Use NUnit and FluentAssertions already present, without adding dependencies.
- Add age-group coverage only for the accepted `Adult` default when the profile or its value is missing; keep age-dependent purpose and other unset/optional behavior out of scope. Keep factory-reset tests reserved for future acceptance-backed tests.
- Verify backup creation succeeds with a missing source `Photos` directory and omits the optional archive entry; verify only top-level files are backed up because the app's photo path contract is flat.
- Verify only acceptance-backed behavior: persisted setting values, supported fallback selection, explicit accent default `#5946d2`, and no false setting message on an initialization selection. For the specifically requested language fallback correction, add failing regression tests first and make only the minimal production change needed to satisfy them.
- Isolate any test that reaches `ProjectConnectionFilePaths` in a dedicated temporary app-data context and serialize it where needed. If safe isolation or a headless startup boundary is not available in the existing design, report that case as blocked instead of touching real user data or adding production seams under this tests-only request.

### File Structure
- `ProjectConnection.Tests/Backup/LocalBackupServiceTests.cs` — existing backup-validation tests plus accepted backup/restore scenarios.
- `ProjectConnection.Tests/SettingsPersistence/` — preference persistence and startup-load behavior shared across settings.
- `ProjectConnection.Tests/AccentColor/`, `InterfaceFont/`, `InterfaceFontSize/`, `Theme/`, and `Language/` — isolated feature-specific preference, selector, fallback, and resource tests.
- `ProjectConnection.Tests/AgeGroup/` — tests for the accepted `Adult` default only; age-dependent behavior remains deferred.
- `ProjectConnection.Tests/FactoryReset/` — reserved for later tests once the remaining factory-reset contracts are accepted; no empty placeholder fixture is planned now.
- Keep the existing `ProjectConnection.Tests` namespace convention unless a nested namespace is needed for disambiguation. The SDK-style test project includes nested `.cs` files by default, so no project-file or test-framework change is needed.

### Excluded Until Defined
The checklist explicitly leaves retention, factory-reset scope, age-group purpose and behavior beyond the accepted `Adult` default, and some defaults open. Likewise, layout readability, clipping, platform-specific presentation, and OS theme interaction are not suitable for this existing headless NUnit suite; keep these outside automated assertions until their acceptance method is chosen.

# Testing

### Validation Approach
- Run focused NUnit tests from each changed feature folder, then run `dotnet test ProjectConnection.Tests/ProjectConnection.Tests.csproj`.
- Keep the test assertions tied to observable requirements and deterministic fixtures; never claim a known failing acceptance case passes. The language-selection follow-up includes an explicitly requested production correction; other tests-only gaps remain unchanged.
- Confirm every new test method contains the requested Junie-generated review comment and verify destructive tests use isolated temporary app data.

# Delivery Steps

### ✓ Step 1: Add failure-safety and archive tests for local backup
`ProjectConnection.Tests/Backup/LocalBackupServiceTests.cs` covers the defined backup round-trip, validation, and restore-safety contracts.

- Move the existing `LocalBackupServiceTests.cs` fixture into the `Backup` folder and retain its current validation coverage.
- Extend that fixture with unencrypted and encrypted create/restore round trips.
- Add archive-without-`Photos`, malformed/incomplete archive, failed-restore preservation, and staging-cleanup cases.
- Isolate filesystem state from the real `ProjectConnectionFilePaths` app directory; do not run destructive tests if safe isolation is unavailable.
- Put the Junie review disclaimer comment inside each new test method; existing unchanged methods need no new disclaimer.
- Leave source-`Photos`-missing and `DeleteOldBackup` assertions out until their contracts are defined; existing restore-safety gaps may produce intentionally failing tests until a separate implementation change.

### ✓ Step 2: Add preference tests in feature-specific folders
Feature-specific NUnit folders cover only accepted preference persistence, fallback, and selector-initialization behavior without changing production code.

- Add shared profile save/reload and startup-load tests under `ProjectConnection.Tests/SettingsPersistence/`.
- Add separate accent color, interface font, font-size, theme, and language fixtures under their matching feature folders; cover defined defaults/fallbacks, the explicit accent reset value (`#5946d2`), and initialization events that must not show false change messages.
- Add language resource-key consistency checks under `ProjectConnection.Tests/Language/` for the supported culture files.
- Add age-group and factory-reset tests only after their acceptance contracts are defined; do not invent purpose, optionality, unset, reset-scope, or cancellation behavior.
- Exercise `MainModel` through existing public behavior and isolate profile storage; if the static profile path cannot be safely redirected in tests, report the affected case as blocked rather than touching user data.
- Include the disclaimer comment in each new test method.

### ✓ Step 3: Validate feature-folder coverage and run the test suite
The accepted tests live in separate feature folders, and focused plus full-suite validation reports their actual outcomes.

- Confirm new fixtures are located in their matching `ProjectConnection.Tests` feature folders and all new test methods contain the Junie review disclaimer.
- Check required Settings resource keys in `Strings/en`, `Strings/es`, `Strings/fr`, and `Strings/pt-BR` through tests located under `ProjectConnection.Tests/Language/`.
- Test headless language fallback/startup logic only where an existing safe test boundary permits it; do not add a UI harness or production seam as part of this tests-only change.
- Keep translated-layout usability, restart behavior, OS theme presentation, and platform-specific checks out of the headless NUnit suite.
- Run focused tests for each changed feature folder, then run `dotnet test ProjectConnection.Tests/ProjectConnection.Tests.csproj`; report any expected failures or isolation blockers.

### ✓ Step 4: Make local restore failure-safe
Document the current `RestoreBackup` method in the Obsidian vault before changing production code, then make restore failures preserve live profile, database, and photos and always clean temporary staging data.

- Create `/home/will/Documents/obsidian-notes/Side project/ProjectConnection/before-change.md` with the exact current method and its source path before editing `LocalBackupService.cs`.
- Run the focused restore regression tests against the documented pre-fix implementation and confirm the malformed-`Photos` failure.
- Validate all archive contents in staging before touching live data; make the live replacement rollback-safe across profile, database, and photos, including archives without `Photos`.
- Ensure staging cleanup runs on success, failure, and cancellation without masking the original restore error.
- Rerun focused restore tests and the full test suite; report any remaining failure accurately.

### ✓ Step 6: Define missing-source photo backup behavior
Backup creation succeeds when the source `Photos` directory is missing and omits `Photos` from the archive; photos use a flat `Photos/<fileName>` layout, so only top-level files are included.

- Add disclaimer-bearing tests for backup creation with a missing `Photos` source and for top-level-only photo inclusion, using isolated app data.
- Confirm the archive remains valid without `Photos` and that the existing restore contract preserves live photos for such an archive.
- Update the relevant `review-task.md` item with the accepted behavior and test coverage; leave the unrelated `DeleteOldBackup` contract pending.
- Run focused backup tests and the full NUnit suite; report the actual results and any failure accurately.

### ✓ Step 5: Correct language fallback handling and add handler regressions
`SetLanguage` compares a selection against the same effective fallback displayed by `SelectedLanguage`, and handler tests cover initialization and a real choice when no preference is saved.

- Add regression tests for null-language initialization under a non-English current culture, a real language change when no preference is saved, and unsupported saved-value initialization matching the displayed fallback.
- Put the Junie review disclaimer inside each new test method.
- Run the focused language tests and confirm the relevant regression cases fail before changing production code.
- Make the smallest `MainModel` correction so null and unsupported saved values resolve consistently with the displayed selection, without false initialization messages and without blocking a deliberate choice from an unset preference.
- Rerun focused language tests and the full test suite; report remaining failures accurately.

### ✓ Step 7: Use Adult as the default age group
When a profile or its saved age-group value is missing, the settings selector resolves to `Adult`, matching new-profile and factory-reset defaults; no other age-group behavior is inferred.

- Add disclaimer-bearing tests under `ProjectConnection.Tests/AgeGroup/` for an absent profile and a profile with a null saved age group.
- Use one shared default value for new profiles, selector fallback, and factory reset while keeping the existing age-group choices.
- Run focused age-group tests and the full NUnit suite, then update the related `review-task.md` wording to record the accepted default and deferred age-dependent behavior.
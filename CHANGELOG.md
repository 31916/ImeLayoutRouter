# Change log

## V1 1.1.0 — Full edition

- Identify the former Full edition as IMELayoutRouter V1 in Installed Apps, the installer, the tray and the application settings.
- Retain the former Full edition's installation identity, saved settings and optional Chrome and Edge companion during an in-place upgrade.
- Use `ImeLayoutRouter-V1-Full-1.1.0-Setup.exe` for the new installer. The Japanese essentials edition is retired.

## 2026-11-04 — Ver1.1.3 / Ver2.0.3

- Fixed routing for numeric web inputs that Chrome and Edge expose as ordinary
  text fields. The optional extension reports the kind of the focused control
  on explicitly enabled sites. It reads the input mode or a simple ASCII-digit
  pattern without accessing typed text or sending site addresses to the app.
- The Windows app checks the foreground browser, focused field and freshness
  of the result before requesting the user's configured target layout.
  [Installation and per-site setup](https://github.com/31916/ImeLayoutRouter/blob/V1/browser-extension/README.md)

## 2026-10-20 — Ver1.1.2 / Ver2.0.2

- Handle failures while reading accessibility focus metadata without allowing
  them to terminate the application. A Windows crash record from the affected
  V2 installation showed an unhandled `NullReferenceException` from
  `IAccessible.get_accFocus` in the field-monitoring thread.
- Treat an inaccessible field as unknown and keep monitoring. Do not infer an
  input type or change routing solely from a failed accessibility read. Both
  editions receive the shared engine repair.

- Stop console configuration cleanly when standard input ends or is unavailable.
- Remove unused version constants and routine console state output; explicitly
  requested diagnostic logs remain available.
- Limit packaged documentation to user-facing files. Keep development records
  in the repository and remove the obsolete website build/preview copy; the
  production website and existing installers remain in the website repository.

### Prototype startup migration

- When a prototype startup registration still points to its original default
  directory, the installer updates it to the newly installed edition. Previously,
  upgrading could leave Windows launching an obsolete or incomplete prototype.
- Preserve disabled startup, Windows startup approval, and another edition's
  registration. Existing installations can repair the path by saving the current
  edition's settings with **Start with Windows** enabled.
- Add installer regression coverage for prototype migration, an existing edition's
  upgrade, fresh installations with startup off, and another edition's ownership.

## 2026-09-26 — Ver1.1.1 / Ver2.0.1

- Request structural IAccessible2 metadata along the focus chain before rejecting
  an unfocused/read-only browser placeholder. Chromium can expose the actual input
  field only after these requests enable web accessibility metadata.
- Keep routing restricted to the final focused, enabled, writable field; never use
  a parent/document's input type. Bound cyclic providers and retain native password
  detection when IAccessible2 is unavailable.
- Add five regression cases and an opt-in, metadata-only Windows diagnostic.
- V1/V2 builds and noninteractive settings checks pass. Physical-key verification
  on the reported contact page is still pending and is not counted as a successful
  compatibility test. See [validation details](https://github.com/31916/ImeLayoutRouter/blob/V1/docs/browser-field-fix-2026-09-26.md).
- Use a single version label on the download page and installer filenames:
  `Ver1.1.1` / `Ver2.0.1`, and `ImeLayoutRouter-<version>-Setup.exe`.

## 2026-09-20 — V1 1.1.0 / V2 2.0.0

- Publish separate Japanese essentials (V1) and full (V2) installers on the
  Japanese/English website; retain the original application icon throughout.
- Both editions include the repaired direct-input/field-metadata routing engine,
  separate settings and installer identities, and startup ownership cleanup.
- V1 excludes advanced controls and runtime modules; V2 includes the controls below.
- Native Google Japanese/Swiss layout checks and installer lifecycle checks passed; browser
  fields, Microsoft Japanese, Chinese and Korean IME composition remain unverified.
  See [acceptance evidence](https://github.com/31916/ImeLayoutRouter/blob/V1/docs/acceptance-2026-09-20.md).

### V2 routing controls

- Wake on foreground/focus changes and refreshed field metadata; use a 50 ms
  routing fallback and isolate event delivery from slow accessibility providers.
- Reject stale focus generations before routing, including within one HWND.
- Add exact executable-path rules, exclusions and an optional allowlist default.
- Show observed layout/mode and pending, confirmed or suppressed routing reasons.
- Add opt-in, configurable pause/target/restore hotkeys with conflict reporting.
  Preserve manual layout choices until leaving the window or explicitly resuming.
- Add Japanese/English guided settings and a window-scoped, unsaved typing check.
- Migrate settings schemas 1/2 to 3; preserve existing choices and keep shortcuts off.
- Extend regression and noninteractive settings UI checks. Browser/CJK composition,
  real shortcut conflicts and actual latency still require interactive validation.

## 3.0.0-preview.1

- Optional routing for all enabled Japanese, Chinese and Korean IMEs.
- Make language-level routing explicit in settings and documentation.
- Read legacy v1 settings; save schema v2 atomically.
- Pause/resume, local diagnostic export and visible monitor failure reporting.
- Single-instance mutex; a second launch asks the first to open Settings.
- Ignore stale accessibility hints, including focus events within one HWND.
- Windows regression CI and manual package builds.
- Require the desktop test to own foreground focus; cancel on deactivation.

## 2.0.0-preview.1

- Select Japanese, Chinese regional variants and Korean IMEs.
- Restore native input without forcing Japanese conversion flags on other languages.

## 1.0.1 (repair implementation)

- Detect field-forced direct input even when Google IME still reports native.
- Reconcile persistent direct input and retry unconfirmed layout requests.
- Read both open state and conversion mode; preserve full-width Latin.
- Separate app/control changes from returning to a source IME.
- Bound native restoration and cross-process IME message waits.
- Add deterministic regression traces and read-only diagnostics.

The preview entries above are historical internal milestones. Public installers
are available only from https://31916.ch/IMELayoutRouter/; GitHub Releases is no
longer used. Browser/CJK acceptance remains follow-up work, not a completed check.

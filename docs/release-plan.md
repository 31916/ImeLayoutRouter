# Windows V1 Full distribution

The `V1` branch builds the former Full edition as IMELayoutRouter V1. The first installer for the renamed product is `ImeLayoutRouter-V1-Full-1.1.0-Setup.exe`.

## Windows package checks

1. Run the `Build distribution packages` workflow on the release commit. Use its verified Windows x64 installer and accompanying SHA-256 record.
2. Confirm the setup file, Windows Installed Apps and the installed executable show V1 Full 1.1.0. Run the UI smoke tests in Japanese and English.
3. Exercise the upgrade from the official Full 2.0.3 installer in the same Windows user profile. Verify the previous installation directory, startup registration and selected Chrome and Edge companion, and verify that installation leaves existing settings intact.
4. Confirm fresh installation, reinstall, uninstall and the single-instance behavior. Use the original application icon.
5. Report IME compatibility separately from package tests. See the [acceptance record](acceptance-2026-09-20.md) for the earlier Windows fixture checks.

## Website publication

Use the existing GitHub Pages site at [31916.ch/ime](https://31916.ch/ime/). Update the Japanese and English pages, their histories, the sharing cards, the approved installer list and checksums together. Use the actual publication date in Japan on the new row.

In the website checkout, use `python3 tools/stage-ime-v1-full.py path/to/ImeLayoutRouter-V1-Full-1.1.0-Setup.exe YYYY-MM-DD` with the downloaded CI checksum sidecar in the same directory. Commit the installer, checksum, page changes and retirements together.

Remove the retired Japanese essentials installers (1.1.0 through 1.1.3) from the website and its legacy aliases. Preserve the older Full installers needed for upgrade checks and retain the release articles as historical records. The new V1 Full installer has a distinct filename from the retired 1.1.0.

After deployment, fetch the new HTTPS download and compare it with the SHA-256 recorded by Windows CI. Check both product languages and confirm that the retired installer paths are no longer served.

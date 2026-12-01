# Defender Cab Verification Tool

<img width="1797" height="821" alt="DefendCabTool-v4 0" src="https://github.com/user-attachments/assets/6e067e71-6a48-4bd3-ae60-d21a872adede" />

A small Windows desktop utility that verifies the digital signatures of files contained inside Microsoft Defender CAB packages (files named like `defender-dism-*.cab`). The tool expands CAB archives, walks through the extracted files, and uses native WinTrust checks to report whether each file is signed and whether its signature is valid.

## Key Features

- Expand and verify contents of `defender-dism-*.cab` packages.
- Verify CABs found in the application folder or a user-selected folder.
- Open a single or multiple `.cab` via file picker and verify its contents.
- Per-file results shown in the UI and exportable to CSV.
- Generates timestamped logs in the `logs` folder.
- Added Website links for Microsoft Defender Anti-Virus Definitions*, Platform Updates and Security Center**.
- Added Website links for Feedback and Bug report purposes
- Now will only extract defender cabs, non-defender cabs will not be verified anymore.
- Now supports Themes for Dark and Light modes, but will default to system settings currently in use on PC.

*Will download the latest available definition exe file.

**There is no version of the Security Center to download for x86!

Please note - x64 and x86 versions are only available, as for ARM64 users please use the x64 version to extract defender cab.

## Supported Architectures

This release includes packages and support for the following architectures:

- `x64`
- `x86`

Please note - ARM64 build has been deprecated!

Use the appropriate exe files for the target architecture.

## Usage (GUI)

1. Click `Verify File` to choose a single or multiple `.cab` to expand and verify.
3. Click `Export CSV` after a run to save results to a CSV file.
4. Click `Open Logs` to view verification and cleanup logs in the `logs` folder.

## Building

- Requires Visual Studio 2022 or 2026 and .NET Framework 4.8.1.
- Open the solution and build normally.

## Cleanup on Exit

The application removes extracted files (the `defender-dism` folder) on exit and writes a `cleanup-YYYYMMDD-HHMMSS.log` file into the `logs` folder describing actions taken.

## License

See the `LICENSE` file in the repository for license details.

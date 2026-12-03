# Final release downloads

Open [GitHub Releases](https://github.com/gherrera1703/COMP312-8BIT-Runner/releases/latest) and expand **Assets**.

| Device | Download |
| --- | --- |
| Windows PC, 64-bit Intel/AMD | `8BitRunner-v1.0.0-Windows-x64.zip` |
| MacBook / Mac with Apple silicon or Intel | `8BitRunner-v1.0.0-macOS-Universal.zip` |

## Windows

1. Download the Windows ZIP and extract the entire folder.
2. Open the extracted folder and launch `8BitRunner.exe`.
3. Keep the executable together with its `_Data` directory, `UnityPlayer.dll`, and runtime files. Sending only the executable will not work.

## Mac

1. Download the macOS Universal ZIP and extract it using Archive Utility.
2. Open the extracted `8BitRunner.app`. You may move the complete app bundle into Applications.
3. This student release is not signed/notarized with an Apple Developer certificate. If macOS blocks opening it, verify that you downloaded it from this repository, then use **System Settings → Privacy & Security → Open Anyway** if offered. Only approve it if you trust the source.
4. The archive preserves executable permissions. If it says the application cannot be opened, extract the original release ZIP again with Archive Utility and preserve the complete `.app` bundle.

The Universal app contains both Apple silicon and Intel executable architectures. On December 2, 2026, Giancarlo confirmed that the Mac version worked and ran smoothly. This is a successful user-reported runtime check; exact hardware, macOS version, and class/course coverage were not recorded. See [testing results](TEST_RESULTS.md).

## Controls

- A/D or arrow keys: move.
- Space: jump.
- J: attack.
- E: collect the boss blood sample when prompted.
- Escape: pause.

Choose a class at the start. Collect all 100 coins and clear Stages 1–3 in the same mission to unlock Stage 4, The Vault. Its final room leads into Shu's mission, followed by the boss and laboratory ending. Continue Mission resumes saved progress on the same device.

The `SHA256SUMS.txt` release asset records checksums for the downloadable ZIPs. `BUILD_INFO.json` identifies the source commit and package targets. The source-code archives on the release page do not include built players.

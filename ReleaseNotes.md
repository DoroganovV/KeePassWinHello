# KeePassWinHello 3.3.4 (DoroganovV fork)

Merges fixes from the MJRT and cuprum-72 forks and adds key-retention hardening.

- Windows Hello prompt no longer stays behind other windows on non-English Windows: the dialog is found by window class instead of the localized "Windows Security" title (MJRT, upstream #163).
- Activate the KeePass window that owns the prompt before Windows Hello is shown; restore KeePass to the foreground afterwards without un-minimizing it (cuprum-72, upstream #86, #107). The MJRT forced-foreground of the Hello dialog, which cuprum-72 removed, is kept as a fallback.
- Handle `WINBIO_E_INVALID_TICKET` (0x80098044) without dropping the stored key (MrSco/MJRT, upstream #113, #120).
- Saved key expiration is no longer reset on every database lock (cuprum-72).
- Transient Windows Hello failures (biometric service / TPM errors, Hello temporarily unavailable) no longer delete the stored key; the error is shown and the master password can be typed instead. The key is still removed when its data cannot be decrypted (`NTE_BAD_DATA`).
- Update check points to this fork; `keepass.version` fixed (it had merge-conflict markers in cuprum-72).

## cuprum-72 3.3.2 / 3.3.3

- Fix #107: preserve the KeePass main-window state after successful Windows Hello authentication.
- Fix #86: wait until the normal `KeyPromptForm` is shown before starting Windows Hello, making its owner visible and active.
- Remove global foreground permission, synthetic Alt input, forced restore/minimize calls and localized global searches for the Windows Security dialog.
- Make `UIContextManager` context mutations thread-safe and disposal idempotent.

# [KeePassWinHello 3.3](https://github.com/sirAndros/KeePassWinHello/releases/tag/v3.3)

Fixed following issues:

- Force keys revoking confirmation: now all settings able to be approved by "OK" or canceled.
- Show visually when keys will be removed.
- fix [#93](https://github.com/sirAndros/KeePassWinHello/issues/93) - retry `WINBIO_E_DATA_PROTECTION_FAILURE`
- fix [#92](https://github.com/sirAndros/KeePassWinHello/issues/92) - force set non-secure desktop to find and close warning from KeePass related to escaping from a secure desktop to make it possible to prompt WinHello (it can't be run on secure desktop)
- fix [#97](https://github.com/sirAndros/KeePassWinHello/issues/97) - fix accessing a main KeePass window handle from different thread
- fix [#48](https://github.com/sirAndros/KeePassWinHello/issues/48) - using nearest keepass window as parent to attach (instead of main window)
- fix [#54](https://github.com/sirAndros/KeePassWinHello/issues/54) - using nearest keepass window as parent to attach (instead of main window)

- *lower probability of [#25](https://github.com/sirAndros/KeePassWinHello/issues/25): Windows Hello Prompt Hidden*
- *lower probability of [#86](https://github.com/sirAndros/KeePassWinHello/issues/86): Windows Hello window not in focus when KeePass opened through a shortcut*

Also check out the security notice: https://github.com/sirAndros/KeePassWinHello/tree/b168c5a0847ff6192ea08e92dd3cc9bf458b2ef3?tab=readme-ov-file#security-notice

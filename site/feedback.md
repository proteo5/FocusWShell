---
layout: default
lang: en
ref: feedback
title: Feedback and privacy
permalink: /feedback/
---

# Feedback and privacy

## Report a problem

Open an issue at [github.com/proteo5/FocusWShell/issues](https://github.com/proteo5/FocusWShell/issues). It helps a lot to include:

- **The version:** the first line of the tray menu or General → About, for example *FocusWShell 0.10.0-alpha*.
- **Your monitors:** how many, which one is the main one, their resolution and scaling (Settings → System → Display).
- **What you did and what happened,** step by step.
- **`errors.log`,** if it exists, in `%LOCALAPPDATA%\FocusWShell`. If an app came to the focus by itself or the deck on the network disconnects, `diag.log`, in the same folder, helps too. Look through it before you attach it: it has app names, and the names and local addresses of your paired devices.

If your windows end up somewhere strange, <kbd>Ctrl</kbd>+<kbd>Alt</kbd>+<kbd>Shift</kbd>+<kbd>Backspace</kbd> puts them all back.

You can write in English or Spanish.

## Ideas

Ideas are just as welcome, in the same place. What helps most is what you were trying to do and where FocusWShell got in the way.

## Privacy

- FocusWShell runs **only on your PC**. It doesn't connect to the internet, has no account and sends no telemetry. The only exception you choose: with the [deck on the network]({{ '/deck-network/' | relative_url }}) on, it listens on your local network for the devices you paired.
- It reads window titles and app names to show them in the deck and to recognize your apps.
- Browser tab titles are read only while the *Pages* list is on screen, and are never saved.
- Everything it remembers is in `%LOCALAPPDATA%\FocusWShell`, as plain files you can read or delete. `diag.log` (1 MB at most) notes when an app goes to the focus from the taskbar, Alt+Tab or task view, what is tapped on the deck on the network, its connections, and the minimum sizes of some apps. It has app names, not window titles, and it is never sent anywhere.

FocusWShell is open source under the [Apache 2.0 license](https://github.com/proteo5/FocusWShell/blob/main/LICENSE).

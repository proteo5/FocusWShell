---
layout: default
lang: en
ref: deck-network
title: Deck on the network
permalink: /deck-network/
---

# Deck on the network

Use the deck from a tablet or a phone on your local network, without Apollo. FocusWShell serves the deck as a web page: you open it in the tablet's browser and tap, and FocusWShell does the same as with the deck on the PC. It works the same on Android and on iPad, with nothing to install on the tablet.

It's **off** until you turn it on, and it only answers the devices you pair.

## Turn it on and pair a tablet

1. In the main window, open **Deck on the network** and turn on **Serve the deck on the local network**.
2. The first time, Windows may ask for Firewall permission. Allow **private networks** only.
3. It only listens on networks that Windows marks as **private** (or domain). If your home Wi-Fi is marked as public, the section says so and has a button to the Windows network settings: open your network and choose **Private network**. The deck starts listening by itself.
4. Tap **Pair**. A QR code and a 6-digit code appear; they work once and expire in 5 minutes.
5. On the tablet (on the same Wi-Fi), scan the QR code with the camera, or open the address shown and type the code. Give the device a name and tap **Pair**.
6. The deck opens. Add it to the home screen from the browser menu, so it opens straight into the deck next time.

The tablet stays paired. To remove it, tap **Remove** next to it in **Deck on the network**: it is disconnected at once.

## What it does

The same as the deck on the PC, with every monitor at once:

- **Left:** the app in focus, with the panel it comes from (and, if you type in another one, that app next to it, with a white border), **Previous**, **To panel**, **Free all** (it asks for a second tap), and the modes **Move…**, **Pin…**, **Minimize…**, **Fullscreen…** and **Close…**. Below, the **main screen layout** (tap a column to turn it on or off; press and hold to reset the width; under its name, its share of the monitor) and **System**: keep the PC's screen on, the mouse to the focus app and, after a Free all, **Rearrange all**.
- **Right:** each monitor with its panels, and below, **Free** and **🗂 Pages**. Each panel header has its presentation (▦ ⧉ ☰, and ⛶ outside the main screen) and, in tabs, ◀ ▶.
- **Tap an app** to bring it to the focus. In a panel in tabs, tapping a hidden tab shows it in its panel; a closed pinned app opens in its panel; a free one comes to the front.
- **Move…:** tap the app, then the panel where it goes, the focus, or **Free** to free it. To move several, tap more apps of the same panel, or **All** in its header: they move together. A panel where the app does not fit is dimmed and says why. If an app is already in a panel where it does not fit, the panel’s header shows ⚠: tap it to move the app.
- **Pin…:** tap apps to pin or unpin them in their panel; tap **Pin…** again to finish.
- **Minimize…** and **Close…:** tap one app; the mode turns off by itself. A minimized app stays in its panel, and minimizing it again brings it back. Closing works like its ✕: if it has unsaved work, it asks on the PC.
- **Fullscreen…:** tap an app and, if you have more than one monitor, the monitor where it goes fullscreen. To take it out, tap it in the focus, or tap **To panel**.
- **⛶** (at the top) puts the page in fullscreen on the tablet, and takes it out.

In landscape it uses two columns, like the deck on the PC; on a phone or a tablet in portrait, one.

The power buttons (lock, sleep, restart, shut down) are not on the network: use the deck on the PC for those. Neither is each app's long-press menu; what it does is in the modes.

## Browser pages

**🗂 Pages** only appears if you turn on **Show the browser pages** in **Deck on the network**. It's off by default because the page titles travel over your network without encryption. Private windows never show their titles.

## Keep the screen on

For now the page can't keep the tablet's screen on (browsers only allow it over an encrypted connection). Raise the screen timeout in the tablet's settings.

## When the PC turns off or sleeps

If the PC sleeps, shuts down, restarts, you sign out, or FocusWShell is closed, the tablet shows a black screen that says why. If the PC disappears without warning (the power went out, the Wi-Fi dropped), it notices within a few seconds: first the deck dims, with a **Reconnecting…** notice at the top, and after 10 more seconds it says **No connection to the PC**. A short Wi-Fi drop goes away by itself, without covering the deck. When it does cover it, it's so you don't tap buttons that would get nowhere.

Leave the page open: it keeps trying by itself, and when the PC is back (after turning it on, you have to sign in to Windows), the deck comes back on its own. When you wake the tablet or come back to the page, it tries right away; **Retry now** does the same.

Don't reload the page while the PC is off: the browser would show its own error page, and that page doesn't retry. If the browser closed the page, open the deck's address again once the PC is on: the tablet stays paired.

## If the tablet doesn't connect

- **Is the network private?** The section **Deck on the network** says so if Windows marks it as public.
- **The Windows Firewall** must allow FocusWShell on **private** networks. If you first turned it on while the network was marked as public, Windows allowed it for public networks only, and doesn't ask again. Fix it in **Control Panel → Windows Defender Firewall → Allow an app or feature…**: tap **Change settings**, find **focuswshell.exe** and check **Private** (uncheck **Public**). Or, in PowerShell as administrator:

  ```powershell
  Get-NetFirewallRule -DisplayName 'focuswshell.exe' | Set-NetFirewallRule -Profile Private
  ```
- **Same Wi-Fi:** the tablet must be on the same network as the PC.

## Privacy and security

- FocusWShell doesn't connect to the internet. With the deck on the network on, it listens on your local network, on port 8765, and only for the devices you paired.
- It only listens on networks that Windows marks as private or domain, never on a public one (a café, an airport), and only answers addresses of the local network.
- After 5 wrong pairing codes, the code is cancelled, and that address has to wait 10 minutes.
- It only accepts requests from its own page: another website open on the tablet can't talk to your PC.
- Each device has its own key, which only the device keeps. Removing it cuts it off at once.
- If you lock the PC, the tablet locks too: it stops showing your apps and pages, and can't do anything. When you unlock the PC, the deck comes back by itself. The tablet never unlocks the PC.
- The connection is not encrypted (plain HTTP). Use it on a network you trust, such as your home Wi-Fi.

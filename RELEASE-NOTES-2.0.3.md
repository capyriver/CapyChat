# CapyChat.ai 2.0.3 — Windows x64

## English
- **Fixed: a service stayed on “Connecting…” forever after the browser sign-in.** mcp-remote drops everything it receives while the sign-in is in progress, so the app's first `initialize` was lost. The app now repeats it every 10 seconds until the service answers.
- **A real “connected” page after signing in.** Instead of mcp-remote's plain “return to the CLI” text, the browser lands on a CapyChat page that follows the connection live (“Connecting Vercel…” → “Vercel is connected to CapyChat AI · Tools: N”), and the app window comes back to the front. The page runs on 127.0.0.1 only and never sees the OAuth code.
- **Soup progress is readable.** Table borders and bar characters from `soup doctor` and downloads are removed; the status line under the input box stays on one line.

## Русский
- **Исправлено: после входа в браузере сервис бесконечно висел на «Подключение…».** Пока идёт вход, mcp-remote выбрасывает всё, что ему присылают, и первый `initialize` терялся. Теперь приложение повторяет его каждые 10 секунд, пока сервис не ответит.
- **Нормальная страница после входа.** Вместо голого текста mcp-remote «return to the CLI» браузер открывает страницу CapyChat, которая показывает подключение вживую («Подключаю Vercel…» → «Vercel подключён к CapyChat AI · Инструментов: N»), а окно приложения выходит на передний план. Страница работает только на 127.0.0.1 и не видит OAuth-код.
- **Прогресс Soup читается.** Рамки таблиц и полосы из `soup doctor` и загрузок убраны, строка статуса под полем ввода — в одну строку.

## 简体中文
- **修复**：浏览器登录后服务一直显示“正在连接…”。现在应用会每 10 秒重发 `initialize`，直到服务响应。
- **登录后显示 CapyChat 页面**，实时显示连接状态，并把应用窗口切回前台。
- **Soup 进度文字更清晰**，去除了表格边框字符。

## Қазақша
- **Түзетілді**: браузерде кіргеннен кейін қызмет «Қосылуда…» күйінде шексіз тұрып қалатын. Енді қолданба `initialize` сұрауын қызмет жауап бергенше әр 10 секунд сайын қайталайды.
- **Кіруден кейін CapyChat беті** қосылымды тікелей көрсетеді және қолданба терезесін алдыңғы қатарға шығарады.
- **Soup барысы оқылады**: кесте жиектері алынды.

## Install
Download `CapyChat.ai-2.0.3-win-x64-portable.zip`, extract the whole folder, and run `CapyChatAI.exe` (keep the `runtime` folder next to it). SHA-256 is in `SHA256SUMS-2.0.3.txt`. Your chats and settings in `%LOCALAPPDATA%\CapyChat AI` are kept.

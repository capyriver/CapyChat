# CapyChat.ai 2.0.2 — Windows x64

## English
- **Fixed: MCP connectors failed with “Connection not finished” in 2.0.1.** The release zip was missing npm's `@tufjs/models` package (a `**/models/` ignore rule meant for model weights also caught it), so the bundled `npx` could not start `mcp-remote` for any remote service. The runtime is complete again, and the release build now runs a real package through the bundled `npx` before publishing.
- **Clearer connection errors.** When an MCP server stops, the app now shows its real reason (for example “Cannot find module …”) with tokens and query strings removed, instead of a generic message.
- Everything from 2.0.1 is included: the connector gallery with 66 services, the Soup tab and the load panel.

## Русский
- **Исправлено: в 2.0.1 подключения MCP заканчивались ошибкой «Подключение не завершено».** В архиве не хватало npm-пакета `@tufjs/models` (его задело правило `**/models/`, рассчитанное на веса моделей), поэтому встроенный `npx` не мог запустить `mcp-remote` ни для одного удалённого сервиса. Runtime снова полный, а сборка релиза теперь перед публикацией запускает настоящий пакет через встроенный `npx`.
- **Понятные ошибки подключения.** Если MCP-сервер завершился, приложение показывает настоящую причину (например «Cannot find module …»), без токенов и параметров ссылок, вместо общей фразы.
- Всё из 2.0.1 на месте: галерея из 66 сервисов, вкладка Soup и панель нагрузки.

## 简体中文
- **修复：2.0.1 中 MCP 连接失败并提示“连接未完成”。** 发布包缺少 npm 的 `@tufjs/models` 包，导致内置 `npx` 无法启动 `mcp-remote`。现已修复，发布前会通过内置 `npx` 实际运行一个包进行检查。
- **更清晰的连接错误**：MCP 服务器退出时显示真实原因（已去除令牌）。

## Қазақша
- **Түзетілді: 2.0.1 нұсқасында MCP қосылымдары «Қосылым аяқталмады» қатесімен тоқтайтын.** Архивте npm-нің `@tufjs/models` пакеті жоқ болды, сондықтан кірістірілген `npx` `mcp-remote` іске қоса алмады. Енді runtime толық, ал шығарылым алдында кірістірілген `npx` арқылы нақты пакет тексеріледі.
- **Түсінікті қосылым қателері**: MCP сервері тоқтаса, нақты себебі көрсетіледі (токендерсіз).

## Install
Download `CapyChat.ai-2.0.2-win-x64-portable.zip`, extract the whole folder, and run `CapyChatAI.exe` (keep the `runtime` folder next to it). SHA-256 is in `SHA256SUMS-2.0.2.txt`. Your chats and settings in `%LOCALAPPDATA%\CapyChat AI` are kept.

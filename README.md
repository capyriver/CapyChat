# CapyChat AI

![CapyChat AI icon](src/capychat-logo.png)

**A local AI chat for Windows.** Version 2.0.0 is the first release under the new name (the project was previously called NORA, last version 4.0.2). It has an interface rewritten from scratch and CapyBrowser built in for web access.

[English](#english) · [Русский](#русский) · [简体中文](#简体中文) · [Қазақша](#қазақша)

---

## English

### What is new in 2.0.0
- **New interface, written from scratch.** It has a chat history sidebar grouped by date, a centered conversation, a rounded input box, a model menu, and settings in one window. Dark, light and system themes are available.
- **Four complete languages:** Russian, English, Simplified Chinese and Kazakh. Messages sent by the app core (errors, statuses, permission requests, model and service descriptions) are translated too. `tools/check-i18n.cjs` fails the build if any string is missing in any language.
- **CapyBrowser replaces the old embedded browser.** The app installs it with `uv tool install` (the same steps as `irm capybrowser.pages.dev | iex`), connects it as an MCP server and sends all of the agent's browser actions through it: `web_search`, `open_url`, `click`, `type_text`, `scroll`, `go_back`. Connectors from `capy.yaml` are reachable through `list_connectors`, `find_tools` and `call_tool`.
- **New name and icon everywhere:** the window, the EXE (`CapyChatAI.exe`), dialogs and messages. Data in `%LOCALAPPDATA%\NORA` is moved once to `%LOCALAPPDATA%\CapyChat AI`. It is never deleted.

### Models: what they are
| Label | What it is |
| --- | --- |
| CapyRiver Core 2B | A quantized upstream base model (Qwen3.5-2B, Q4_K_M). It was not trained by CapyRiver. |
| CapyRiver Core 4B | An upstream 4B base plus the CapyRiver LoRA adapter. Upstream licenses are kept. |

Faster quantized inference changes speed, not what the model knows.

### Build
```
build-windows.cmd
```
The script extracts the core's text, checks all four languages, builds `src/ui.html` from `src/ui/`, then publishes `publish\CapyChatAI.exe`. Keep `publish\runtime` next to the EXE. It needs the .NET 8 SDK.

---

## Русский
- Интерфейс написан с нуля: история чатов слева по датам, лента по центру, поле ввода, меню моделей, настройки в одном окне, тёмная, светлая и системная тема.
- Четыре полных языка: русский, английский, китайский и казахский. Переводятся и сообщения ядра.
- Старый встроенный браузер заменён на CapyBrowser: установка, подключение и подсказки по работе собраны в одном окне.
- Модель 2B — квантованная upstream-база, её не обучал CapyRiver. Модель 4B — upstream-база плюс адаптер CapyRiver.

## 简体中文
- 全新从零编写的界面：按日期分组的聊天记录、居中的对话区、圆角输入框、模型菜单、统一的设置窗口，支持深色、浅色和跟随系统主题。
- 完整支持四种语言：俄语、英语、简体中文和哈萨克语，应用内核发出的消息也会被翻译。
- 内置 CapyBrowser 取代旧的嵌入式浏览器，为模型提供网络访问。

## Қазақша
- Интерфейс нөлден жазылды: сол жақта күн бойынша топталған чаттар тарихы, ортада хат алмасу, енгізу өрісі, модельдер мәзірі, бір терезедегі баптаулар, қараңғы, ашық және жүйелік тақырып.
- Төрт толық тіл: орыс, ағылшын, қытай және қазақ. Қолданба ядросының хабарламалары да аударылады.
- Ескі кірістірілген браузердің орнына CapyBrowser келді. Ол модельге интернетке қол жеткізу береді.

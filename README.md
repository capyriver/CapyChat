<p align="center">
  <img src="assets/banner.svg" width="100%" alt="CapyChat.ai: local AI chat for Windows" />
</p>

<p align="center">
  A local AI chat for Windows that runs models on your own PC.<br />
  A clean, familiar chat interface. Four languages. Web access through CapyBrowser. Chats stay on your computer.
</p>

<p align="center">
  <a href="https://github.com/capyriver/CapyChat.ai/releases/latest"><img src="assets/icons/capy-rocket.svg" width="30" height="30" alt="" /> Download</a>
  &nbsp;·&nbsp;
  <a href="#features"><img src="assets/icons/capy-bolt.svg" width="30" height="30" alt="" /> Features</a>
  &nbsp;·&nbsp;
  <a href="#capybrowser"><img src="assets/icons/capy-globe.svg" width="30" height="30" alt="" /> CapyBrowser</a>
  &nbsp;·&nbsp;
  <a href="#models"><img src="assets/icons/capy-box.svg" width="30" height="30" alt="" /> Models</a>
  &nbsp;·&nbsp;
  <a href="#faq"><img src="assets/icons/capy-question.svg" width="30" height="30" alt="" /> FAQ</a>
  &nbsp;·&nbsp;
  <a href="https://github.com/capyriver"><img src="assets/icons/capy-heart.svg" width="30" height="30" alt="" /> CapyRiver</a>
  &nbsp;·&nbsp;
  <a href="https://t.me/CapyRiver"><img src="assets/icons/capy-plane.svg" width="30" height="30" alt="" /> Telegram</a>
</p>

<p align="center">
  <img src="assets/tagline.svg" width="720" alt="Local AI chat · Russian, English, Chinese, Kazakh · Web access through CapyBrowser · Chats stay on your computer" />
</p>

<p align="center">
  <img src="assets/icons/capy-globe.svg" width="30" height="30" alt="" align="absmiddle" /> <a href="#en"><b>English</b></a> &nbsp;·&nbsp; <a href="#ru"><b>Русский</b></a> &nbsp;·&nbsp; <a href="#zh"><b>简体中文</b></a> &nbsp;·&nbsp; <a href="#kk"><b>Қазақша</b></a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/version-2.0.4-D98A3D?style=flat-square" alt="Version 2.0.4" />
  <img src="https://img.shields.io/badge/Windows-10%20%C2%B7%2011%20x64-D98A3D?style=flat-square" alt="Windows 10 and 11, x64" />
  <img src="https://img.shields.io/badge/.NET-8-D98A3D?style=flat-square" alt=".NET 8" />
  <img src="https://img.shields.io/badge/UI-RU%20%C2%B7%20EN%20%C2%B7%20ZH%20%C2%B7%20KK-D98A3D?style=flat-square" alt="Interface in Russian, English, Chinese and Kazakh" />
  <img src="https://img.shields.io/badge/MCP-ready-D98A3D?style=flat-square" alt="MCP ready" />
</p>

---

<a id="en"></a>

## English

### <img src="assets/icons/capy-rocket.svg" width="28" height="28" alt="" align="absmiddle" /> Your first three chats

**What it does:** CapyChat.ai is the desktop chat interface; the model you choose supplies the answers. Start with a text-only task before connecting more tools.

**Quick start:** For an offline chat, finish downloading Core 2B, then ask it to turn a short note into three bullet points.

**Try it:** For a file task, attach a text file or PDF and ask for a checklist. A vision-capable model is needed for images. For a web task, connect CapyBrowser in the sidebar, enable Agent and ask for a link to the official Python documentation.

**Good to know:** Blank window? Check WebView2. Missing engine? Re-extract the full ZIP, including `runtime`. If the model won't load, check disk space and try Core 2B or a compatible GGUF on CPU. Core 4B requires compatible NVIDIA hardware.

<p align="center"><img src="assets/screens/chat-en-dark.png" width="100%" alt="CapyChat.ai in English, dark theme: a chat with a Python answer, a code block, a table and a file" /></p>

### <img src="assets/icons/capy-window.svg" width="40" height="40" alt="" align="absmiddle" /> What is it?

CapyChat.ai is a desktop chat app for Windows. You pick a model, it downloads once, and from then on it answers on your own computer. There is no account and no paid API. The interface follows the layout you already know from popular AI chats: history on the left, the conversation in the middle, one input box at the bottom.

When the model needs the internet, CapyChat.ai uses **[CapyLab](https://github.com/capyriver/CapyLab)**. It searches the web, opens pages and clicks or types in your own Chrome, Edge or Brave.

<a id="features"></a>

### <img src="assets/icons/capy-bolt.svg" width="40" height="40" alt="" align="absmiddle" /> Features

- **Familiar chat:** history grouped by date, search, rename and delete with undo. Markdown answers with code blocks, a copy button and tables. Like/dislike feedback, and a log of what the agent actually did.
- **Saved locally and automatically:** every chat, draft and setting is kept in `%LOCALAPPDATA%\CapyChat AI`. Nothing is sent anywhere unless you connect a service.
- **Model catalog:** GGUF models with SHA-256 checks, AirLLM, LoRA adapters and the two CapyRiver models. Engines: llama.cpp (GPU or CPU), AirLLM, PEFT/CUDA, or your local LM Studio server.
- **CapyChat Agent:** one agent with built-in skills and profiles. Three answer modes: quick, short reasoning, auto actions.
- **You stay in control:** three access levels (always ask, ask if risky, don't ask) and an inline permission card for every risky action.
- **Connections (MCP):** GitHub, Notion, Linear, Jira/Confluence, Sentry, Hugging Face, DeepWiki, Microsoft Learn, Cloudflare, Context7, memory and file servers. You can also search the official MCP registry or import your own JSON.
- **Work with files:** text, code, PDF, DOCX, PPTX, XLSX, ZIP and images (with a vision model). A public GitHub repository can be added as read-only context, and a web page can be read into the chat.
- **Tools:** Ruff and Bandit checks for Python, video frame analysis, MP4 slideshows with FFmpeg, ZIP export of answers.
- **Four complete languages:** Russian, English, Simplified Chinese and Kazakh. Messages from the app core and native Windows dialogs are translated too, not only the buttons.
- **Themes:** dark, light or follow Windows.

<a id="quick-start"></a>

### <img src="assets/icons/capy-rocket.svg" width="40" height="40" alt="" align="absmiddle" /> Quick start

1. Download **[CapyChat.ai-2.0.4-win-x64-portable.zip](https://github.com/capyriver/CapyChat.ai/releases/download/v2.0.4/CapyChat.ai-2.0.4-win-x64-portable.zip)** (117 MiB).
2. Extract the **whole** folder and run `CapyChatAI.exe`. Keep the `runtime` folder next to it.
3. Click the model name at the top → **All models…** → download one. **CapyRiver Core 2B** is a good first choice for most PCs.
4. Type your question. That's it.

Check the download (PowerShell):

```powershell
Get-FileHash .\CapyChat.ai-2.0.4-win-x64-portable.zip -Algorithm SHA256
# 5bf22cf0ea538c7fb9ff7ac18ff4b6f5cb8806a77582f5929efafe0917ae001f
```

<a id="capybrowser"></a>

### <img src="assets/icons/capy-globe.svg" width="40" height="40" alt="" align="absmiddle" /> Web access with CapyBrowser

Open **CapyBrowser** in the sidebar. The window guides you through three steps:

| Step | What happens |
|---|---|
| **1. Install** | For a manual install, use the [CapyLab quick start](https://github.com/capyriver/CapyLab#quick-start). The old web installer is no longer available. |
| **2. Connect** | CapyChat.ai starts the `capybrowser` MCP server and gives its tools to the model. |
| **3. Ask** | Turn on **Agent** under the input box and write normally. The model calls `web_search` → `open_url` → `click` / `type_text` in your browser. |

Mail, GitHub, files and any other MCP server go into `capy.yaml`. The model finds them with `find_tools` and runs them with `call_tool`. Passwords and confirmation codes are always typed by you.

<a id="models"></a>

### <img src="assets/icons/capy-box.svg" width="40" height="40" alt="" align="absmiddle" /> Models: what they really are

| Name in the app | What it is |
|---|---|
| **CapyRiver Core 2B** | A quantized upstream base model (Qwen3.5-2B, Q4_K_M, about 1.3 GB). It was **not** trained by CapyRiver. |
| **CapyRiver Core 4B** | An upstream 4B base plus the CapyRiver LoRA adapter. It needs a compatible NVIDIA GPU. Upstream licenses are kept. |
| **Catalog models** | Third-party GGUF weights, downloaded from their original sources and checked with SHA-256. |

Faster, quantized inference changes speed, not what a model knows. Small local models can be wrong, so check important answers.

### <img src="assets/icons/capy-shield.svg" width="40" height="40" alt="" align="absmiddle" /> Privacy and safety

- Chats, settings and models are stored only on your PC.
- A connection to an MCP service, LM Studio, a model download or a web page sends that request to that destination. Nothing else leaves the computer.
- Tokens are never stored in chats or in JSON; MCP secrets must be `${ENV_NAME}` references.
- Moving from NORA: existing data in `%LOCALAPPDATA%\NORA` is moved once to `%LOCALAPPDATA%\CapyChat AI` and never deleted.

<a id="faq"></a>

### <img src="assets/icons/capy-question.svg" width="40" height="40" alt="" align="absmiddle" /> FAQ

<details><summary><b>What do I need?</b></summary>

Windows 10 or 11 (x64), the Microsoft Edge WebView2 runtime (already part of Windows 11) and disk space for the model you choose. A GPU is optional; CapyRiver Core 4B needs NVIDIA.
</details>

<details><summary><b>Does it work offline?</b></summary>

Yes, after a model is downloaded. Only optional features (CapyBrowser, MCP services, reading a web page) use the internet.
</details>

<details><summary><b>Was this called NORA?</b></summary>

Yes. CapyChat.ai 2.0.0 is the first release under the new name; the last NORA build was 4.0.2. Old builds are kept in the releases as “legacy”.
</details>

### <img src="assets/icons/capy-terminal.svg" width="40" height="40" alt="" align="absmiddle" /> Build from source

```powershell
build-windows.cmd
```

The script extracts the core's texts, checks all four languages (`tools/check-i18n.cjs` fails on any missing string), builds the interface from `src/ui/` into `src/ui.html`, and publishes `publish\CapyChatAI.exe`. It needs the .NET 8 SDK.

### <img src="assets/icons/capy-doc.svg" width="40" height="40" alt="" align="absmiddle" /> Licenses

Third-party notices are in [THIRD-PARTY.txt](THIRD-PARTY.txt), [THIRD-PARTY-MCP.txt](THIRD-PARTY-MCP.txt) and [licenses/](licenses). Model weights keep their upstream licenses.

---

<a id="ru"></a>

## Русский

### <img src="assets/icons/capy-rocket.svg" width="28" height="28" alt="" align="absmiddle" /> Три первых сценария

**Что это:** CapyChat.ai даёт интерфейс чата, а на вопросы отвечает выбранная модель. Начни с обычной текстовой задачи, прежде чем подключать инструменты.

**Быстрый старт:** Скачай Core 2B и попроси превратить короткую заметку в три пункта. После загрузки модели это можно сделать офлайн.

**На практике:** Приложи текст или PDF и попроси составить чек-лист. Для картинок нужна модель с поддержкой зрения. Для веб-задачи подключи CapyBrowser в боковом меню, включи «Агент» и попроси дать ссылку на официальную документацию Python.

**Что важно:** Пустое окно? Проверь WebView2. Не найден движок? Распакуй ZIP целиком вместе с `runtime`. Не загружается модель? Проверь место на диске и попробуй Core 2B или совместимую GGUF-модель на CPU. Для Core 4B нужна совместимая NVIDIA.

<p align="center"><img src="assets/screens/chat-ru-dark.png" width="100%" alt="CapyChat.ai на русском, тёмная тема: чат с ответом на Python, блоком кода, таблицей и файлом" /></p>

### <img src="assets/icons/capy-window.svg" width="40" height="40" alt="" align="absmiddle" /> Что это?

CapyChat.ai — чат с ИИ для Windows. Вы выбираете модель, она скачивается один раз и дальше отвечает прямо на вашем компьютере. Без аккаунта и платных API. Интерфейс устроен привычно, как в популярных ИИ-чатах: история слева, переписка по центру, одно поле ввода внизу.

Когда модели нужен интернет, CapyChat.ai использует **[CapyLab](https://github.com/capyriver/CapyLab)**. Он ищет в сети, открывает страницы, нажимает кнопки и вводит текст в вашем Chrome, Edge или Brave.

### <img src="assets/icons/capy-bolt.svg" width="40" height="40" alt="" align="absmiddle" /> Возможности

- **Привычный чат:** история по датам, поиск, переименование, удаление с отменой. Ответы в Markdown с блоками кода, кнопкой «Копировать» и таблицами. Оценки ответов и журнал реальных действий агента.
- **Всё сохраняется локально и само:** чаты, черновики и настройки лежат в `%LOCALAPPDATA%\CapyChat AI`. Ничего не уходит в сеть, пока вы сами не подключите сервис.
- **Каталог моделей:** GGUF с проверкой SHA-256, AirLLM, LoRA-адаптеры и две модели CapyRiver. Движки: llama.cpp (видеокарта или процессор), AirLLM, PEFT/CUDA или ваш локальный LM Studio.
- **CapyChat Агент:** один агент со встроенными навыками и профилями. Три режима: быстрый ответ, короткое рассуждение, автодействия.
- **Контроль за вами:** три уровня доступа (всегда спрашивать, спрашивать о рискованном, без вопросов) и карточка подтверждения на каждое рискованное действие.
- **Подключения (MCP):** GitHub, Notion, Linear, Jira/Confluence, Sentry, Hugging Face, DeepWiki, Microsoft Learn, Cloudflare, Context7, память и файлы. Также поиск по официальному реестру MCP и импорт своего JSON.
- **Работа с файлами:** текст, код, PDF, DOCX, PPTX, XLSX, ZIP и картинки (с vision-моделью). Публичный репозиторий GitHub можно подключить как контекст только для чтения, а веб-страницу — прочитать прямо в чат.
- **Инструменты:** проверка Python через Ruff и Bandit, разбор кадров видео, MP4-слайд-шоу через FFmpeg, ZIP с ответами.
- **Четыре полных языка:** русский, английский, китайский и казахский. Переводятся не только кнопки, но и сообщения ядра и системные окна Windows.
- **Темы:** тёмная, светлая или как в Windows.

### <img src="assets/icons/capy-rocket.svg" width="40" height="40" alt="" align="absmiddle" /> Быстрый старт

1. Скачайте **[CapyChat.ai-2.0.4-win-x64-portable.zip](https://github.com/capyriver/CapyChat.ai/releases/download/v2.0.4/CapyChat.ai-2.0.4-win-x64-portable.zip)** (117 МиБ).
2. Распакуйте папку **целиком** и запустите `CapyChatAI.exe`. Папка `runtime` должна лежать рядом.
3. Нажмите на название модели вверху → **Все модели…** → скачайте одну. Для большинства ПК подойдёт **CapyRiver Core 2B**.
4. Напишите вопрос. Готово.

Проверка файла (PowerShell):

```powershell
Get-FileHash .\CapyChat.ai-2.0.4-win-x64-portable.zip -Algorithm SHA256
# 5bf22cf0ea538c7fb9ff7ac18ff4b6f5cb8806a77582f5929efafe0917ae001f
```

### <img src="assets/icons/capy-globe.svg" width="40" height="40" alt="" align="absmiddle" /> Интернет через CapyBrowser

Откройте **CapyBrowser** в боковой панели. Окно проведёт через три шага:

| Шаг | Что происходит |
|---|---|
| **1. Установка** | Для ручной установки используй [инструкцию CapyLab](https://github.com/capyriver/CapyLab#quick-start). Старый веб-установщик больше недоступен. |
| **2. Подключение** | CapyChat.ai запускает MCP-сервер `capybrowser` и передаёт модели его инструменты. |
| **3. Вопрос** | Включите **Агент** под полем ввода и пишите как обычно. Модель сама вызывает `web_search` → `open_url` → `click` / `type_text` в вашем браузере. |

Почту, GitHub, файлы и любые другие MCP-серверы добавьте в `capy.yaml`. Модель найдёт их через `find_tools` и вызовет через `call_tool`. Пароли и коды подтверждения всегда вводите вы.

### <img src="assets/icons/capy-box.svg" width="40" height="40" alt="" align="absmiddle" /> Модели: что это на самом деле

| Название в приложении | Что это |
|---|---|
| **CapyRiver Core 2B** | Квантованная upstream-база (Qwen3.5-2B, Q4_K_M, около 1,3 ГБ). CapyRiver её **не** обучал. |
| **CapyRiver Core 4B** | Upstream-база 4B плюс LoRA-адаптер CapyRiver. Нужна совместимая видеокарта NVIDIA. Лицензии upstream сохранены. |
| **Модели каталога** | Сторонние GGUF-веса из первоисточников, проверка SHA-256. |

Ускорение и квантование меняют скорость, а не знания модели. Маленькие локальные модели ошибаются, поэтому важное лучше проверять.

### <img src="assets/icons/capy-shield.svg" width="40" height="40" alt="" align="absmiddle" /> Приватность и безопасность

- Чаты, настройки и модели хранятся только на вашем ПК.
- Подключение к MCP-сервису, LM Studio, загрузка модели или чтение страницы отправляют запрос только туда. Больше ничего с компьютера не уходит.
- Токены не сохраняются ни в чатах, ни в JSON; секреты MCP — только ссылки `${ENV_NAME}`.
- Переход с NORA: данные из `%LOCALAPPDATA%\NORA` один раз переносятся в `%LOCALAPPDATA%\CapyChat AI` и не удаляются.

### <img src="assets/icons/capy-question.svg" width="40" height="40" alt="" align="absmiddle" /> Вопросы и ответы

<details><summary><b>Что нужно для работы?</b></summary>

Windows 10 или 11 (x64), Microsoft Edge WebView2 (в Windows 11 уже есть) и место на диске под выбранную модель. Видеокарта не обязательна; для CapyRiver Core 4B нужна NVIDIA.
</details>

<details><summary><b>Работает без интернета?</b></summary>

Да, после того как модель скачана. Интернет нужен только дополнительным функциям: CapyBrowser, MCP-сервисам, чтению страниц.
</details>

<details><summary><b>Раньше это называлось NORA?</b></summary>

Да. CapyChat.ai 2.0.0 — первый выпуск под новым именем; последняя сборка NORA — 4.0.2. Старые сборки остались в релизах с пометкой «legacy».
</details>

### <img src="assets/icons/capy-terminal.svg" width="40" height="40" alt="" align="absmiddle" /> Сборка из исходников

```powershell
build-windows.cmd
```

Скрипт собирает тексты ядра, проверяет все четыре языка (`tools/check-i18n.cjs` падает при любой пропущенной строке), собирает интерфейс из `src/ui/` в `src/ui.html` и публикует `publish\CapyChatAI.exe`. Нужен .NET 8 SDK.

### <img src="assets/icons/capy-doc.svg" width="40" height="40" alt="" align="absmiddle" /> Лицензии

Уведомления о сторонних компонентах — в [THIRD-PARTY.txt](THIRD-PARTY.txt), [THIRD-PARTY-MCP.txt](THIRD-PARTY-MCP.txt) и [licenses/](licenses). Веса моделей сохраняют свои upstream-лицензии.

---

<a id="zh"></a>

## 简体中文

### <img src="assets/icons/capy-rocket.svg" width="28" height="28" alt="" align="absmiddle" /> 先试这三种聊天方式

**用途:** CapyChat.ai 提供桌面聊天界面，回答由你选的模型生成。连接工具前，先做一个纯文本任务。

**快速开始:** 下载完 Core 2B 后，在离线聊天中请它把一条简短笔记概括为三点。

**试试看:** 上传文本或 PDF 让它整理清单。处理图片需要视觉模型。要联网，在侧栏连接 CapyBrowser，打开 Agent，并请它给出 Python 官方文档的链接。

**注意事项:** 窗口空白时检查 WebView2；找不到引擎时重新解压整个 ZIP，并保留 `runtime`。模型加载失败时请检查磁盘空间，尝试 Core 2B 或使用 CPU 运行兼容的 GGUF。Core 4B 需要兼容的 NVIDIA 硬件。

<p align="center"><img src="assets/screens/chat-zh-light.png" width="100%" alt="CapyChat.ai 中文界面，浅色主题：包含 Python 回答、代码块、表格和文件的聊天" /></p>

### <img src="assets/icons/capy-window.svg" width="40" height="40" alt="" align="absmiddle" /> 这是什么？

CapyChat.ai 是一款 Windows 桌面 AI 聊天应用。选择一个模型，下载一次，之后就在你自己的电脑上回答。无需账户，也无需付费 API。界面布局和常见的 AI 聊天一样：左侧是历史记录，中间是对话，底部是输入框。

当模型需要联网时，CapyChat.ai 使用 **[CapyLab](https://github.com/capyriver/CapyLab)**：在你自己的 Chrome、Edge 或 Brave 中搜索网页、打开页面、点击和输入。

### <img src="assets/icons/capy-bolt.svg" width="40" height="40" alt="" align="absmiddle" /> 功能

- **熟悉的聊天体验：** 按日期分组的历史记录，支持搜索、重命名和可撤销的删除。回答支持 Markdown、代码块（带复制按钮）和表格。可以评价回答，并查看智能体实际执行的操作记录。
- **自动本地保存：** 所有聊天、草稿和设置都保存在 `%LOCALAPPDATA%\CapyChat AI`。除非你主动连接服务，否则不会向外发送任何内容。
- **模型目录：** 带 SHA-256 校验的 GGUF 模型、AirLLM、LoRA 适配器和两个 CapyRiver 模型。推理引擎：llama.cpp（显卡或 CPU）、AirLLM、PEFT/CUDA，或本地 LM Studio 服务器。
- **CapyChat 智能体：** 一个内置技能和配置的智能体。三种回答模式：快速回答、简短推理、自动操作。
- **由你掌控：** 三种访问级别（始终询问、仅询问有风险的操作、无需询问），每个有风险的操作都会显示确认卡片。
- **连接（MCP）：** GitHub、Notion、Linear、Jira/Confluence、Sentry、Hugging Face、DeepWiki、Microsoft Learn、Cloudflare、Context7、记忆和文件服务器。也可以搜索官方 MCP 注册表或导入自己的 JSON。
- **文件处理：** 文本、代码、PDF、DOCX、PPTX、XLSX、ZIP 以及图片（需视觉模型）。可将公开 GitHub 仓库作为只读上下文，或把网页内容读入聊天。
- **工具：** 用 Ruff 和 Bandit 检查 Python，分析视频帧，用 FFmpeg 制作 MP4 幻灯片，将回答导出为 ZIP。
- **完整的四种语言：** 俄语、英语、简体中文和哈萨克语。不仅是按钮，应用内核的消息和 Windows 系统对话框也会翻译。
- **主题：** 深色、浅色或跟随系统。

### <img src="assets/icons/capy-rocket.svg" width="40" height="40" alt="" align="absmiddle" /> 快速开始

1. 下载 **[CapyChat.ai-2.0.4-win-x64-portable.zip](https://github.com/capyriver/CapyChat.ai/releases/download/v2.0.4/CapyChat.ai-2.0.4-win-x64-portable.zip)**（117 MiB）。
2. 解压**整个**文件夹，运行 `CapyChatAI.exe`。`runtime` 文件夹需保留在旁边。
3. 点击顶部的模型名称 → **全部模型…** → 下载一个。大多数电脑推荐 **CapyRiver Core 2B**。
4. 输入问题即可。

校验下载文件（PowerShell）：

```powershell
Get-FileHash .\CapyChat.ai-2.0.4-win-x64-portable.zip -Algorithm SHA256
# 5bf22cf0ea538c7fb9ff7ac18ff4b6f5cb8806a77582f5929efafe0917ae001f
```

### <img src="assets/icons/capy-globe.svg" width="40" height="40" alt="" align="absmiddle" /> 通过 CapyBrowser 联网

在侧边栏打开 **CapyBrowser**，窗口会引导你完成三步：

| 步骤 | 说明 |
|---|---|
| **1. 安装** | 手动安装请参阅 [CapyLab 快速入门](https://github.com/capyriver/CapyLab#quick-start)。旧的在线安装程序已停用。 |
| **2. 连接** | CapyChat.ai 启动 `capybrowser` MCP 服务器，并把它的工具交给模型。 |
| **3. 提问** | 打开输入框下方的**智能体**，像平常一样提问。模型会在你的浏览器中调用 `web_search` → `open_url` → `click` / `type_text`。 |

邮件、GitHub、文件和其他 MCP 服务器写入 `capy.yaml`。模型通过 `find_tools` 找到它们，并用 `call_tool` 调用。密码和验证码始终由你自己输入。

### <img src="assets/icons/capy-box.svg" width="40" height="40" alt="" align="absmiddle" /> 模型说明

| 应用中的名称 | 实际内容 |
|---|---|
| **CapyRiver Core 2B** | 量化的上游基础模型（Qwen3.5-2B，Q4_K_M，约 1.3 GB），**并非**由 CapyRiver 训练。 |
| **CapyRiver Core 4B** | 上游 4B 基础模型加 CapyRiver LoRA 适配器，需要兼容的 NVIDIA 显卡。保留上游许可证。 |
| **目录中的模型** | 第三方 GGUF 权重，从原始来源下载并校验 SHA-256。 |

量化和加速只改变速度，不改变模型的知识。小型本地模型可能出错，重要信息请自行核实。

### <img src="assets/icons/capy-shield.svg" width="40" height="40" alt="" align="absmiddle" /> 隐私与安全

- 聊天、设置和模型只保存在你的电脑上。
- 连接 MCP 服务、LM Studio、下载模型或读取网页时，请求只会发送到对应的目标，其他内容不会离开你的电脑。
- 令牌不会保存在聊天或 JSON 中；MCP 密钥必须写成 `${ENV_NAME}` 引用。
- 从 NORA 迁移：`%LOCALAPPDATA%\NORA` 中的数据会一次性移动到 `%LOCALAPPDATA%\CapyChat AI`，不会被删除。

### <img src="assets/icons/capy-question.svg" width="40" height="40" alt="" align="absmiddle" /> 常见问题

<details><summary><b>需要什么环境？</b></summary>

Windows 10 或 11（x64）、Microsoft Edge WebView2 运行时（Windows 11 已自带），以及存放所选模型的磁盘空间。显卡不是必需的；CapyRiver Core 4B 需要 NVIDIA 显卡。
</details>

<details><summary><b>可以离线使用吗？</b></summary>

可以，下载模型后即可离线使用。只有可选功能（CapyBrowser、MCP 服务、读取网页）需要联网。
</details>

<details><summary><b>它以前叫 NORA 吗？</b></summary>

是的。CapyChat.ai 2.0.0 是改名后的第一个版本；NORA 的最后一个版本是 4.0.2。旧版本以“legacy”名称保留在发布页中。
</details>

### <img src="assets/icons/capy-terminal.svg" width="40" height="40" alt="" align="absmiddle" /> 从源码构建

```powershell
build-windows.cmd
```

脚本会提取内核文本、检查全部四种语言（缺少任何字符串时 `tools/check-i18n.cjs` 会失败），把 `src/ui/` 构建为 `src/ui.html`，并发布 `publish\CapyChatAI.exe`。需要 .NET 8 SDK。

### <img src="assets/icons/capy-doc.svg" width="40" height="40" alt="" align="absmiddle" /> 许可证

第三方组件声明见 [THIRD-PARTY.txt](THIRD-PARTY.txt)、[THIRD-PARTY-MCP.txt](THIRD-PARTY-MCP.txt) 和 [licenses/](licenses)。模型权重沿用其上游许可证。

---

<a id="kk"></a>

## Қазақша

### <img src="assets/icons/capy-rocket.svg" width="28" height="28" alt="" align="absmiddle" /> Алғашқы үш мысал

**Не істейді:** CapyChat.ai чат интерфейсін береді, ал сұраққа таңдаған модель жауап береді. Құралдарды қоспас бұрын мәтіндік тапсырмадан бастаңыз.

**Жылдам бастау:** Core 2B толық жүктелген соң, қысқа жазбаны үш тармаққа қысқартуды сұраңыз. Оны офлайн жасауға болады.

**Мысал:** Мәтін не PDF тіркеп, тексеру тізімін жасатыңыз. Сурет үшін көру мүмкіндігі бар модель қажет. Веб-тапсырма үшін бүйірлік мәзірден CapyBrowser қосып, агентті іске қосыңыз да, Python ресми құжаттамасының сілтемесін сұраңыз.

**Ескеріңіз:** Терезе бос болса, WebView2-ні тексеріңіз. Қозғалтқыш табылмаса, ZIP-ті `runtime` бумасымен бірге ашыңыз. Модель жүктелмесе, диск орнын тексеріп, Core 2B не CPU-да үйлесімді GGUF қолданып көріңіз. Core 4B-ға үйлесімді NVIDIA қажет.

<p align="center"><img src="assets/screens/home-kk-light.png" width="100%" alt="CapyChat.ai қазақ тілінде, ашық тақырып: «Немен көмектесе аламын?» бастапқы экраны" /></p>

### <img src="assets/icons/capy-window.svg" width="40" height="40" alt="" align="absmiddle" /> Бұл не?

CapyChat.ai — Windows-қа арналған ИИ чаты. Модельді таңдайсыз, ол бір рет жүктеледі, содан кейін тікелей сіздің компьютеріңізде жауап береді. Аккаунт та, ақылы API да керек емес. Интерфейс танымал ИИ чаттарындағыдай: сол жақта тарих, ортада хат алмасу, төменде бір енгізу өрісі.

Модельге интернет қажет болғанда CapyChat.ai **[CapyLab](https://github.com/capyriver/CapyLab)** қолданады. Ол сіздің Chrome, Edge немесе Brave браузеріңізде іздейді, беттерді ашады, түймелерді басады және мәтін енгізеді.

### <img src="assets/icons/capy-bolt.svg" width="40" height="40" alt="" align="absmiddle" /> Мүмкіндіктер

- **Таныс чат:** күн бойынша топталған тарих, іздеу, атын өзгерту және қайтаруға болатын жою. Жауаптар Markdown форматында: «Көшіру» түймесі бар код блоктары мен кестелер. Жауаптарды бағалау және агенттің нақты әрекеттер журналы.
- **Бәрі жергілікті және автоматты сақталады:** чаттар, жобалар мен баптаулар `%LOCALAPPDATA%\CapyChat AI` ішінде. Қызметті өзіңіз қоспайынша, ештеңе желіге жіберілмейді.
- **Модельдер каталогы:** SHA-256 тексерісі бар GGUF, AirLLM, LoRA адаптерлері және CapyRiver-дің екі моделі. Қозғалтқыштар: llama.cpp (бейнекарта немесе процессор), AirLLM, PEFT/CUDA немесе жергілікті LM Studio.
- **CapyChat Агенті:** кірістірілген дағдылары мен профильдері бар бір агент. Үш режим: жылдам жауап, қысқа ойлау, автоәрекеттер.
- **Бақылау сізде:** үш қолжетімділік деңгейі (әрқашан сұрау, қауіп болса сұрау, сұрамау) және әр қауіпті әрекетке растау картасы.
- **Қосылымдар (MCP):** GitHub, Notion, Linear, Jira/Confluence, Sentry, Hugging Face, DeepWiki, Microsoft Learn, Cloudflare, Context7, жад және файл серверлері. Ресми MCP тізілімінен іздеуге немесе өз JSON-ыңызды импорттауға болады.
- **Файлдармен жұмыс:** мәтін, код, PDF, DOCX, PPTX, XLSX, ZIP және суреттер (vision-модельмен). Ашық GitHub репозиторийін тек оқуға арналған контекст ретінде қосуға, ал веб-бетті тікелей чатқа оқуға болады.
- **Құралдар:** Python кодын Ruff пен Bandit арқылы тексеру, бейне кадрларын талдау, FFmpeg арқылы MP4 слайд-шоу, жауаптарды ZIP етіп сақтау.
- **Төрт толық тіл:** орыс, ағылшын, қытай және қазақ. Тек түймелер ғана емес, ядро хабарламалары мен Windows жүйелік терезелері де аударылады.
- **Тақырыптар:** қараңғы, ашық немесе Windows-тағыдай.

### <img src="assets/icons/capy-rocket.svg" width="40" height="40" alt="" align="absmiddle" /> Жылдам бастау

1. **[CapyChat.ai-2.0.4-win-x64-portable.zip](https://github.com/capyriver/CapyChat.ai/releases/download/v2.0.4/CapyChat.ai-2.0.4-win-x64-portable.zip)** жүктеңіз (117 МиБ).
2. Қалтаны **толығымен** шығарып, `CapyChatAI.exe` іске қосыңыз. `runtime` қалтасы жанында тұруы керек.
3. Жоғарыдағы модель атауын басыңыз → **Барлық модельдер…** → біреуін жүктеңіз. Көп компьютерге **CapyRiver Core 2B** жарайды.
4. Сұрағыңызды жазыңыз. Болды.

Файлды тексеру (PowerShell):

```powershell
Get-FileHash .\CapyChat.ai-2.0.4-win-x64-portable.zip -Algorithm SHA256
# 5bf22cf0ea538c7fb9ff7ac18ff4b6f5cb8806a77582f5929efafe0917ae001f
```

### <img src="assets/icons/capy-globe.svg" width="40" height="40" alt="" align="absmiddle" /> CapyBrowser арқылы интернет

Бүйір панелінде **CapyBrowser** ашыңыз. Терезе үш қадамнан өткізеді:

| Қадам | Не болады |
|---|---|
| **1. Орнату** | Қолмен орнату үшін [CapyLab нұсқаулығын](https://github.com/capyriver/CapyLab#quick-start) қараңыз. Ескі веб-орнатқыш енді қолжетімді емес. |
| **2. Қосу** | CapyChat.ai `capybrowser` MCP-серверін іске қосып, оның құралдарын модельге береді. |
| **3. Сұрау** | Енгізу өрісінің астындағы **Агент** қосып, әдеттегідей жазыңыз. Модель браузеріңізде `web_search` → `open_url` → `click` / `type_text` шақырады. |

Поштаны, GitHub-ты, файлдарды және басқа MCP серверлерін `capy.yaml` ішіне қосыңыз. Модель оларды `find_tools` арқылы тауып, `call_tool` арқылы шақырады. Құпиясөздер мен растау кодтарын әрқашан өзіңіз енгізесіз.

### <img src="assets/icons/capy-box.svg" width="40" height="40" alt="" align="absmiddle" /> Модельдер: шын мәнінде не

| Қолданбадағы атауы | Бұл не |
|---|---|
| **CapyRiver Core 2B** | Квантталған upstream базасы (Qwen3.5-2B, Q4_K_M, шамамен 1,3 ГБ). Оны CapyRiver **оқытқан жоқ**. |
| **CapyRiver Core 4B** | Upstream 4B базасы және CapyRiver LoRA адаптері. Үйлесімді NVIDIA бейнекартасы қажет. Upstream лицензиялары сақталған. |
| **Каталог модельдері** | Бастапқы дереккөздерден алынған үшінші тарап GGUF салмақтары, SHA-256 тексерісімен. |

Кванттау мен жеделдету модельдің білімін емес, жылдамдығын өзгертеді. Шағын жергілікті модельдер қателесуі мүмкін, сондықтан маңызды ақпаратты тексеріңіз.

### <img src="assets/icons/capy-shield.svg" width="40" height="40" alt="" align="absmiddle" /> Құпиялық және қауіпсіздік

- Чаттар, баптаулар мен модельдер тек сіздің компьютеріңізде сақталады.
- MCP қызметіне, LM Studio-ға қосылу, модель жүктеу немесе бетті оқу сұрауды тек сол мекенжайға жібереді. Басқа ештеңе компьютерден шықпайды.
- Токендер чаттарда да, JSON-да да сақталмайды; MCP құпиялары тек `${ENV_NAME}` сілтемелері ретінде жазылады.
- NORA-дан көшу: `%LOCALAPPDATA%\NORA` ішіндегі деректер `%LOCALAPPDATA%\CapyChat AI` қалтасына бір рет көшіріледі және жойылмайды.

### <img src="assets/icons/capy-question.svg" width="40" height="40" alt="" align="absmiddle" /> Сұрақтар мен жауаптар

<details><summary><b>Жұмыс үшін не керек?</b></summary>

Windows 10 немесе 11 (x64), Microsoft Edge WebView2 (Windows 11-де бар) және таңдалған модельге дискіде орын. Бейнекарта міндетті емес; CapyRiver Core 4B үшін NVIDIA қажет.
</details>

<details><summary><b>Интернетсіз жұмыс істей ме?</b></summary>

Иә, модель жүктелгеннен кейін. Интернет тек қосымша мүмкіндіктерге керек: CapyBrowser, MCP қызметтері, беттерді оқу.
</details>

<details><summary><b>Бұрын бұл NORA деп аталды ма?</b></summary>

Иә. CapyChat.ai 2.0.0 — жаңа атаумен шыққан алғашқы нұсқа; NORA-ның соңғы нұсқасы — 4.0.2. Ескі нұсқалар шығарылымдарда «legacy» белгісімен қалды.
</details>

### <img src="assets/icons/capy-terminal.svg" width="40" height="40" alt="" align="absmiddle" /> Бастапқы кодтан жинау

```powershell
build-windows.cmd
```

Скрипт ядро мәтіндерін жинайды, төрт тілдің бәрін тексереді (кез келген жол жетіспесе, `tools/check-i18n.cjs` қатемен тоқтайды), интерфейсті `src/ui/` ішінен `src/ui.html` етіп жинайды және `publish\CapyChatAI.exe` шығарады. .NET 8 SDK қажет.

### <img src="assets/icons/capy-doc.svg" width="40" height="40" alt="" align="absmiddle" /> Лицензиялар

Үшінші тарап компоненттері туралы хабарламалар: [THIRD-PARTY.txt](THIRD-PARTY.txt), [THIRD-PARTY-MCP.txt](THIRD-PARTY-MCP.txt) және [licenses/](licenses). Модель салмақтары өздерінің upstream лицензияларын сақтайды.

---

<p align="center">
  <img src="assets/footer.svg" width="100%" alt="" />
</p>
<p align="center">
  <sub>Made by <a href="https://github.com/capyriver">CapyRiver</a> · Icons from <a href="https://github.com/capyriver/CapyLab">CapyLab</a></sub>
</p>

# CapyChat.ai 2.0.1 — Windows x64

## English
- **Connections, redesigned as an app gallery.** 66 connectors with brand marks, categories (cloud, development, docs, search, work, design, analytics, memory) and a page per service with one Connect button.
- **50 new MCP services, no keys.** Every remote service either works without sign-in (AWS Knowledge, GitMCP, Exa, Astro and Svelte docs, Excalidraw, Kiwi.com) or signs in through OAuth in your browser (eight Cloudflare servers, Vercel, Netlify, Railway, Supabase, Neon, Airtable, ClickUp, Todoist, Canva, Figma, Miro, Zapier and more). No API keys, tokens or env secrets. Payment services are left out on purpose.
- **GitHub connector removed.** GitHub's MCP needs a registered OAuth App; without one it cannot sign in, so it is no longer offered. Opening github.com in CapyBrowser and importing public repositories still work.
- **Soup tab in Models (4th tab).** One click installs the Soup engine (Python 3.12, PyTorch for your GPU, soup-cli 0.78.1) and prepares a soup.yaml for a 4 GB GPU: layer streaming, 4-bit base, batch 1. Train, export and the trained model goes into the chat. Chat runs on the app's GGUF engine; Soup's streamed mode trains, it does not generate text.
- **Load panel.** CPU, GPU, VRAM and RAM bars in the sidebar, plus the heaviest processes.
- **Fixed:** the portable Node.js was missing npm's `bin` folder (and about 100 other npm files), so remote MCP connectors could not start. npm 11.19.1 is complete again.

## Русский
- **Подключения в виде галереи приложений.** 66 сервисов с логотипами, категории и отдельная страница сервиса с кнопкой «Подключить».
- **50 новых MCP-сервисов без ключей.** Каждый работает либо без входа (AWS Knowledge, GitMCP, Exa, документация Astro и Svelte, Excalidraw, Kiwi.com), либо через вход OAuth в браузере (восемь серверов Cloudflare, Vercel, Netlify, Railway, Supabase, Neon, Airtable, ClickUp, Todoist, Canva, Figma, Miro, Zapier и другие). Без API-ключей, токенов и секретов в env. Платёжные сервисы не добавлены намеренно.
- **Подключение GitHub убрано:** для входа ему нужно зарегистрированное OAuth-приложение. Открывать github.com в CapyBrowser и импортировать публичные репозитории по-прежнему можно.
- **Вкладка Soup в «Моделях» (4-я).** Одна кнопка ставит движок Soup и готовит soup.yaml под видеокарту 4 ГБ: потоковая подгрузка слоёв, 4-битная база, batch 1. Обучение, экспорт, и обученная модель — в чате. Чат идёт через движок GGUF приложения; Soup в потоковом режиме обучает, а не генерирует текст.
- **Панель нагрузки:** полосы ЦП, ГП, видеопамяти и ОЗУ и самые тяжёлые процессы.
- **Исправлено:** во встроенном Node.js не хватало папки npm `bin` и ещё около 100 файлов npm, из-за чего удалённые MCP не запускались.

## 简体中文
- **连接页面改为应用库**：66 个服务，带品牌图标、分类和单独的服务页面。
- **新增 50 个无需密钥的 MCP 服务**：无需登录或通过浏览器 OAuth 登录。不包含支付服务。
- **移除 GitHub 连接器**（需要已注册的 OAuth 应用）。
- **“模型”中新增 Soup 标签页**：一键安装 Soup 引擎，并为 4 GB 显卡准备 soup.yaml。聊天使用应用的 GGUF 引擎。
- **负载面板**：CPU、GPU、显存和内存使用情况。
- **修复**：内置 Node.js 缺少 npm 的 `bin` 文件夹，导致远程 MCP 无法启动。

## Қазақша
- **Қосылымдар қолданбалар галереясы түрінде**: логотиптері бар 66 қызмет, санаттар және әр қызметтің жеке беті.
- **Кілтсіз 50 жаңа MCP қызметі**: кірусіз немесе браузерде OAuth арқылы. Төлем қызметтері қосылмаған.
- **GitHub қосылымы алынды** (тіркелген OAuth қолданбасы қажет).
- **«Модельдер» ішінде Soup қойындысы**: Soup қозғалтқышын бір батырмамен орнатады және 4 ГБ бейнекартаға soup.yaml дайындайды. Чат қолданбаның GGUF қозғалтқышында жұмыс істейді.
- **Жүктеме панелі**: ОП, ГП, бейнежад және жедел жад.
- **Түзетілді**: кірістірілген Node.js ішінде npm `bin` қалтасы жоқ болғандықтан, қашықтағы MCP іске қосылмайтын.

## Install
Download `CapyChat.ai-2.0.1-win-x64-portable.zip`, extract the whole folder, and run `CapyChatAI.exe` (keep the `runtime` folder next to it). SHA-256 is in `SHA256SUMS-2.0.1.txt`. Your chats and settings in `%LOCALAPPDATA%\CapyChat AI` are kept.

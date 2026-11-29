# CapyChat.ai 2.0.0 — Windows x64

First release under the new name. The project was previously called NORA; the last NORA build was 4.0.2.

## English
- New interface written from scratch: a chat history sidebar grouped by date, a centered conversation, a rounded input box, a model menu and settings in one window. Dark, light and system themes are available.
- Four complete languages: Russian, English, Simplified Chinese and Kazakh. Messages from the app core and native Windows dialogs are translated too.
- CapyBrowser replaces the old embedded browser. Install, connect and how-to are in one window. The agent's web actions run in your own Chrome, Edge or Brave.
- New name and icon: the window, `CapyChatAI.exe`, dialogs and messages. Existing data in `%LOCALAPPDATA%\NORA` is moved once to `%LOCALAPPDATA%\CapyChat AI` and is never deleted.
- Fixed: the Models window could no longer be closed after opening the LoRA tab, and the layout shifted sideways.
- Models: CapyRiver Core 2B is a quantized upstream base model, not trained by CapyRiver. CapyRiver Core 4B is an upstream base plus the CapyRiver adapter.

## Русский
- Интерфейс написан с нуля: история чатов слева по датам, лента по центру, поле ввода, меню моделей, настройки в одном окне, тёмная, светлая и системная тема.
- Четыре полных языка: русский, английский, китайский и казахский. Переводятся и сообщения ядра, и системные окна Windows.
- Старый встроенный браузер заменён на CapyBrowser.
- Новое имя и иконка. Данные из `%LOCALAPPDATA%\NORA` один раз переносятся в `%LOCALAPPDATA%\CapyChat AI` и не удаляются.
- Исправлено: окно «Модели» не закрывалось после вкладки LoRA, а интерфейс съезжал вбок.

## 简体中文
- 全新从零编写的界面，支持深色、浅色和跟随系统主题。
- 完整支持俄语、英语、简体中文和哈萨克语。
- 内置 CapyBrowser，取代旧的嵌入式浏览器。
- 修复：打开 LoRA 标签后无法关闭“模型”窗口、界面向侧面偏移的问题。

## Қазақша
- Интерфейс нөлден жазылды: қараңғы, ашық және жүйелік тақырыптар бар.
- Төрт толық тіл: орыс, ағылшын, қытай және қазақ.
- Ескі кірістірілген браузердің орнына CapyBrowser келді.
- Түзетілді: LoRA қойындысынан кейін «Модельдер» терезесі жабылмайтын және интерфейс бүйірге жылжитын.

## Install
Download `CapyChat.ai-2.0.0-win-x64-portable.zip`, extract the whole folder, and run `CapyChatAI.exe` (keep the `runtime` folder next to it). SHA-256 is in `SHA256SUMS-2.0.0.txt`.

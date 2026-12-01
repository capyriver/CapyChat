# CapyChat.ai 2.0.4 — Windows x64

## English
- **Small models no longer loop.** Replies from the app's llama.cpp engine now use a light repeat penalty and the DRY sampler. On Llama 3.2 1B, a question that made every run repeat one line until the token limit (5–38 copies) now gives 1–3. If a model still repeats one line six times, the reply is stopped, trimmed and marked.
- **Search results are no longer pasted into answers as raw JSON.** MCP results were sent to the model twice (as text and again as JSON); now only the text goes, which also frees context.
- **Chat history is kept.** Russian text was counted as about three times longer than it is, so a 4096-token context dropped whole conversations; the estimate now matches real tokenizers with a safety margin.
- Everything from 2.0.3: finished OAuth connections and the sign-in page.

## Русский
- **Маленькие модели больше не зацикливаются.** Ответы движка llama.cpp теперь идут с лёгким штрафом за повторы и сэмплером DRY. На Llama 3.2 1B вопрос, на котором каждый прогон повторял одну строку до лимита токенов (5–38 копий), теперь даёт 1–3. Если модель всё же повторит строку шесть раз, ответ останавливается, обрезается и помечается.
- **Результаты поиска больше не вставляются в ответ сырым JSON.** Результаты MCP уходили модели дважды (текстом и ещё раз JSON); теперь только текст — это ещё и освобождает контекст.
- **История чата сохраняется.** Русский текст считался примерно втрое длиннее, чем есть, и контекст 4096 токенов выбрасывал весь разговор; теперь оценка близка к настоящим токенизаторам с запасом.
- Всё из 2.0.3: завершение OAuth-подключений и страница после входа.

## 简体中文
- **小模型不再陷入重复**：加入重复惩罚和 DRY 采样；若仍重复同一行六次，回答会被停止并标注。
- **搜索结果不再以原始 JSON 出现在回答中**。
- **聊天历史得以保留**：修正了俄语文本长度被高估约三倍的问题。

## Қазақша
- **Шағын модельдер енді бір жолды қайталамайды**: қайталау айыппұлы мен DRY қосылды; бәрібір алты рет қайталаса, жауап тоқтатылып белгіленеді.
- **Іздеу нәтижелері жауапқа шикі JSON түрінде қойылмайды**.
- **Чат тарихы сақталады**: орыс мәтінінің ұзындығын үш есе асыра бағалау түзетілді.

## Install
Download `CapyChat.ai-2.0.4-win-x64-portable.zip`, extract the whole folder, and run `CapyChatAI.exe` (keep the `runtime` folder next to it). SHA-256 is in `SHA256SUMS-2.0.4.txt`. Your chats and settings in `%LOCALAPPDATA%\CapyChat AI` are kept.

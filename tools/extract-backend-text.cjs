// Collects user-visible Russian text from the C# backend into src/ui/i18n/backend-ru.json.
// Strings are split at interpolation holes ({value}) and line breaks, so the UI can translate
// messages that the backend builds by concatenation. Prompts sent to the model are skipped.
const fs = require('fs'), path = require('path');
const root = path.resolve(__dirname, '..');
const srcDir = path.join(root, 'src');
// Files whose Russian literals are instructions for the model, never shown as UI text.
const promptFiles = new Set(['QwenPrompt.cs', 'FastProfile.cs', 'ToolProtocol.cs', 'DirectSetup.cs', 'ExperimentalProfiles.cs', 'AgentRouting.cs', 'ContextWindow.cs', 'ChatMemory.cs', 'FeedbackMemory.cs',
  // The old embedded WebView browser is no longer reachable: CapyBrowser replaced it.
  'BrowserWindow.cs', 'BrowserDock.cs', 'BrowserNetworkPolicy.cs', 'BrowserActions.cs', 'BrowserAddress.cs', 'BrowserAutomation.cs', 'BrowserContext.cs', 'BrowserAssist.cs', 'BrowserControlLease.cs',
  // Startup errors carry their own four-language text because they appear before the table loads.
  'WebViewHost.cs', 'Loc.cs']);
const promptLike = /^(Ты |Отвечай|Используй инструмент|Справочн|Исторические|Ответь |Твоя задача|Правила:|Контекст:)/;
// Regular expressions and markers that only the model or the code sees.
const internal = s => /^\(\?i\)|^\^|\\b|\(\?:/.test(s) || (s.includes('|') && !s.includes('|*.')) || /^\[.*\]$/.test(s.trim());
const shortOnly = new Set(['UnifiedAgents.cs', 'BundledAgents.cs']);
// Words the code matches against user input or uses as role markers in prompts.
const internalWords = new Set(['ТЫ', 'ФАЙЛ', 'тг', 'телеграм', 'телеграм веб', 'ютуб', 'гитхаб', 'ССЫЛКИ:']);
const literal = /\$?@?"((?:[^"\\\r\n]|\\.)*)"/g;
const cyr = /[А-Яа-яЁё]/;
const out = new Map();
for (const name of fs.readdirSync(srcDir).filter(f => f.endsWith('.cs')).sort()) {
  if (promptFiles.has(name)) continue;
  const text = fs.readFileSync(path.join(srcDir, name), 'utf8');
  for (const m of text.matchAll(literal)) {
    let s = m[1];
    if (!cyr.test(s) || promptLike.test(s) || internal(s) || (shortOnly.has(name) && s.length > 60)) continue;
    s = s.replace(/\\n/g, '\n').replace(/\\"/g, '"').replace(/\\\\/g, '\\').replace(/\\t/g, ' ');
    const interpolated = m[0].startsWith('$');
    // Interpolation holes are split out; so are format holes like {bytes/1e9:F1} inside nested strings.
    const parts = (interpolated ? s.split(/\{[^{}]*\}/) : s.split(/\{[^{}]*[^\w{}][^{}]*\}/)).flatMap(p => p.split('\n'));
    for (let p of parts) {
      p = p.trim().replace(/^[·:;,.\-—–\s]+(?=[А-Яа-яЁё])/, '').trim();
      if (p.length < 2 || !cyr.test(p) || internal(p) || internalWords.has(p)) continue;
      if (!out.has(p)) out.set(p, name);
    }
  }
}
const sorted = [...out.keys()].sort((a, b) => a.localeCompare(b, 'ru'));
const target = path.join(root, 'src', 'ui', 'i18n', 'backend-ru.json');
fs.mkdirSync(path.dirname(target), { recursive: true });
fs.writeFileSync(target, JSON.stringify(sorted, null, 1) + '\n', 'utf8');
console.log('fragments:', sorted.length, 'chars:', sorted.reduce((n, s) => n + s.length, 0));

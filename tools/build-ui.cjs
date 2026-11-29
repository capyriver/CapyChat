// Builds src/ui.html (the embedded interface) from src/ui/*.
//   node tools/build-ui.cjs            -> src/ui.html
//   node tools/build-ui.cjs --preview  -> also tools/preview.html with sample data for a normal browser
const fs = require('fs'), path = require('path');
const root = path.resolve(__dirname, '..');
const ui = p => path.join(root, 'src', 'ui', p);
const read = p => fs.readFileSync(p, 'utf8');
const json = p => JSON.parse(read(p));
const safe = value => JSON.stringify(value).replace(/<\/(script)/gi, '<\\/$1').replace(/<!--/g, '<\\!--');

const avatar = 'data:image/png;base64,' + fs.readFileSync(path.join(root, 'src', 'capychat-logo.png')).toString('base64');
const backendDir = ui('i18n');
const backend = Object.assign({}, ...fs.readdirSync(backendDir).filter(f => /^backend-\d+\.json$/.test(f)).sort().map(f => json(path.join(backendDir, f))));
const data = {
  avatar,
  languageNames: { ru: 'Русский', en: 'English', 'zh-CN': '简体中文', kk: 'Қазақша' },
  ui: json(ui('i18n/ui.json')),
  backend,
};
let html = read(ui('index.html'));
const parts = { '/*@@CSS@@*/': read(ui('app.css')), '/*@@DATA@@*/': 'window.CAPY_DATA=' + safe(data) + ';', '/*@@JS@@*/': read(ui('app.js')) };
for (const [marker, content] of Object.entries(parts)) {
  if (html.split(marker).length !== 2) throw new Error('Marker must appear once: ' + marker);
  html = html.replace(marker, () => content);
}
fs.writeFileSync(path.join(root, 'src', 'ui.html'), html, 'utf8');
// The host uses the same table for native Windows dialogs (src/Loc.cs).
fs.writeFileSync(path.join(root, 'src', 'backend-i18n.json'), JSON.stringify(backend), 'utf8');
console.log('src/ui.html', Buffer.byteLength(html), 'bytes');

if (process.argv.includes('--preview')) {
  const now = Date.now(), iso = d => new Date(now - d * 864e5).toISOString();
  const sample = {
    appVersion: '2.0.0', appName: 'CapyChat AI', noraV3Ready: true, activeModelName: 'Qwen3 4B Instruct',
    settings: { interfaceLanguage: process.env.LANG_PREVIEW || 'ru', interfaceTheme: process.env.THEME_PREVIEW || 'dark', mode: 2, responseMode: 0, accessMode: 1, unifiedAgent: true, toolMode: true, contextTokens: 4096, maxTokens: 1024, temperature: 0.7, systemPrompt: '', ggufModel: 'C:\\models\\Qwen3-4B.gguf', skillIds: ['a'] },
    sessions: [
      { id: 'c1', title: 'Скрипт резервного копирования', updatedAt: iso(0) },
      { id: 'c2', title: 'План релиза 4.1', updatedAt: iso(0.2) },
      { id: 'c3', title: 'Разбор логов WebView2', updatedAt: iso(1) },
      { id: 'c4', title: 'Новый чат', updatedAt: iso(4) },
      { id: 'c5', title: 'Сравнение GGUF квантований', updatedAt: iso(12) },
      { id: 'c6', title: 'Идеи для сайта', updatedAt: iso(60) },
    ],
    current: process.env.EMPTY_PREVIEW ? { id: 'c4', title: 'Новый чат', messages: [], attachments: [] } : {
      id: 'c1', title: 'Скрипт резервного копирования', repoId: 'r1', draft: '', attachments: [{ id: 'a1', name: 'backup.ps1', kind: 'text' }],
      messages: [
        { id: 'm1', role: 'user', text: 'Напиши функцию на Python, которая считает SHA-256 большого файла и не грузит его целиком в память.', state: 'complete' },
        { id: 'm2', role: 'assistant', state: 'complete', startedAt: iso(0), elapsedSeconds: 7, work: [{ at: iso(0), text: 'Подбираю профиль под задачу' }, { at: iso(0), text: 'Генерация ответа' }],
          text: '## Решение\n\nФайл читается **блоками по 64 КБ**, поэтому память не растёт:\n\n```python\nimport hashlib\n\ndef sha256(path: str) -> str:\n    h = hashlib.sha256()\n    with open(path, "rb") as f:\n        for chunk in iter(lambda: f.read(65536), b""):\n            h.update(chunk)\n    return h.hexdigest()\n```\n\n- Работает с файлами любого размера\n- Вызов: `sha256("backup.zip")`\n\n| Размер | Время |\n|---|---|\n| 1 ГБ | ~2 с |\n| 10 ГБ | ~20 с |',
          artifacts: [{ id: 'f1', name: 'sha256.py', kind: 'file', bytes: 412 }] },
        { id: 'm3', role: 'user', text: 'А можно показать прогресс?', state: 'complete' },
        { id: 'm4', role: 'assistant', state: 'streaming', startedAt: iso(0), text: '' },
      ] },
    repos: [{ id: 'r1', name: 'capyriver/CapyBrowser', url: 'https://github.com/capyriver/CapyBrowser', branch: 'main', fileCount: 42, paths: ['browser_mcp.py', 'README.md'] }],
    mcp: { connected: 1, totalTools: 9, folder: '', presets: [
      { id: 'capybrowser', name: 'CapyBrowser · браузер и коннекторы', description: 'Поиск в интернете, открытие страниц, клики, ввод текста и прокрутка в твоём Chrome, Edge, Brave, Chromium или Vivaldi. Через capy.yaml добавляет другие MCP: list_connectors, find_tools, call_tool.', connected: true, phase: 'connected', tools: 9 },
      { id: 'github', name: 'GitHub', description: 'Репозитории, файлы, issues, pull requests, Actions и другие доступные toolsets.', url: 'https://api.githubcopilot.com/mcp/x/all/readonly', auth: 'bearer', phase: 'idle' },
      { id: 'notion', name: 'Notion', description: 'Страницы, базы и поиск в разрешённом рабочем пространстве.', url: 'https://mcp.notion.com/mcp', auth: 'oauth', phase: 'error', error: 'Подключение не завершено: проверь интернет, разрешения OAuth и доступность MCP-сервера. Секреты и журнал авторизации не выводятся.' },
    ] },
    capybrowser: { installed: true, uv: true },
    modelCatalog: [
      { id: 'capyriver-2b', name: 'CapyRiver Core 2B', description: '', bytes: 1.3e9, installed: false },
      { id: 'qwen3-4b', name: 'Qwen3 4B Instruct', description: 'Быстрый чат и код на большинстве ПК.', bytes: 2.5e9, installed: true, active: true, hasFiles: true, thinking: true },
      { id: 'qwen3-8b', name: 'Qwen3 8B', description: 'Сильнее в рассуждениях, нужна видеокарта.', bytes: 5.0e9, partial: true, hasFiles: true },
      { id: 'llama-1b', name: 'Llama 3.2 1B', description: 'Самая маленькая модель для слабых ПК.', bytes: 0.81e9 },
    ],
    managedFilesPresent: true, airCatalog: [], peftCatalog: [],
    skills: [{ id: 'a', name: 'Ревью кода', description: 'Чек-лист проверки' }, { id: 'b', name: 'Безопасность', description: 'OWASP' }],
    agentProfiles: [{ id: 'x', name: 'Agency · Frontend', category: 'Импорт' }], experimentalProfiles: [],
  };
  const preview = html.replace('window.CAPY_DATA=', 'window.CAPY_PREVIEW=' + safe(sample) + ';window.CAPY_DATA=');
  fs.writeFileSync(path.join(root, 'tools', 'preview.html'), preview, 'utf8');
  console.log('tools/preview.html written');
}

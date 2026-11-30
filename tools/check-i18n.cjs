// Verifies that every interface string exists in all four languages and that the
// backend text table covers every fragment the C# host can send.
// Exit code 1 lists every problem found.
const fs = require('fs'), path = require('path');
const root = path.resolve(__dirname, '..');
const read = p => fs.readFileSync(path.join(root, p), 'utf8');
const LANGS = ['ru', 'en', 'zh-CN', 'kk'];
const problems = [];
// Words that are spelled the same in Kazakh and Russian.
const SAME_IN_KAZAKH = new Set(['top.export', 'composer.agent', 'kind.file', 'settings.tab.model', 'model.temperature', 'conn.catalog', 'conn.tool', 'status.context']);
const vars = s => [...s.matchAll(/\{(\w+)\}/g)].map(m => m[1]).sort().join(',');
const tags = s => [...s.matchAll(/<\/?(\w+)/g)].map(m => m[0]).sort().join(',');

// 1. UI dictionary: four non-empty languages, same placeholders and markup.
const dict = JSON.parse(read('src/ui/i18n/ui.json'));
for (const [key, entry] of Object.entries(dict)) {
  for (const l of LANGS) if (typeof entry[l] !== 'string' || !entry[l].trim()) problems.push(`ui: ${key} has no "${l}" text`);
  for (const l of LANGS.slice(1)) {
    if (typeof entry[l] !== 'string') continue;
    if (vars(entry[l]) !== vars(entry.ru)) problems.push(`ui: ${key} placeholders differ in "${l}"`);
    if (tags(entry[l]) !== tags(entry.ru)) problems.push(`ui: ${key} markup differs in "${l}"`);
  }
  if (entry.en && /[А-Яа-яЁё]/.test(entry.en)) problems.push(`ui: ${key} English text contains Cyrillic`);
  if (entry['zh-CN'] && /[А-Яа-яЁё]/.test(entry['zh-CN'])) problems.push(`ui: ${key} Chinese text contains Cyrillic`);
  if (entry.kk && !SAME_IN_KAZAKH.has(key) && entry.kk === entry.ru && /[А-Яа-яЁё]{4,}/.test(entry.ru)) problems.push(`ui: ${key} Kazakh text is a copy of Russian`);
}

// 2. Every key the interface uses exists; keys built at runtime are listed explicitly.
const js = read('src/ui/app.js'), html = read('src/ui/index.html');
const used = new Set();
for (const m of js.matchAll(/\bt\('([\w.]+)'/g)) if (!m[1].endsWith('.')) used.add(m[1]);
for (const m of html.matchAll(/data-i18n(?:-html|-placeholder|-title|-aria)?="([\w.]+)"/g)) used.add(m[1]);
const families = {
  'group.': ['today', 'yesterday', 'week', 'month', 'older'],
  'kind.': ['image', 'zip', 'video', 'file'],
  'msg.': ['cancelled', 'interrupted'],
  'mode.': ['0', '1', '2', '0sub', '1sub', '2sub'],
  'access.': ['0', '1', '2', '0hint', '1hint', '2hint', 'short.0', 'short.1', 'short.2'],
  'theme.': ['system', 'dark', 'light'],
  'suggest.': ['codePrompt', 'webPrompt', 'explainPrompt'],
  'conn.cat.': ['all', 'browser', 'cloud', 'dev', 'docs', 'search', 'work', 'design', 'data', 'memory', 'custom'],
  'conn.auth.': ['oauth', 'none', 'local'],
  'capy.': ['t1Prompt', 't2Prompt', 't3Prompt', ...['web_search', 'open_url', 'click', 'type_text', 'scroll', 'go_back'].map(x => 'tool.' + x), 'cmd.install', 'cmd.uvx', 'cmd.json'],
};
for (const [prefix, names] of Object.entries(families)) for (const n of names) used.add(prefix + n);
for (const key of used) if (!dict[key]) problems.push(`ui: key "${key}" is used but not defined`);
for (const key of Object.keys(dict)) if (!used.has(key)) problems.push(`ui: key "${key}" is defined but never used`);

// 3. Backend text: every fragment translated into en / zh-CN / kk.
const fragments = JSON.parse(read('src/ui/i18n/backend-ru.json'));
const backendDir = path.join(root, 'src/ui/i18n');
const backend = {};
for (const f of fs.readdirSync(backendDir).filter(f => /^backend-\d+\.json$/.test(f)).sort()) for (const [k, v] of Object.entries(JSON.parse(fs.readFileSync(path.join(backendDir, f), 'utf8')))) { if (k in backend) problems.push('backend: duplicate entry ' + k.slice(0, 60)); backend[k] = v; }
let missing = 0;
for (const ru of fragments) {
  const row = backend[ru];
  if (!Array.isArray(row) || row.length !== 3 || row.some(x => typeof x !== 'string' || !x.trim())) { missing++; if (missing <= 20) problems.push(`backend: no full translation for "${ru.slice(0, 70)}"`); continue; }
  if (/[А-Яа-яЁё]/.test(row[0])) problems.push(`backend: English contains Cyrillic for "${ru.slice(0, 50)}"`);
  if (/[А-Яа-яЁё]/.test(row[1])) problems.push(`backend: Chinese contains Cyrillic for "${ru.slice(0, 50)}"`);
}
if (missing > 20) problems.push(`backend: ... and ${missing - 20} more fragments without translation`);
for (const ru of Object.keys(backend)) if (!fragments.includes(ru)) problems.push(`backend: stale entry "${ru.slice(0, 60)}"`);

const summary = `ui keys: ${Object.keys(dict).length} × ${LANGS.length} languages · backend fragments: ${fragments.length} (translated ${fragments.length - missing})`;
if (problems.length) { console.error(problems.join('\n')); console.error('\nFAILED · ' + summary); process.exit(1); }
console.log('OK · ' + summary);

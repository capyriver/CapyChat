'use strict';
/* CapyChat AI 4.1 interface. Talks to the C# host through window.chrome.webview:
   host(action, data) sends a request, receive({type, data}) handles host messages. */
const $ = id => document.getElementById(id);
const DATA = window.CAPY_DATA;
const LANGS = ['ru', 'en', 'zh-CN', 'kk'];
const BACKEND_COLUMN = { en: 0, 'zh-CN': 1, kk: 2 };
const LOCALE = { ru: 'ru-RU', en: 'en-US', 'zh-CN': 'zh-CN', kk: 'kk-KZ' };
let lang = 'ru';
let S = { settings: {}, sessions: [], current: null, repos: [], mcp: { presets: [] } };
let busy = false, busyAt = 0, statusText = '', renderedChat = null, uiReady = false;
let draftTimer = 0, toastTimer = 0, tokenFrame = 0, confirmAction = null, pendingFeedback = '';
let modelTab = 'gguf', connTab = 'catalog', registryCursor = '', repoAgentFiles = [];
const pendingTokens = new Map();
const workOpen = new Map();

/* ---------------- host bridge ---------------- */
const inHost = !!window.chrome?.webview;
function host(action, data = {}) {
  if (inHost) window.chrome.webview.postMessage(JSON.stringify({ action, data }));
  else console.log('host →', action, data);
}
window.addEventListener('error', e => host('uiError', { message: String(e.message || 'Script error').slice(0, 300), line: String(e.lineno || 0) }));
window.addEventListener('unhandledrejection', () => host('uiError', { message: 'Unhandled promise rejection', line: '0' }));

/* ---------------- i18n ---------------- */
function t(key, vars) {
  const entry = DATA.ui[key];
  let s = entry ? (entry[lang] ?? entry.ru) : key;
  if (vars) s = s.replace(/\{(\w+)\}/g, (_, k) => (vars[k] ?? ''));
  return s;
}
let backendPattern = null;
/** Translates text produced by the C# host (written in Russian) fragment by fragment. */
function tr(text) {
  if (text == null) return '';
  text = String(text);
  if (lang === 'ru' || !text || !/[А-Яа-яЁё]/.test(text)) return text;
  if (!backendPattern) {
    const keys = Object.keys(DATA.backend).sort((a, b) => b.length - a.length);
    backendPattern = new RegExp(keys.map(k => k.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')).join('|'), 'g');
  }
  const column = BACKEND_COLUMN[lang];
  return text.replace(backendPattern, m => DATA.backend[m]?.[column] || m);
}
function applyI18n(root = document) {
  document.documentElement.lang = lang === 'zh-CN' ? 'zh-CN' : lang;
  root.querySelectorAll('[data-i18n]').forEach(el => { el.textContent = t(el.dataset.i18n); });
  root.querySelectorAll('[data-i18n-html]').forEach(el => { el.innerHTML = t(el.dataset.i18nHtml); });
  for (const [attr, key] of [['placeholder', 'i18nPlaceholder'], ['title', 'i18nTitle'], ['aria-label', 'i18nAria']])
    root.querySelectorAll(`[data-${attr === 'aria-label' ? 'i18n-aria' : 'i18n-' + attr}]`).forEach(el => el.setAttribute(attr, t(el.dataset[key])));
}
function setLanguage(next) {
  next = LANGS.includes(next) ? next : 'ru';
  if (next === lang && document.documentElement.dataset.langApplied) return;
  lang = next; document.documentElement.dataset.langApplied = '1';
  applyI18n(); renderAll();
}
const fmtNumber = (n, digits = 1) => Number(n || 0).toLocaleString(LOCALE[lang], { maximumFractionDigits: digits });
const fmtBytes = b => b >= 1e9 ? t('unit.gb', { n: fmtNumber(b / 1e9, 2) }) : b >= 1e6 ? t('unit.mb', { n: fmtNumber(b / 1e6, 0) }) : t('unit.kb', { n: fmtNumber(b / 1024, 1) });
function elapsed(seconds) { const s = Math.max(0, Math.floor(seconds)); return s >= 60 ? t('time.minSec', { m: Math.floor(s / 60), s: s % 60 }) : t('time.sec', { s }); }

/* ---------------- theme ---------------- */
const darkQuery = window.matchMedia('(prefers-color-scheme: dark)');
function applyTheme(theme) {
  const resolved = theme === 'light' || theme === 'dark' ? theme : (darkQuery.matches ? 'dark' : 'light');
  document.documentElement.dataset.theme = resolved;
}
darkQuery.addEventListener?.('change', () => applyTheme(S.settings.interfaceTheme));

/* ---------------- helpers ---------------- */
function el(tag, cls, text) { const e = document.createElement(tag); if (cls) e.className = cls; if (text != null) e.textContent = text; return e; }
function icon(name) { const s = document.createElementNS('http://www.w3.org/2000/svg', 'svg'); const u = document.createElementNS('http://www.w3.org/2000/svg', 'use'); u.setAttribute('href', '#i-' + name); s.append(u); return s; }
function iconBtn(name, label, onClick, cls = 'icon-btn') { const b = el('button', cls); b.type = 'button'; b.append(icon(name)); b.title = label; b.setAttribute('aria-label', label); b.onclick = onClick; return b; }
function btn(label, onClick, cls = 'btn') { const b = el('button', cls, label); b.type = 'button'; b.onclick = onClick; return b; }
async function copyText(text) {
  try { await navigator.clipboard.writeText(text); return true; }
  catch { const a = el('textarea'); a.value = text; a.style.cssText = 'position:fixed;opacity:0'; document.body.append(a); a.select(); let ok = false; try { ok = document.execCommand('copy'); } catch { } a.remove(); return ok; }
}
function toast(text, action) {
  $('toast-text').textContent = text;
  const b = $('toast-action'); b.hidden = !action;
  if (action) { b.textContent = action.label; b.onclick = () => { $('toast').hidden = true; action.run(); }; }
  $('toast').hidden = false; clearTimeout(toastTimer);
  toastTimer = setTimeout(() => { $('toast').hidden = true; }, action ? 15000 : 6000);
}

/* ---------------- markdown ---------------- */
function inline(text, parent) {
  const re = /(`+)([^`]+?)\1|\*\*([^*]+)\*\*|__([^_]+)__|\*([^*\s][^*]*?)\*|_([^_\s][^_]*?)_|\[([^\]]+)\]\((https?:\/\/[^\s)]+)\)|(https?:\/\/[^\s<>()]+[^\s<>().,;:!?])/g;
  let last = 0, m;
  while ((m = re.exec(text))) {
    if (m.index > last) parent.append(text.slice(last, m.index));
    if (m[2] != null) parent.append(el('code', null, m[2]));
    else if (m[3] != null || m[4] != null) { const b = el('strong'); inline(m[3] ?? m[4], b); parent.append(b); }
    else if (m[5] != null || m[6] != null) { const i = el('em'); inline(m[5] ?? m[6], i); parent.append(i); }
    else if (m[7] != null) { const a = el('a', null, m[7]); a.title = m[8]; parent.append(a); }
    else if (m[9] != null) { const a = el('a', null, m[9]); a.title = m[9]; parent.append(a); }
    last = re.lastIndex;
  }
  if (last < text.length) parent.append(text.slice(last));
}
function codeBlock(code, language) {
  const box = el('div', 'codeblock'); const head = el('div', 'code-head');
  head.append(el('span', null, language || t('code.label')));
  const copy = el('button'); copy.type = 'button'; copy.append(icon('copy'), el('span', null, t('common.copy')));
  copy.onclick = async () => { if (await copyText(code)) { copy.lastChild.textContent = t('common.copied'); setTimeout(() => { copy.lastChild.textContent = t('common.copy'); }, 1500); } };
  head.append(copy);
  const pre = el('pre'); pre.append(el('code', null, code));
  box.append(head, pre); return box;
}
function renderMarkdown(target, source) {
  target.replaceChildren();
  const lines = String(source || '').replace(/\r\n?/g, '\n').split('\n');
  let i = 0, para = [];
  const flush = () => { if (para.length) { const p = el('p'); inline(para.join('\n'), p); target.append(p); para = []; } };
  while (i < lines.length) {
    const line = lines[i];
    const fence = line.match(/^\s*(```+|~~~+)\s*([\w#+.-]*)\s*$/);
    if (fence) {
      flush(); const marker = fence[1]; const code = []; i++;
      while (i < lines.length && !lines[i].trim().startsWith(marker)) code.push(lines[i++]);
      i++; target.append(codeBlock(code.join('\n'), fence[2])); continue;
    }
    if (!line.trim()) { flush(); i++; continue; }
    const h = line.match(/^(#{1,4})\s+(.*)$/);
    if (h) { flush(); const e = el('h' + h[1].length); inline(h[2], e); target.append(e); i++; continue; }
    if (/^\s*([-*_])(\s*\1){2,}\s*$/.test(line)) { flush(); target.append(el('hr')); i++; continue; }
    if (/^\s*>/.test(line)) {
      flush(); const q = []; while (i < lines.length && /^\s*>/.test(lines[i])) q.push(lines[i++].replace(/^\s*>\s?/, ''));
      const b = el('blockquote'); renderMarkdown(b, q.join('\n')); target.append(b); continue;
    }
    if (/^\s*\|.*\|\s*$/.test(line) && i + 1 < lines.length && /^\s*\|?\s*:?-{2,}/.test(lines[i + 1])) {
      flush(); const cells = r => r.trim().replace(/^\||\|$/g, '').split('|').map(c => c.trim());
      const table = el('table'), thead = el('thead'), tr0 = el('tr');
      for (const c of cells(line)) { const th = el('th'); inline(c, th); tr0.append(th); }
      thead.append(tr0); table.append(thead); i += 2; const tbody = el('tbody');
      while (i < lines.length && /^\s*\|.*\|\s*$/.test(lines[i])) { const r = el('tr'); for (const c of cells(lines[i++])) { const td = el('td'); inline(c, td); r.append(td); } tbody.append(r); }
      table.append(tbody); target.append(table); continue;
    }
    const li = line.match(/^(\s*)([-*+]|\d+[.)])\s+(.*)$/);
    if (li) {
      flush(); const ordered = /\d/.test(li[2]); const list = el(ordered ? 'ol' : 'ul');
      if (ordered) list.start = parseInt(li[2], 10) || 1;
      while (i < lines.length) {
        const m = lines[i].match(/^(\s*)([-*+]|\d+[.)])\s+(.*)$/);
        if (!m || /\d/.test(m[2]) !== ordered) break;
        const item = el('li'); inline(m[3], item); list.append(item); i++;
        while (i < lines.length && /^\s{2,}\S/.test(lines[i]) && !/^\s*([-*+]|\d+[.)])\s+/.test(lines[i])) { item.append('\n'); inline(lines[i++].trim(), item); }
      }
      target.append(list); continue;
    }
    para.push(line); i++;
  }
  flush();
}

/* ---------------- menus ---------------- */
let menuAnchor = null;
function closeMenu() { $('menu').hidden = true; if (menuAnchor) menuAnchor.setAttribute('aria-expanded', 'false'); menuAnchor = null; }
function openMenu(anchor, items, { place = 'below', align = 'start' } = {}) {
  if (menuAnchor === anchor) { closeMenu(); return; }
  closeMenu(); const menu = $('menu'); menu.replaceChildren();
  for (const it of items) {
    if (it === '-') { menu.append(el('hr')); continue; }
    if (it.header) { menu.append(el('div', 'mh', it.header)); continue; }
    const b = el('button', 'mi' + (it.danger ? ' danger' : '')); b.type = 'button'; b.setAttribute('role', 'menuitem'); b.disabled = !!it.disabled;
    if (it.icon) b.append(icon(it.icon)); else if (it.image) { const img = el('img', 'avatar xs'); img.src = it.image; img.alt = ''; b.append(img); }
    const txt = el('span', 'txt'); txt.append(el('span', null, it.label)); if (it.sub) txt.append(el('small', null, it.sub)); b.append(txt);
    if (it.checked) { const c = icon('check'); c.classList.add('tick'); b.append(c); }
    b.onclick = () => { closeMenu(); it.run?.(); };
    menu.append(b);
  }
  menu.hidden = false; menuAnchor = anchor; anchor.setAttribute('aria-expanded', 'true');
  const r = anchor.getBoundingClientRect(), mw = menu.offsetWidth, mh = menu.offsetHeight;
  let x = align === 'end' ? r.right - mw : r.left;
  let y = place === 'above' ? r.top - mh - 6 : r.bottom + 6;
  if (y + mh > innerHeight - 8) y = Math.max(8, r.top - mh - 6);
  if (y < 8) y = Math.min(innerHeight - mh - 8, r.bottom + 6);
  x = Math.max(8, Math.min(x, innerWidth - mw - 8));
  menu.style.left = x + 'px'; menu.style.top = y + 'px';
  menu.querySelector('.mi:not(:disabled)')?.focus({ preventScroll: true });
}
document.addEventListener('pointerdown', e => { if (!$('menu').hidden && !$('menu').contains(e.target) && !menuAnchor?.contains(e.target)) closeMenu(); });
$('menu').addEventListener('keydown', e => {
  const items = [...$('menu').querySelectorAll('.mi:not(:disabled)')]; const i = items.indexOf(document.activeElement);
  if (e.key === 'ArrowDown') { e.preventDefault(); items[(i + 1) % items.length]?.focus({ preventScroll: true }); }
  if (e.key === 'ArrowUp') { e.preventDefault(); items[(i - 1 + items.length) % items.length]?.focus({ preventScroll: true }); }
  if (e.key === 'Escape') { const a = menuAnchor; closeMenu(); a?.focus({ preventScroll: true }); }
});

/* ---------------- dialogs ---------------- */
let openDialogId = null, dialogReturn = null;
function openDialog(id) {
  closeMenu();
  if (!openDialogId) dialogReturn = document.activeElement;
  document.querySelectorAll('.dialog').forEach(d => { d.hidden = d.id !== id; });
  $('overlay').hidden = false; openDialogId = id; $('app').inert = true;
  setTimeout(() => $(id).querySelector('[autofocus],input:not([type=hidden]):not([type=checkbox]):not([type=radio]),select,textarea,button:not([data-close])')?.focus({ preventScroll: true }), 30);
}
// The progress dialog may be hidden while a download continues; progress stays in the status line.
let setupRunning = false, modelsClosedAt = 0;
function closeDialog() {
  if (!openDialogId) return;
  if (openDialogId === 'dlg-models') modelsClosedAt = Date.now();
  $(openDialogId).hidden = true; $('overlay').hidden = true; openDialogId = null; $('app').inert = false;
  (dialogReturn && document.contains(dialogReturn) ? dialogReturn : $('prompt')).focus?.();
}
document.querySelectorAll('[data-close]').forEach(b => b.addEventListener('click', closeDialog));
$('overlay').addEventListener('pointerdown', e => { if (e.target === $('overlay')) closeDialog(); });
document.addEventListener('keydown', e => {
  if (e.key === 'Tab' && openDialogId) {
    const nodes = [...$(openDialogId).querySelectorAll('button,input,select,textarea,summary,[tabindex="0"]')].filter(x => !x.disabled && x.getClientRects().length);
    if (!nodes.length) return; const first = nodes[0], last = nodes.at(-1);
    if (e.shiftKey && document.activeElement === first) { e.preventDefault(); last.focus({ preventScroll: true }); }
    else if (!e.shiftKey && document.activeElement === last) { e.preventDefault(); first.focus({ preventScroll: true }); }
  }
});
function confirmDialog(title, text, yesLabel, run) {
  $('confirm-title').textContent = title; $('confirm-text').textContent = text; $('confirm-yes').textContent = yesLabel; confirmAction = run; openDialog('dlg-confirm');
}
$('confirm-yes').onclick = () => { const run = confirmAction; confirmAction = null; closeDialog(); run?.(); };

/* ---------------- sidebar & history ---------------- */
function chatTitle(c) { return c?.title && c.title !== 'Новый чат' ? c.title : t('chat.untitled'); }
function dayGroup(date) {
  const d = new Date(date); if (isNaN(d)) return 'older';
  const today = new Date(); today.setHours(0, 0, 0, 0);
  const diff = (today - new Date(d.getFullYear(), d.getMonth(), d.getDate())) / 864e5;
  return diff <= 0 ? 'today' : diff <= 1 ? 'yesterday' : diff <= 7 ? 'week' : diff <= 30 ? 'month' : 'older';
}
function renderHistory() {
  const box = $('history'); box.replaceChildren();
  const q = $('search').value.trim().toLocaleLowerCase();
  const sessions = (S.sessions || []).filter(c => !q || chatTitle(c).toLocaleLowerCase().includes(q));
  if (!sessions.length) { box.append(el('p', 'empty-history', q ? t('nav.noMatches') : t('nav.noChats'))); return; }
  let group = '';
  for (const c of sessions) {
    const g = dayGroup(c.updatedAt);
    if (g !== group) { group = g; box.append(el('h5', null, t('group.' + g))); }
    const row = el('div', 'chat-row' + (c.id === S.current?.id ? ' active' : ''));
    const link = el('button', 'chat-link', chatTitle(c)); link.type = 'button'; link.title = chatTitle(c); link.disabled = busy;
    if (c.id === S.current?.id) link.setAttribute('aria-current', 'page');
    link.onclick = () => { if (c.id !== S.current?.id) { flushDraft(); host('selectChat', { id: c.id }); } };
    const more = iconBtn('more', t('chat.actions', { title: chatTitle(c) }), () => openMenu(more, [
      { icon: 'edit', label: t('chat.rename'), run: () => { $('rename-input').value = chatTitle(c); $('rename-form').dataset.id = c.id; openDialog('dlg-rename'); } },
      { icon: 'trash', label: t('common.delete'), danger: true, run: () => confirmDialog(t('chat.deleteTitle'), t('chat.deleteText'), t('common.delete'), () => host('deleteChat', { id: c.id })) },
    ]), 'chat-more');
    more.disabled = busy; more.setAttribute('aria-haspopup', 'menu');
    row.append(link, more); box.append(row);
  }
}
$('search').addEventListener('input', renderHistory);
$('search-toggle').onclick = () => { const box = $('side-search'); box.hidden = !box.hidden; if (!box.hidden) $('search').focus({ preventScroll: true }); else { $('search').value = ''; renderHistory(); } };
$('rename-form').onsubmit = e => { e.preventDefault(); host('renameChat', { id: e.target.dataset.id, title: $('rename-input').value.trim() }); closeDialog(); };
function newChat() { if (busy) return; flushDraft(); host('newChat'); setTimeout(() => $('prompt').focus({ preventScroll: true }), 50); }
$('new-chat').onclick = newChat; $('new-chat-top').onclick = newChat; $('logo-btn').onclick = newChat;
function setCollapsed(v) { $('app').classList.toggle('collapsed', v); try { localStorage.setItem('capychat.sidebar', v ? '1' : '0'); } catch { } if (uiReady) watchLoad(); }
$('collapse-btn').onclick = () => setCollapsed(true); $('expand-btn').onclick = () => setCollapsed(false);
try { if (localStorage.getItem('capychat.sidebar') === '1') setCollapsed(true); } catch { }
$('nav-capybrowser').onclick = () => openCapy();
$('nav-connections').onclick = () => openConnections();
$('nav-models').onclick = () => openModels();
$('profile-btn').onclick = () => openMenu($('profile-btn'), [
  { icon: 'settings', label: t('nav.settings'), run: () => openSettings('general') },
  { icon: 'cube', label: t('nav.models'), run: () => openModels() },
  { icon: 'plug', label: t('nav.connections'), run: () => openConnections() },
  '-', { header: t('settings.language') },
  ...LANGS.map(l => ({ label: DATA.languageNames[l], checked: lang === l, run: () => chooseLanguage(l) })),
  '-', { header: t('settings.theme') },
  ...['system', 'dark', 'light'].map(th => ({ label: t('theme.' + th), checked: (S.settings.interfaceTheme || 'system') === th, run: () => chooseTheme(th) })),
  '-', { icon: 'folder', label: t('settings.dataFolder'), run: () => host('openFolder') },
], { place: 'above' });
function chooseLanguage(l) { setLanguage(l); S.settings.interfaceLanguage = l; host('interfaceLanguage', { language: l }); }
function chooseTheme(th) { S.settings.interfaceTheme = th; applyTheme(th); host('uiTheme', { theme: th }); }

/* ---------------- top bar ---------------- */
$('topbar').addEventListener('pointerdown', e => { if (e.button === 0 && !e.target.closest('button')) host('window', { command: 'drag' }); });
$('topbar').addEventListener('dblclick', e => { if (!e.target.closest('button')) host('window', { command: 'fullscreen' }); });
$('win-min').onclick = () => host('window', { command: 'minimize' });
$('win-max').onclick = () => host('window', { command: 'fullscreen' });
$('win-close').onclick = () => host('window', { command: 'close' });
$('capy-pill').onclick = () => openCapy();
$('share-btn').onclick = () => openMenu($('share-btn'), [
  { icon: 'file', label: t('share.export'), sub: t('share.exportSub'), run: () => host('export') },
  { icon: 'zip', label: t('share.zip'), sub: t('share.zipSub'), run: () => host('zip') },
  { icon: 'copy', label: t('share.copy'), run: () => host('copy') },
  '-', { icon: 'folder', label: t('settings.dataFolder'), run: () => host('openFolder') },
], { align: 'end' });

function activeModelName() {
  const s = S.settings;
  if (S.activeModelName) return S.activeModelName;
  if (s.mode === 4) return 'CapyRiver Core 4B';
  if (s.mode === 3) return (s.peftAdapterId?.split('/').at(-1) || 'Qwen2.5-Coder 7B') + ' · LoRA';
  if (s.mode === 0) return S.airCatalog?.find(m => m.active)?.name || 'AirLLM';
  if (s.mode === 1) return s.modelId || 'LM Studio';
  if (s.mode === 2 && !s.ggufModel) return t('model.choose');
  return (s.ggufModel || '').split(/[\\/]/).pop()?.replace(/\.gguf$/i, '') || 'GGUF';
}
$('model-picker').onclick = () => {
  const items = [{ header: t('picker.header') }];
  for (const m of (S.modelCatalog || []).filter(m => m.installed))
    items.push({ image: DATA.avatar, label: m.name, sub: t('picker.gguf') + ' · ' + fmtBytes(m.bytes), checked: m.active && S.settings.mode === 2, disabled: busy || !!m.problem, run: () => host('chooseModel', { id: m.id }) });
  for (const m of (S.airCatalog || []).filter(m => m.installed))
    items.push({ image: DATA.avatar, label: m.name, sub: 'AirLLM', checked: m.active && S.settings.mode === 0, disabled: busy, run: () => host('chooseAirModel', { id: m.id }) });
  if (S.noraV3Ready) items.push({ image: DATA.avatar, label: 'CapyRiver Core 4B', sub: t('picker.v3'), checked: S.settings.mode === 4, disabled: busy, run: () => host('chooseNoraV3') });
  if (items.length === 1) items.push({ label: t('picker.none'), sub: t('picker.noneSub'), disabled: true });
  items.push('-', { icon: 'cube', label: t('picker.all'), run: () => openModels() }, { icon: 'settings', label: t('picker.settings'), run: () => openSettings('model') });
  openMenu($('model-picker'), items);
};

/* ---------------- thread ---------------- */
function nearBottom() { const s = $('scroll'); return s.scrollHeight - s.scrollTop - s.clientHeight < 120; }
function scrollBottom() { const s = $('scroll'); s.scrollTop = s.scrollHeight; }
function workNode(m) {
  if (!m.startedAt && !(m.work || []).length) return null;
  const d = el('details', 'work'); d.dataset.message = m.id; d.open = workOpen.get(m.id) || false;
  d.ontoggle = () => workOpen.set(m.id, d.open);
  const s = el('summary'); s.append(icon('clock'), el('span', 'work-label', workLabel(m)), icon('chevron')); d.append(s);
  const list = el('ol');
  for (const step of m.work || []) {
    const li = el('li'), time = el('time');
    time.textContent = step.at ? new Date(step.at).toLocaleTimeString(LOCALE[lang], { hour: '2-digit', minute: '2-digit', second: '2-digit' }) : '';
    li.append(time, el('span', null, redact(tr(step.text)))); list.append(li);
  }
  d.append(list, el('div', 'note', t('work.note')));
  return d;
}
function workSeconds(m) { return m.state === 'streaming' && m.startedAt ? (Date.now() - Date.parse(m.startedAt)) / 1000 : (m.elapsedSeconds || 0); }
function workLabel(m) {
  const time = elapsed(workSeconds(m));
  if (m.state === 'streaming') return t('work.running', { time });
  if (m.taskPending || m.taskStatus === 'paused') return t('work.paused', { time });
  return m.state === 'complete' ? t('work.done', { time }) : t('work.ended', { time });
}
function redact(v) { return String(v).replace(/\bBearer\s+[^\s"'<>]+/gi, 'Bearer [redacted]').replace(/\b(?:gh[pousr]_[A-Za-z0-9_]+|github_pat_[A-Za-z0-9_]+)\b/g, '[redacted]'); }
function filesNode(m) {
  if (!(m.artifacts || []).length) return null;
  const box = el('div', 'files');
  for (const a of m.artifacts) {
    const card = el('div', 'file-card');
    if (a.kind === 'image' && /^data:image\/png;base64,[A-Za-z0-9+/=]+$/.test(a.dataUrl || '')) { const img = el('img'); img.src = a.dataUrl; img.alt = a.name; card.append(img); }
    else { const fi = el('span', 'fi'); fi.append(icon(a.kind === 'zip' ? 'zip' : a.kind === 'video' ? 'video' : 'file')); card.append(fi); }
    const meta = el('div', 'meta'); meta.append(el('strong', null, a.name), el('small', null, fmtBytes(a.bytes) + ' · ' + t('kind.' + (['image', 'zip', 'video'].includes(a.kind) ? a.kind : 'file'))));
    const save = iconBtn('download', t('file.save'), () => host('artifactSave', { id: a.id })); save.disabled = busy;
    const copy = iconBtn('folder', t('file.toFolder'), () => host('artifactCopy', { id: a.id })); copy.disabled = busy;
    card.append(meta, save, copy); box.append(card);
  }
  return box;
}
function offerNode(m) {
  if (m.role !== 'assistant' || !m.connectionOffer || m.connectionDismissed) return null;
  const p = S.mcp?.presets?.find(x => x.id === m.connectionOffer); if (p?.connected) return null;
  const box = el('div', 'offer'); const fi = el('span', 'capy-icon'); fi.append(icon('plug'));
  const meta = el('div', 'meta'); meta.append(el('strong', null, tr(p?.name || m.connectionOffer)), el('small', null, t('offer.text')));
  const later = btn(t('offer.later'), () => host('connectorLater', { id: m.id })); later.disabled = busy;
  const go = btn(t('common.connect'), () => host('connectorCard', { id: m.connectionOffer }), 'btn primary'); go.disabled = busy;
  box.append(fi, meta, later, go); return box;
}
function messageNode(m) {
  const node = el('article', 'msg ' + (m.role === 'user' ? 'user' : 'assistant')); node.id = 'msg-' + m.id;
  if (m.role === 'user') {
    node.append(el('div', 'bubble', m.text));
    const actions = el('div', 'msg-actions'); actions.append(iconBtn('copy', t('common.copy'), () => host('copyMessage', { id: m.id }))); node.append(actions);
    return node;
  }
  const av = el('img', 'avatar'); av.src = DATA.avatar; av.alt = ''; node.append(av);
  const work = workNode(m); if (work) node.append(work);
  const content = el('div', 'md');
  if (m.state === 'error') { const n = el('div', 'notice err'); n.append(icon('warn'), el('span', null, tr(m.text) || t('msg.error'))); content.append(n); }
  else if (!m.text && m.state === 'streaming') { const ty = el('div', 'typing'); ty.append(el('i'), el('i'), el('i')); content.append(ty); }
  else renderMarkdown(content, m.text);
  node.append(content);
  if (m.limitReached) { const n = el('div', 'notice'); n.append(icon('warn'), el('span', null, t('msg.limit'))); node.append(n); }
  if (m.loopStopped) { const n = el('div', 'notice'); n.append(icon('warn'), el('span', null, t('msg.loop'))); node.append(n); }
  if (['cancelled', 'interrupted'].includes(m.state)) { const n = el('div', 'notice'); n.append(icon('stop'), el('span', null, t('msg.' + m.state))); node.append(n); }
  if (m.taskPending && m.taskId && m.state !== 'streaming') { const r = btn(t('msg.resume'), () => { if (!busy) { flushDraft(); host('resumeTask', { taskId: m.taskId }); } }, 'btn resume'); r.disabled = busy; node.append(r); }
  const files = filesNode(m); if (files) node.append(files);
  const offer = offerNode(m); if (offer) node.append(offer);
  if (m.text && m.state !== 'streaming') {
    const actions = el('div', 'msg-actions');
    actions.append(iconBtn('copy', t('common.copy'), () => host('copyMessage', { id: m.id })));
    if (m.state === 'complete') {
      const like = iconBtn('like', t('msg.like'), () => host('feedback', { id: m.id, rating: m.rating === 1 ? 0 : 1, note: '' }));
      const dislike = iconBtn('dislike', t('msg.dislike'), () => { if (m.rating === -1) host('feedback', { id: m.id, rating: 0, note: '' }); else { pendingFeedback = m.id; $('feedback-note').value = m.feedbackNote || ''; openDialog('dlg-feedback'); } });
      like.setAttribute('aria-pressed', String(m.rating === 1)); dislike.setAttribute('aria-pressed', String(m.rating === -1));
      like.disabled = dislike.disabled = busy; actions.append(like, dislike);
    }
    node.append(actions);
  }
  return node;
}
function renderThread() {
  const c = S.current; const messages = c?.messages || [];
  const changedChat = renderedChat !== c?.id;
  const follow = changedChat || nearBottom(); const oldTop = $('scroll').scrollTop;
  $('thread').replaceChildren(...messages.map(messageNode));
  const empty = !messages.length && !document.querySelector('.approval');
  $('main').classList.toggle('empty', empty);
  $('hero').hidden = !empty; $('suggestions').hidden = !empty;
  $('hero-title').textContent = t('hero.title');
  if (changedChat) { renderedChat = c?.id; $('prompt').value = c?.draft || ''; autosize(); }
  if (follow) scrollBottom(); else $('scroll').scrollTop = oldTop;
}
$('feedback-save').onclick = () => { host('feedback', { id: pendingFeedback, rating: -1, note: $('feedback-note').value }); closeDialog(); };

/* streaming: the host sends the full text so far */
function queueToken(data) {
  pendingTokens.set(data.id, data.text);
  const msg = S.current?.messages?.find(m => m.id === data.id); if (msg) msg.text = data.text;
  if (tokenFrame) return;
  tokenFrame = requestAnimationFrame(() => {
    tokenFrame = 0; const follow = nearBottom();
    for (const [id, text] of pendingTokens) { const target = $('msg-' + id)?.querySelector('.md'); if (target) renderMarkdown(target, text); }
    pendingTokens.clear(); if (follow) scrollBottom();
  });
}
function updateWork(data) {
  const msg = S.current?.messages?.find(x => x.id === data.id); if (!msg) return;
  msg.work = data.steps; msg.startedAt = data.startedAt;
  const node = $('msg-' + msg.id); if (!node) return;
  const old = node.querySelector('.work'); if (old) workOpen.set(msg.id, old.open);
  const w = workNode(msg); if (!w) return;
  if (old) old.replaceWith(w); else node.querySelector('.avatar').after(w);
}

/* ---------------- approvals ---------------- */
function showApproval(data) {
  closeMenu(); if (openDialogId && openDialogId !== 'dlg-progress') closeDialog();
  if ($('approval-' + data.id)) return;
  const card = el('section', 'approval'); card.id = 'approval-' + data.id; card.setAttribute('role', 'region'); card.setAttribute('aria-label', tr(data.title));
  const k = el('div', 'kicker'); k.append(icon('shield'), el('span', null, t('approval.kicker')));
  const actions = el('div', 'actions');
  for (const [allow, label] of [[true, t('approval.allow')], [false, t('approval.deny')]]) {
    const b = btn(label, () => { actions.querySelectorAll('button').forEach(x => { x.disabled = true; }); host('approvalDecision', { id: data.id, allow }); }, allow ? 'btn primary' : 'btn');
    actions.append(b);
  }
  card.append(k, el('h3', null, tr(data.title)), el('pre', null, tr(data.description)), actions, el('small', null, t('approval.note')));
  $('approvals').append(card); $('main').classList.remove('empty'); $('hero').hidden = true; $('suggestions').hidden = true;
  $('scroll').scrollTop = $('scroll').scrollHeight; actions.firstChild.focus({ preventScroll: true });
}

/* ---------------- composer ---------------- */
function autosize() { const p = $('prompt'); p.style.height = 'auto'; p.style.height = Math.min(p.scrollHeight, innerHeight * 0.4) + 'px'; }
function flushDraft() { clearTimeout(draftTimer); if (S.current) host('draft', { id: S.current.id, text: $('prompt').value }); }
$('prompt').addEventListener('input', () => { autosize(); updateSend(); clearTimeout(draftTimer); draftTimer = setTimeout(flushDraft, 500); });
$('prompt').addEventListener('keydown', e => { if (e.key === 'Enter' && !e.shiftKey && !e.isComposing) { e.preventDefault(); send(); } });
$('prompt').addEventListener('blur', flushDraft);
$('composer').onsubmit = e => { e.preventDefault(); send(); };
function send() {
  if (busy) { host('stop'); return; }
  const text = $('prompt').value.trim(); if (!text) return;
  clearTimeout(draftTimer); host('send', { text }); $('prompt').value = ''; autosize(); updateSend();
}
function updateSend() {
  const b = $('send-btn'); b.replaceChildren(icon(busy ? 'stop' : 'up'));
  const label = busy ? t('composer.stop') : t('composer.send'); b.title = label; b.setAttribute('aria-label', label);
  b.disabled = !busy && !$('prompt').value.trim();
}
function thinkingSupported() {
  const s = S.settings; if (s.mode === 3 || s.mode === 4) return false;
  const active = (s.mode === 0 ? S.airCatalog : S.modelCatalog)?.find(x => x.active);
  return !(active && active.thinking === false);
}
function renderComposer() {
  const s = S.settings; const agentOn = s.unifiedAgent !== false;
  $('agent-pill').setAttribute('aria-checked', String(agentOn)); $('agent-pill').title = agentOn ? t('composer.agentOn') : t('composer.agentOff');
  $('mode-label').textContent = t('mode.' + (s.responseMode || 0));
  $('access-label').textContent = t('access.short.' + (s.accessMode || 0));
  for (const id of ['agent-pill', 'mode-pill', 'access-pill', 'plus-btn']) $(id).disabled = busy;
  const box = $('attachments'); box.replaceChildren();
  for (const a of S.current?.attachments || []) {
    const chip = el('div', 'att');
    if (a.kind === 'image' && /^data:image\//.test(a.dataUrl || '')) { const img = el('img'); img.src = a.dataUrl; img.alt = ''; chip.append(img); }
    else { const fi = el('span', 'fi'); fi.append(icon('file')); chip.append(fi); }
    chip.append(el('span', null, a.name)); const rm = iconBtn('close', t('composer.removeFile', { name: a.name }), () => host('removeAttachment', { id: a.id }), ''); rm.disabled = busy; chip.append(rm); box.append(chip);
  }
  box.hidden = !box.children.length;
  const repo = (S.repos || []).find(r => r.id === S.current?.repoId);
  $('repo-chip').hidden = !repo; if (repo) $('repo-chip-name').textContent = repo.name;
  updateSend();
}
$('repo-chip-remove').onclick = () => host('attachRepo', { id: '' });
$('agent-pill').onclick = () => host('noraAgent', { enabled: S.settings.unifiedAgent === false });
$('mode-pill').onclick = () => {
  const thinking = thinkingSupported();
  openMenu($('mode-pill'), [0, 1, 2].map(mode => ({ label: t('mode.' + mode), sub: mode === 1 && !thinking ? t('mode.1unsupported') : t('mode.' + mode + 'sub'), checked: (S.settings.responseMode || 0) === mode, disabled: mode === 1 && !thinking, run: () => host('responseMode', { mode }) })), { place: 'above' });
};
$('access-pill').onclick = () => openMenu($('access-pill'), [
  ...[0, 1, 2].map(a => ({ label: t('access.' + a), sub: t('access.' + a + 'hint'), checked: (S.settings.accessMode || 0) === a, run: () => host('workspace', { accessMode: a, toolMode: a === 2 ? true : !!S.settings.toolMode, screenAllowed: !!S.settings.screenAllowed }) })),
  '-', { icon: 'settings', label: t('access.more'), run: () => openSettings('access') },
], { place: 'above' });
$('plus-btn').onclick = () => openMenu($('plus-btn'), [
  { icon: 'file', label: t('plus.files'), sub: t('plus.filesSub'), run: () => host('attachFiles') },
  { icon: 'git', label: t('plus.repo'), sub: t('plus.repoSub'), run: () => openRepo() },
  { icon: 'link', label: t('plus.page'), sub: t('plus.pageSub'), run: () => { $('page-url').value = ''; openDialog('dlg-page'); } },
  { icon: 'video', label: t('plus.video'), sub: t('plus.videoSub'), run: () => host('attachVideo') },
  { icon: 'screen', label: t('plus.screen'), sub: t('plus.screenSub'), run: () => host('screenshot') },
  '-', { icon: 'globe', label: 'CapyBrowser', sub: t('plus.capySub'), run: () => openCapy() },
], { place: 'above' });
document.querySelectorAll('[data-suggest]').forEach(b => b.onclick = () => {
  const kind = b.dataset.suggest;
  if (kind === 'repo') { openRepo(); return; }
  if (kind === 'web' && !capyPreset()?.connected) { openCapy(); return; }
  $('prompt').value = t('suggest.' + kind + 'Prompt'); autosize(); updateSend(); $('prompt').focus({ preventScroll: true });
});
$('page-form').onsubmit = e => { e.preventDefault(); host('readPage', { url: $('page-url').value.trim() }); };

/* busy & status */
function setBusy(value) {
  busy = !!value; busyAt = Date.now();
  renderComposer(); renderHistory();
  document.querySelectorAll('.msg-actions button, .file-card button, .offer button, .resume').forEach(b => { b.disabled = busy; });
  if (openDialogId === 'dlg-models') renderModels();
  if (openDialogId === 'dlg-connections') renderConnections();
  if (openDialogId === 'dlg-capy') renderCapy();
  renderStatus();
}
function setStatus(text) { statusText = tr(text); renderStatus(); }
function renderStatus() {
  let text = '';
  if (busy) { const s = Math.floor((Date.now() - busyAt) / 1000); text = `${Math.floor(s / 60)}:${String(s % 60).padStart(2, '0')}` + (statusText ? ' · ' + statusText : ''); }
  $('status').textContent = text; $('status').title = text; $('status-sep').hidden = !text;
}
setInterval(() => {
  if (busy) renderStatus();
  document.querySelectorAll('details.work').forEach(d => { const m = S.current?.messages?.find(x => x.id === d.dataset.message); if (m?.state === 'streaming') d.querySelector('.work-label').textContent = workLabel(m); });
}, 1000);

/* ---------------- settings ---------------- */
function openSettings(tab = 'general') { fillSettings(); selectSettingsTab(tab); openDialog('dlg-settings'); }
function selectSettingsTab(tab) {
  document.querySelectorAll('#settings-tabs button').forEach(b => b.classList.toggle('on', b.dataset.tab === tab));
  document.querySelectorAll('.tab-panels .panel').forEach(p => { p.hidden = p.dataset.panel !== tab; });
}
document.querySelectorAll('#settings-tabs button').forEach(b => b.onclick = () => selectSettingsTab(b.dataset.tab));
function fillSettings() {
  const s = S.settings;
  $('theme-select').value = s.interfaceTheme || 'system'; $('lang-select').value = lang;
  $('cross-memory').checked = !!s.crossChatMemory; $('memory-note').value = S.current?.memoryNote || '';
  $('s-mode').value = String(s.mode ?? 2); $('s-python').value = s.python || ''; $('s-path').value = s.modelPath || '';
  $('s-endpoint').value = s.endpoint || ''; $('s-model').value = s.modelId || ''; $('s-llama').value = s.llamaServer || ''; $('s-gguf').value = s.ggufModel || '';
  $('s-cpu').value = s.cpuOnly ? '1' : '0'; $('s-context').value = String(s.contextTokens || 4096); $('s-tokens').value = s.maxTokens || 512; $('s-temp').value = s.temperature ?? 0.7;
  $('s-system').value = s.systemPrompt || ''; $('s-vision-endpoint').value = s.visionEndpoint || 'http://127.0.0.1:1234/v1'; $('s-vision-model').value = s.visionModel || '';
  engineFields();
  $('agent-switch').checked = s.unifiedAgent !== false;
  const exp = $('experimental-select'); exp.replaceChildren(new Option(t('agent.experimentalOff'), ''));
  for (const p of S.experimentalProfiles || []) exp.add(new Option(tr(p.name), p.id));
  exp.value = s.experimentalProfileId || '';
  $('skills-enabled').checked = s.skillsEnabled !== false; $('skills-auto').checked = s.skillsAuto !== false;
  const enabledSkills = new Set(s.skillIds || []); const list = $('skill-list'); list.replaceChildren();
  for (const sk of S.skills || []) { const l = el('label'); const c = el('input'); c.type = 'checkbox'; c.value = sk.id; c.checked = enabledSkills.has(sk.id); const txt = el('span'); txt.append(el('span', null, tr(sk.name)), el('small', null, tr(sk.description))); l.append(c, txt); list.append(l); }
  const profiles = $('profile-list'); profiles.replaceChildren();
  for (const p of S.agentProfiles || []) { const d = el('div', 'pi'); d.append(el('span', null, tr(p.name)), el('small', null, tr(p.category || p.source || ''))); profiles.append(d); }
  if (!profiles.children.length) profiles.append(el('p', 'hint', t('agent.noProfiles')));
  const access = String(s.accessMode || 0); document.querySelectorAll('input[name="access"]').forEach(r => { r.checked = r.value === access; });
  $('tool-mode').checked = !!s.toolMode; $('allow-screen').checked = !!s.screenAllowed;
  $('output-folder').textContent = s.outputFolder || t('access.noFolder');
  $('ffmpeg-path').textContent = s.ffmpegPath || t('tools.notSet'); $('bandit-path').textContent = s.banditPath || t('tools.notSet');
  $('about-version').textContent = S.appVersion ? 'v' + S.appVersion : '';
}
function engineFields() {
  const m = $('s-mode').value;
  document.querySelectorAll('[data-engine]').forEach(f => { f.hidden = f.dataset.engine !== m; });
  $('s-mode').querySelector('option[value="3"]').disabled = !S.settings.peftAdapterId;
  $('s-mode').querySelector('option[value="4"]').disabled = !S.noraV3Ready;
  for (const o of $('s-context').options) o.disabled = (m === '0' && +o.value > 2048) || (m === '4' && +o.value > 8192);
  $('s-tokens').max = m === '0' ? '1024' : m === '4' ? '2048' : '8192';
}
$('s-mode').onchange = engineFields;
$('theme-select').onchange = () => chooseTheme($('theme-select').value);
$('lang-select').onchange = () => chooseLanguage($('lang-select').value);
$('cross-memory').onchange = () => host('crossChatMemory', { enabled: $('cross-memory').checked });
$('memory-save').onclick = () => host('memoryNote', { note: $('memory-note').value });
$('open-folder').onclick = () => host('openFolder');
$('model-form').onsubmit = e => {
  e.preventDefault();
  const context = +$('s-context').value, tokens = +$('s-tokens').value;
  if (tokens + 288 > context) { toast(t('model.tooLong')); return; }
  host('settings', { mode: +$('s-mode').value, python: $('s-python').value, modelPath: $('s-path').value, endpoint: $('s-endpoint').value, modelId: $('s-model').value, maxTokens: tokens, contextTokens: context, temperature: +$('s-temp').value, systemPrompt: $('s-system').value, llamaServer: $('s-llama').value, ggufModel: $('s-gguf').value, cpuOnly: $('s-cpu').value === '1', visionEndpoint: $('s-vision-endpoint').value, visionModel: $('s-vision-model').value, ffmpegPath: S.settings.ffmpegPath || '', banditPath: S.settings.banditPath || '' });
};
$('fetch-models').onclick = () => host('models', { endpoint: $('s-endpoint').value });
$('browse-llama').onclick = () => host('browseLlama'); $('browse-gguf').onclick = () => host('browseGguf');
$('default-prompt').onclick = () => host('defaultPrompt');
$('setup-direct').onclick = () => host('setupDirect'); $('setup-fast').onclick = () => host('setupFastQwen'); $('qwen-prompt').onclick = () => host('qwenPrompt');
$('agent-switch').onchange = () => host('noraAgent', { enabled: $('agent-switch').checked });
$('experimental-select').onchange = () => host('experimentalProfile', { id: $('experimental-select').value });
$('skills-save').onclick = () => host('skills', { ids: [...$('skill-list').querySelectorAll('input:checked')].map(c => c.value), enabled: $('skills-enabled').checked, automatic: $('skills-auto').checked });
$('import-agent').onclick = () => host('importAgent'); $('repo-agents').onclick = () => host('repoAgents'); $('install-agency').onclick = () => host('installAgency');
$('access-save').onclick = () => { const a = +(document.querySelector('input[name="access"]:checked')?.value || 0); host('workspace', { accessMode: a, toolMode: $('tool-mode').checked, screenAllowed: $('allow-screen').checked }); toast(t('access.saved')); };
$('choose-output').onclick = () => host('chooseOutput');
$('choose-ffmpeg').onclick = () => host('chooseFfmpeg'); $('choose-bandit').onclick = () => host('chooseBandit');
$('create-video').onclick = () => host('createVideo'); $('check-code').onclick = () => host('checkCode');
$('ra-path').onchange = () => { $('ra-preview').textContent = repoAgentFiles.find(f => f.path === $('ra-path').value)?.preview || ''; };
$('ra-add').onclick = () => { host('addRepoAgent', { path: $('ra-path').value }); closeDialog(); };

/* ---------------- models ---------------- */
// The host answers modelCatalog with 'catalog'; LoRA entries already arrive with every state update,
// so the dialog never asks the host to open itself again (that caused an endless reopen loop).
function openModels(tab) { if (tab) modelTab = tab; selectModelTab(modelTab); if (openDialogId !== 'dlg-models') openDialog('dlg-models'); host('modelCatalog'); }
function selectModelTab(tab) { modelTab = tab; document.querySelectorAll('#model-tabs button').forEach(b => b.classList.toggle('on', b.dataset.mtab === tab)); renderModels(); }
document.querySelectorAll('#model-tabs button').forEach(b => b.onclick = () => selectModelTab(b.dataset.mtab));
$('model-filter').oninput = () => renderModels();
$('pick-2b').onclick = () => host('chooseModel', { id: 'capyriver-2b' });
$('pick-4b').onclick = () => host('chooseNoraV3');
$('setup-peft').onclick = () => host('setupPeft'); $('download-all-peft').onclick = () => host('downloadAllPeft');
$('delete-all-models').onclick = () => host(modelTab === 'air' ? 'deleteAllAirModels' : 'deleteAllModels');
function modelItem({ title, badges = [], desc, small, active, buttons }) {
  const row = el('article', 'item' + (active ? ' active' : '')); const meta = el('div', 'meta'); const h = el('strong', null, title);
  for (const b of badges) h.append(el('span', 'badge' + (b.ok ? ' ok' : ''), b.text));
  meta.append(h); if (desc) meta.append(el('p', null, desc)); if (small) meta.append(el('small', null, small));
  const box = el('div', 'btns'); buttons.forEach(b => box.append(b)); row.append(meta, box); return row;
}
function renderModels() {
  const list = $('model-list'); list.replaceChildren();
  const q = $('model-filter').value.trim().toLocaleLowerCase();
  const match = (...parts) => !q || parts.join(' ').toLocaleLowerCase().includes(q);
  $('peft-bar').hidden = modelTab !== 'peft'; $('delete-all-models').hidden = modelTab === 'peft' || modelTab === 'soup';
  $('soup-intro').hidden = modelTab !== 'soup';
  if (modelTab === 'soup') { renderSoup(list, match); if (!list.children.length) list.append(el('p', 'empty-list', t('models.noMatches'))); return; }
  $('delete-all-models').textContent = modelTab === 'air' ? t('models.deleteAllAir') : t('models.deleteAll');
  $('delete-all-models').disabled = busy || !(modelTab === 'air' ? S.airManagedFilesPresent : S.managedFilesPresent);
  $('pick-2b').disabled = $('pick-4b').disabled = busy;
  if (modelTab === 'peft') {
    const models = S.peftCatalog || [];
    $('peft-summary').textContent = t('models.peftSummary', { n: models.length, d: models.filter(x => x.present).length }) + ' · ' + (S.peftRuntimePresent ? t('models.peftReady') : t('models.peftMissing'));
    $('setup-peft').disabled = busy; $('download-all-peft').disabled = busy || !S.peftRuntimePresent;
    for (const m of models.filter(m => match(m.id))) {
      const pick = btn(m.active ? t('models.check') : t('models.pickBase'), () => host('choosePeft', { id: m.id }), 'btn primary'); pick.disabled = busy || !S.peftRuntimePresent;
      const buttons = [pick];
      if (!m.present) { const d = btn(t('models.loraOnly'), () => host('downloadPeft', { id: m.id })); d.disabled = busy || !S.peftRuntimePresent; buttons.push(d); }
      list.append(modelItem({ title: m.id.split('/').at(-1), active: m.active, badges: m.active ? [{ text: t('models.selected'), ok: true }] : m.present ? [{ text: t('models.downloaded') }] : [], desc: m.id.split('/')[0] + ' · ' + m.sourceLicense, small: fmtBytes(m.weightBytes) + ' · ' + t('models.candidate'), buttons }));
    }
  } else {
    const air = modelTab === 'air';
    const models = (air ? S.airCatalog : S.modelCatalog) || [];
    for (const m of models.filter(m => m.id !== 'capyriver-2b' && match(m.name, m.description, m.id))) {
      const existing = m.id === 'air-existing';
      const label = existing && !m.installed ? t('models.pickFolder') : m.active && m.installed ? t('models.selected') : m.installed ? t('models.select') : m.partial ? t('models.resume') : t('models.download');
      const pick = btn(label, () => host(air ? 'chooseAirModel' : 'chooseModel', { id: m.id }), 'btn' + (m.active && m.installed ? '' : ' primary'));
      if (!m.installed && !existing) pick.prepend(icon('download'));
      pick.disabled = busy || !!m.problem || (m.active && m.installed);
      const buttons = [pick];
      if (m.hasFiles) { const del = iconBtn('trash', t('models.deleteOne', { name: m.name }), () => host(air ? 'deleteAirModel' : 'deleteModel', { id: m.id })); del.disabled = busy || !!m.problem; buttons.push(del); }
      const size = existing ? t('models.localFolder') : fmtBytes(m.bytes);
      const state = m.installed ? t('models.onDisk') : m.partial ? t('models.partial') : t('models.notDownloaded');
      list.append(modelItem({ title: m.name, active: m.active && m.installed, badges: m.installed ? [{ text: state, ok: true }] : [], desc: tr(m.problem || m.description), small: size + (m.installed ? '' : ' · ' + state), buttons }));
    }
  }
  if (!list.children.length) list.append(el('p', 'empty-list', q ? t('models.noMatches') : t('models.loading')));
}
/* Soup: fine-tuning on a small laptop GPU. Download installs and configures the engine; chat stays on GGUF. */
function renderSoup(list, match) {
  const soup = S.soup || { models: [] };
  $('soup-engine').textContent = soup.installed ? t('soup.engineOn', { v: soup.version }) : t('soup.engineOff');
  $('soup-engine').classList.toggle('ok', !!soup.installed);
  for (const m of soup.models.filter(m => match(m.name, m.repo, m.id))) {
    const buttons = [];
    if (!m.prepared) { const d = btn(t('soup.download'), () => host('soupDownload', { id: m.id }), 'btn primary'); d.prepend(icon('download')); d.disabled = busy; buttons.push(d); }
    else {
      const tr_ = btn(t('soup.train'), () => host('soupTrain', { id: m.id }), 'btn primary'); tr_.disabled = busy; buttons.push(tr_);
      if (m.trained) { const x = btn(t('soup.export'), () => host('soupExport', { id: m.id })); x.disabled = busy; buttons.push(x); }
      if (m.exported) { const u = btn(t('soup.use'), () => host('soupUse', { id: m.id })); u.disabled = busy || m.active; buttons.push(u); }
    }
    const chat = btn(t('soup.chatGguf'), () => host('chooseModel', { id: m.gguf })); chat.disabled = busy; chat.title = t('soup.chatHint'); buttons.push(chat);
    buttons.push(iconBtn('folder', t('soup.folder'), () => host('soupFolder', { id: m.id })));
    if (m.prepared) { const del = iconBtn('trash', t('models.deleteOne', { name: m.name }), () => host('soupDelete', { id: m.id })); del.disabled = busy; buttons.push(del); }
    const badges = m.active ? [{ text: t('soup.inChat'), ok: true }] : m.exported ? [{ text: t('soup.exported'), ok: true }] : m.trained ? [{ text: t('soup.trained'), ok: true }] : m.prepared ? [{ text: t('soup.ready'), ok: true }] : [];
    list.append(modelItem({ title: m.name + ' · Soup', active: m.active, badges, desc: m.repo + ' · ' + m.license + ' · ' + t('soup.fits', { p: m.size }), small: fmtBytes(m.bytes) + ' · ' + t('soup.weights') + (m.ggufInstalled ? ' · ' + t('soup.ggufReady') : ''), buttons }));
  }
}
document.querySelectorAll('[data-soup-link]').forEach(b => b.onclick = () => host('soupLink', { id: b.dataset.soupLink }));

/* Load panel: CPU, GPU, RAM and VRAM bars plus the heaviest processes, polled only while visible. */
let loadOpen = false;
try { loadOpen = localStorage.getItem('capy.loadOpen') === '1'; } catch { }
function loadRow(label, pct, text, missing) {
  const row = el('div', 'load-row' + (missing ? ' missing' : '')); const bar = el('span', 'load-bar'); const fill = el('i');
  const v = Math.max(0, Math.min(100, pct || 0)); fill.style.width = v + '%'; if (v >= 90) fill.className = 'crit'; else if (v >= 70) fill.className = 'hot';
  bar.append(fill); bar.setAttribute('role', 'meter'); bar.setAttribute('aria-label', label); bar.setAttribute('aria-valuemin', '0'); bar.setAttribute('aria-valuemax', '100'); bar.setAttribute('aria-valuenow', String(Math.round(v)));
  row.append(el('span', 'load-label', label), bar, el('span', 'load-val', text)); return row;
}
function gb(mb) { return (mb / 1024).toFixed(mb >= 10240 ? 0 : 1); }
function renderLoad(d) {
  if (!d) return;
  const rows = [loadRow(t('load.cpu'), d.cpu, Math.round(d.cpu) + '%')];
  if (d.gpu) { rows.push(loadRow(t('load.gpu'), d.gpu.load, d.gpu.load + '%')); rows.push(loadRow(t('load.vram'), d.gpu.usedMb / d.gpu.totalMb * 100, gb(d.gpu.usedMb) + '/' + gb(d.gpu.totalMb) + ' ' + t('load.gb'))); }
  else rows.push(loadRow(t('load.gpu'), 0, '—', true));
  rows.push(loadRow(t('load.ram'), d.ramUsedMb / d.ramTotalMb * 100, gb(d.ramUsedMb) + '/' + gb(d.ramTotalMb) + ' ' + t('load.gb')));
  $('load-bars').replaceChildren(...rows);
  const top = $('load-top'); top.replaceChildren(el('strong', null, t('load.top')));
  for (const p of d.top || []) { const r = el('div', 'load-proc'); r.append(el('span', 'n', p.name), el('span', 'v', (p.cpu ? p.cpu.toFixed(0) + '% · ' : '') + (p.mb >= 1024 ? gb(p.mb) + ' ' + t('load.gb') : p.mb + ' ' + t('load.mb')))); top.append(r); }
  if (d.gpu) top.append(el('small', null, d.gpu.name));
}
function watchLoad() { const on = document.visibilityState === 'visible' && !$('app').classList.contains('collapsed'); host('sysStats', { on }); }
function setLoadOpen(open) { loadOpen = open; $('load-top').hidden = !open; $('load-toggle').setAttribute('aria-expanded', String(open)); $('load-panel').classList.toggle('open', open); try { localStorage.setItem('capy.loadOpen', open ? '1' : '0'); } catch { } }
$('load-toggle').onclick = () => setLoadOpen(!loadOpen);
document.addEventListener('visibilitychange', watchLoad);
setLoadOpen(loadOpen);

function setupProgress(text) {
  $('progress-text').textContent = tr(text);
  const m = String(text).match(/(\d+(?:[.,]\d+)?)\s*%/);
  if (m) $('progress-meter').value = Math.max(0, Math.min(100, Number(m[1].replace(',', '.')))); else $('progress-meter').removeAttribute('value');
}
$('progress-stop').onclick = () => host('stop');

/* ---------------- connections ---------------- */
function capyPreset() { return S.mcp?.presets?.find(p => p.id === 'capybrowser'); }
function openConnections(tab) { if (tab) connTab = tab; connDetail = null; selectConnTab(connTab); openDialog('dlg-connections'); }
function selectConnTab(tab) { connTab = tab; connDetail = null; document.querySelectorAll('#conn-tabs button').forEach(b => b.classList.toggle('on', b.dataset.ctab === tab)); renderConnections(); }
document.querySelectorAll('#conn-tabs button').forEach(b => b.onclick = () => selectConnTab(b.dataset.ctab));
$('conn-filter').oninput = () => renderConnections();
/* App gallery: every connector is a card with its brand mark; a click opens the connector's own page. */
const MCP_ICONS = window.CAPY_DATA?.mcpIcons || {};
const CONN_CATS = ['all', 'browser', 'cloud', 'dev', 'docs', 'search', 'work', 'design', 'data', 'memory', 'custom'];
let connCat = 'all', connDetail = null;
function hexLuma(hex) { const n = parseInt(hex, 16); const c = [n >> 16 & 255, n >> 8 & 255, n & 255].map(v => { v /= 255; return v <= .03928 ? v / 12.92 : ((v + .055) / 1.055) ** 2.4; }); return .2126 * c[0] + .7152 * c[1] + .0722 * c[2]; }
function mcpLogo(p, big) {
  const box = el('span', 'app-logo' + (big ? ' big' : '')); box.setAttribute('aria-hidden', 'true');
  const mark = MCP_ICONS[p.icon];
  if (p.icon === 'capy') { const img = el('img'); img.src = window.CAPY_DATA.avatar; img.alt = ''; box.append(img); box.classList.add('photo'); }
  else if (mark) {
    const ns = 'http://www.w3.org/2000/svg', svg = document.createElementNS(ns, 'svg'), path = document.createElementNS(ns, 'path');
    svg.setAttribute('viewBox', '0 0 24 24'); path.setAttribute('d', mark.path); path.setAttribute('fill', '#' + mark.hex); svg.append(path); box.append(svg);
    if (hexLuma(mark.hex) > .6) box.classList.add('dark');
  } else {
    const words = tr(p.name).replace(/[·(].*$/, '').trim().split(/\s+/).filter(Boolean);
    box.textContent = ((words[0]?.[0] || '?') + (words[1]?.[0] || '')).toUpperCase();
    let h = 0; for (const ch of p.id) h = (h * 31 + ch.charCodeAt(0)) % 360; box.style.background = `hsl(${h} 45% 38%)`; box.classList.add('mono');
  }
  return box;
}
function connState(p) { return p.connected ? { text: t('conn.state.on', { n: p.tools }), ok: true } : p.phase === 'connecting' ? { text: t('conn.state.connecting') } : p.phase === 'error' ? { text: t('conn.state.error'), err: true } : null; }
function appCard(p) {
  const card = el('button', 'app-card' + (p.connected ? ' on' : '')); card.type = 'button';
  const text = el('span', 'app-text'); text.append(el('strong', null, tr(p.name)), el('span', 'app-desc', tr(p.description)));
  card.append(mcpLogo(p), text);
  const s = connState(p); if (s) card.append(el('span', 'app-state' + (s.ok ? ' ok' : s.err ? ' err' : ''), s.ok ? '●' : s.err ? '!' : '…'));
  card.title = tr(p.name); card.onclick = () => { connDetail = p.id; renderConnections(); };
  return card;
}
function connActions(p) {
  const connecting = p.phase === 'connecting', box = el('div', 'app-actions');
  if (connecting) box.append(btn(t('common.cancel'), () => host('mcpCancel', { id: p.id })));
  else if (p.connected) { const d = btn(t('common.disconnect'), () => host('mcpDisconnect', { id: p.id })); d.disabled = busy; box.append(d); }
  else { const c = btn(t('common.connect'), () => host('mcpConnect', { id: p.id }), 'btn primary big'); c.disabled = busy; box.append(c); }
  if (p.id === 'capybrowser') box.append(btn(t('conn.capyPanel'), () => openCapy()));
  if (p.auth === 'oauth' && !connecting) { const f = btn(t('conn.forget'), () => host('mcpForget', { id: p.id })); f.disabled = busy; box.append(f); }
  if (p.custom) { const r = iconBtn('trash', t('conn.remove'), () => { connDetail = null; host('mcpRemove', { id: p.id }); }); r.disabled = busy; box.append(r); }
  return box;
}
function connInfo(label, value, link) {
  const row = el('div', 'app-info-row'); row.append(el('span', null, label));
  const v = link ? btn(value, link, 'linkish') : el('span', 'v', value); row.append(v); return row;
}
function renderConnDetail(p) {
  const box = $('conn-detail'); box.replaceChildren();
  const back = btn('', () => { connDetail = null; renderConnections(); }, 'btn ghost back'); back.append(icon('chevron'), document.createTextNode(t('conn.back'))); box.append(back);
  const head = el('div', 'app-head'), title = el('div', 'app-title');
  title.append(el('h3', null, tr(p.name)), el('p', 'sub', t(p.auth === 'oauth' ? 'conn.auth.oauth' : p.url ? 'conn.auth.none' : 'conn.auth.local') + ' · ' + t('conn.cat.' + (p.category || 'custom'))));
  head.append(mcpLogo(p, true), title, connActions(p)); box.append(head);
  const s = connState(p); if (s) box.append(el('p', 'app-status' + (s.ok ? ' ok' : s.err ? ' err' : ''), s.text));
  if (p.phase === 'error' && p.error) box.append(el('p', 'err', tr(p.error)));
  box.append(el('p', 'app-about', tr(p.description)));
  const info = el('div', 'app-info');
  info.append(connInfo(t('conn.detail.requirement'), tr(p.requirement || '')));
  info.append(connInfo(t('conn.detail.address'), p.url || (p.id === 'capybrowser' ? 'capybrowser · uv' : p.package ? p.package + '@' + p.version : '')));
  if (p.source && /^https:\/\//.test(p.source)) info.append(connInfo(t('conn.detail.source'), p.source.replace(/^https:\/\//, '').replace(/\/$/, ''), () => host('mcpOpenSource', { id: p.id })));
  box.append(info);
  if (p.connected && p.toolNames?.length) { const tools = el('div', 'app-tools'); tools.append(el('strong', null, t('conn.detail.tools', { n: p.tools }))); const wrap = el('div', 'chips'); p.toolNames.slice(0, 60).forEach(n => wrap.append(el('code', 'chip', n))); tools.append(wrap); box.append(tools); }
}
function renderConnections() {
  const presets = S.mcp?.presets || [];
  $('conn-summary').textContent = t('conn.summary', { n: S.mcp?.connected || 0, tools: S.mcp?.totalTools || 0 });
  const detail = connDetail && presets.find(p => p.id === connDetail);
  if (connDetail && !detail) connDetail = null;
  $('conn-detail').hidden = !detail; $('conn-tabs').hidden = !!detail;
  document.querySelectorAll('[data-cpanel]').forEach(panel => { panel.hidden = !!detail || panel.dataset.cpanel !== connTab; });
  if (detail) renderConnDetail(detail);
  const cats = CONN_CATS.filter(c => c === 'all' || presets.some(p => (p.category || 'custom') === c));
  if (!cats.includes(connCat)) connCat = 'all';
  $('conn-cats').replaceChildren(...cats.map(c => { const b = btn(t('conn.cat.' + c), () => { connCat = c; renderConnections(); }, 'chip-btn' + (c === connCat ? ' on' : '')); b.setAttribute('aria-pressed', String(c === connCat)); return b; }));
  const q = $('conn-filter').value.trim().toLocaleLowerCase();
  const shown = presets.filter(p => (connCat === 'all' || (p.category || 'custom') === connCat) && (!q || (tr(p.name) + ' ' + tr(p.description) + ' ' + p.id).toLocaleLowerCase().includes(q)));
  $('conn-list').replaceChildren(...(shown.length ? shown.map(appCard) : [el('p', 'empty-list', t('conn.noApps'))]));
  const connected = presets.filter(p => p.connected || p.phase === 'connecting');
  $('conn-connected').replaceChildren(...(connected.length ? connected.map(appCard) : [el('p', 'empty-list', t('conn.none'))]));
  $('mcp-folder-label').textContent = S.mcp?.folder || t('conn.noFolder');
  const server = $('mcp-server'), prior = server.value; server.replaceChildren(...presets.filter(p => p.connected).map(p => new Option(tr(p.name), p.id)));
  if ([...server.options].some(o => o.value === prior)) server.value = prior;
  for (const id of ['mcp-add-url', 'mcp-import', 'registry-search', 'mcp-folder', 'mcp-find', 'mcp-describe', 'mcp-run']) $(id).disabled = busy;
}
$('mcp-add-url').onclick = () => host('mcpAddUrl', { name: $('mcp-new-name').value.trim(), url: $('mcp-new-url').value.trim() });
$('mcp-import').onclick = () => host('mcpImport');
$('registry-search').onclick = () => { registryCursor = ''; host('registrySearch', { query: $('registry-query').value.trim(), cursor: '' }); };
$('registry-query').onkeydown = e => { if (e.key === 'Enter') { e.preventDefault(); $('registry-search').click(); } };
$('registry-next').onclick = () => host('registrySearch', { query: $('registry-query').value.trim(), cursor: registryCursor });
$('mcp-folder').onclick = () => host('mcpFolder');
$('mcp-find').onclick = () => host('mcpFindTools', { query: $('mcp-query').value.trim() });
$('mcp-query').onkeydown = e => { if (e.key === 'Enter') { e.preventDefault(); $('mcp-find').click(); } };
$('mcp-describe').onclick = () => host('mcpDescribe', { server: $('mcp-server').value, name: $('mcp-tool').value.trim() });
$('mcp-run').onclick = () => { try { JSON.parse($('mcp-args').value); } catch { toast(t('conn.badJson')); return; } host('mcpManual', { server: $('mcp-server').value, name: $('mcp-tool').value.trim(), args: $('mcp-args').value }); closeDialog(); };
function registryResults(data) {
  registryCursor = data.cursor || ''; const box = $('registry-results'); box.replaceChildren();
  for (const e of data.entries || []) { const add = btn(t('common.add'), () => host('registryAdd', { id: e.id }), 'btn primary'); add.disabled = !e.url || busy; box.append(modelItem({ title: e.name, desc: tr(e.description), small: [e.id, e.version, e.url || t('conn.localInstall')].filter(Boolean).join(' · '), buttons: [add] })); }
  if (!box.children.length) box.append(el('p', 'empty-list', t('conn.registryEmpty')));
  $('registry-next').hidden = !registryCursor;
}
function mcpMatches(matches) {
  const box = $('mcp-matches'); box.replaceChildren();
  for (const m of matches || []) box.append(modelItem({ title: tr(m.serverName) + ' / ' + m.name, desc: tr(m.description), buttons: [btn(t('conn.pick'), () => { $('mcp-server').value = m.server; $('mcp-tool').value = m.name; host('mcpDescribe', { server: m.server, name: m.name }); })] }));
  if (!box.children.length) box.append(el('p', 'empty-list', t('conn.noMatches')));
}

/* ---------------- CapyBrowser ---------------- */
// The CapyBrowser website, its one-line web installers and the local "capybrowser ui" panel are gone:
// install comes straight from GitHub, and other MCP services are connected in Connections through OAuth.
const CAPY_TOOLS = ['web_search', 'open_url', 'click', 'type_text', 'scroll', 'go_back'];
const CAPY_COMMANDS = [
  ['capy.cmd.install', 'uv tool install --force https://github.com/capyriver/CapyBrowser/archive/refs/heads/main.zip'],
  ['capy.cmd.uvx', 'uvx --from git+https://github.com/capyriver/CapyBrowser capybrowser'],
  ['capy.cmd.json', '{"mcpServers":{"capybrowser":{"command":"capybrowser"}}}'],
];
function openCapy() { renderCapy(); openDialog('dlg-capy'); host('capybrowserRefresh'); }
function renderCapy() {
  const info = S.capybrowser || {}, p = capyPreset() || {}, installed = !!info.installed, connected = !!p.connected;
  $('nav-capy-dot').classList.toggle('on', connected);
  $('capy-pill').classList.toggle('on', connected); $('capy-pill-text').textContent = connected ? t('capy.pillOn') : 'CapyBrowser';
  $('capy-step-install').classList.toggle('done', installed);
  $('capy-install-state').textContent = installed ? t('capy.installed') : info.uv ? t('capy.notInstalledUv') : t('capy.notInstalledNoUv');
  $('capy-install').textContent = installed ? t('capy.update') : t('capy.installBtn'); $('capy-install').className = 'btn' + (installed ? '' : ' primary'); $('capy-install').disabled = busy;
  const phase = p.phase || 'idle'; $('capy-step-connect').classList.toggle('done', connected);
  $('capy-connect-state').textContent = connected ? t('conn.state.on', { n: p.tools || 0 }) : phase === 'connecting' ? t('conn.state.connecting') : phase === 'error' ? tr(p.error) || t('conn.state.error') : t('capy.notConnected');
  $('capy-connect').textContent = connected ? t('common.disconnect') : t('common.connect'); $('capy-connect').className = 'btn' + (connected ? '' : ' primary');
  $('capy-connect').disabled = busy || (!installed && !info.uv);
  $('capy-mcp-state').textContent = t('conn.summary', { n: S.mcp?.connected || 0, tools: S.mcp?.totalTools || 0 });
}
$('capy-install').onclick = () => host('capybrowserInstall');
$('capy-connect').onclick = () => host(capyPreset()?.connected ? 'mcpDisconnect' : 'mcpConnect', { id: 'capybrowser' });
$('capy-mcp').onclick = () => { closeDialog(); openConnections(); };
document.querySelectorAll('[data-capy-try]').forEach(b => b.onclick = () => { closeDialog(); $('prompt').value = t('capy.' + b.dataset.capyTry + 'Prompt'); autosize(); updateSend(); $('prompt').focus({ preventScroll: true }); });
function buildCapyStatic() {
  $('capy-tools').replaceChildren(...CAPY_TOOLS.map(name => { const d = el('div'); d.append(el('code', null, name), el('p', null, t('capy.tool.' + name))); return d; }));
  $('capy-cmds').replaceChildren(...CAPY_COMMANDS.map(([key, cmd]) => {
    const row = el('div', 'cmd'); const copy = btn(t('common.copy'), async () => { if (await copyText(cmd)) { copy.textContent = t('common.copied'); setTimeout(() => { copy.textContent = t('common.copy'); }, 1500); } });
    row.append(el('span', null, t(key)), el('code', null, cmd), copy); return row;
  }));
}

/* ---------------- repositories ---------------- */
function openRepo() { renderRepos(); openDialog('dlg-repo'); }
function renderRepos() {
  const box = $('repo-list'); box.replaceChildren();
  for (const r of S.repos || []) {
    const attached = S.current?.repoId === r.id;
    const use = btn(attached ? t('repo.detach') : t('repo.attach'), () => host('attachRepo', { id: attached ? '' : r.id }), 'btn' + (attached ? '' : ' primary')); use.disabled = busy;
    const del = iconBtn('trash', t('repo.delete'), () => confirmDialog(t('repo.deleteTitle'), t('repo.deleteText', { name: r.name }), t('common.delete'), () => host('deleteRepo', { id: r.id }))); del.disabled = busy;
    box.append(modelItem({ title: r.name, active: attached, badges: [{ text: t('repo.files', { n: r.fileCount }) }], desc: (r.paths || []).slice(0, 4).join(' · '), small: r.url + (r.branch ? ' · ' + r.branch : ''), buttons: [use, del] }));
  }
  if (!box.children.length) box.append(el('p', 'empty-list', t('repo.empty')));
}
$('repo-form').onsubmit = e => { e.preventDefault(); host('importRepo', { url: $('repo-url').value.trim() }); };

/* ---------------- state ---------------- */
function renderAll() {
  if (!S.settings) return;
  renderHistory(); renderThread(); renderComposer(); renderCapy();
  $('model-label').textContent = activeModelName();
  $('nav-connection-count').textContent = S.mcp?.connected || 0;
  $('profile-sub').textContent = t('profile.sub', { version: S.appVersion || '' });
  buildCapyStatic(); renderStatus();
  if (openDialogId === 'dlg-models') renderModels();
  if (openDialogId === 'dlg-connections') renderConnections();
  if (openDialogId === 'dlg-repo') renderRepos();
}
function applyState(data) {
  S = data; S.settings ||= {};
  applyTheme(S.settings.interfaceTheme);
  const next = LANGS.includes(S.settings.interfaceLanguage) ? S.settings.interfaceLanguage : 'ru';
  if (next !== lang || !document.documentElement.dataset.langApplied) { lang = next; document.documentElement.dataset.langApplied = '1'; applyI18n(); }
  renderAll();
}
function receive(m) {
  const d = m.data;
  switch (m.type) {
    case 'state': applyState(d); if (!uiReady) { uiReady = true; setTimeout(() => { host('uiReady'); watchLoad(); }, 0); } break;
    case 'busy': setBusy(d); break;
    case 'sysStats': renderLoad(d); break;
    case 'status': setStatus(d); break;
    case 'token': queueToken(d); break;
    case 'work': updateWork(d); break;
    case 'toast': toast(tr(d)); break;
    case 'approval': showApproval(d); break;
    case 'approvalDone': $('approval-' + d.id)?.remove(); if (!document.querySelector('.approval')) renderThread(); break;
    case 'chatDeleted': toast(t('chat.deleted'), { label: t('common.undo'), run: () => host('restoreChat') }); break;
    case 'openConnections': openConnections(); break;
    case 'openPeft': selectModelTab('peft'); if (!openDialogId) openDialog('dlg-models'); break;
    case 'catalog': if (d.airModels) S.airCatalog = d.airModels; S.airManagedFilesPresent = !!d.airManagedFilesPresent; S.modelCatalog = d.models || []; S.managedFilesPresent = !!d.managedFilesPresent; if (!openDialogId && Date.now() - modelsClosedAt > 3000) openDialog('dlg-models'); renderModels(); break;
    case 'catalogChanged': if (openDialogId === 'dlg-models') closeDialog(); break;
    case 'modelSettingsRequired': openSettings('model'); $('s-mode').value = String(d); engineFields(); break;
    case 'setupModel': $('progress-name').textContent = d; $('progress-meter').removeAttribute('value'); $('progress-text').textContent = t('progress.preparing'); break;
    case 'setupBusy': setupRunning = !!d; if (d) { $('progress-name').textContent ||= t('progress.title'); openDialog('dlg-progress'); } else if (openDialogId === 'dlg-progress') closeDialog(); break;
    case 'setupProgress': setupProgress(d); if (setupRunning && openDialogId !== 'dlg-progress') setStatus(d); break;
    case 'directInstalled': if (openDialogId === 'dlg-progress') closeDialog(); toast(t('toast.directInstalled')); break;
    case 'qwenPromptApplied': closeDialog(); toast(t('toast.qwenPrompt')); break;
    case 'pageRead': closeDialog(); toast(t('toast.pageRead')); break;
    case 'settingsSaved': closeDialog(); toast(t('toast.settingsSaved')); break;
    case 'skillsSaved': toast(t('toast.skillsSaved')); break;
    case 'defaultPrompt': $('s-system').value = d; break;
    case 'llamaPath': $('s-llama').value = d; break;
    case 'ggufPath': $('s-gguf').value = d; break;
    case 'models': $('model-ids').replaceChildren(...d.map(x => new Option(x, x))); if (d.length) $('s-model').value = d[0]; toast(d.length ? t('toast.modelsFound') : t('toast.modelsEmpty')); break;
    case 'utilityPath': if (d.kind === 'ffmpeg') { S.settings.ffmpegPath = d.path; $('ffmpeg-path').textContent = d.path; } else { S.settings.banditPath = d.path; $('bandit-path').textContent = d.path; } break;
    case 'registryResults': registryResults(d); break;
    case 'registryBusy': $('registry-search').disabled = $('registry-next').disabled = !!d; $('registry-search').textContent = d ? t('common.searching') : t('common.find'); break;
    case 'mcpMatches': mcpMatches(d); break;
    case 'mcpSchema': $('mcp-schema').textContent = tr(d); break;
    case 'repoAgents': repoAgentFiles = d || []; $('ra-path').replaceChildren(...repoAgentFiles.map(f => new Option(f.path, f.path))); $('ra-preview').textContent = repoAgentFiles[0]?.preview || t('agent.noRepoFiles'); $('ra-add').disabled = !repoAgentFiles.length; openDialog('dlg-repo-agents'); break;
    case 'importing': $('repo-progress').hidden = !d; $('repo-import').disabled = !!d; break;
    case 'imported': toast(t('toast.repoImported')); renderRepos(); break;
    case 'sources': setStatus(t('status.context', { list: (d || []).join(', ') })); break;
    case 'windowState': $('win-max').title = d?.fullscreen ? t('top.restore') : t('top.fullscreen'); break;
    case 'browserState': case 'browserSplit': break;
  }
}

/* ---------------- keyboard ---------------- */
document.addEventListener('keydown', e => {
  if (e.key === 'Escape') { if (!$('menu').hidden) return; if (openDialogId) { e.preventDefault(); closeDialog(); } }
  if (e.key === 'F11') { e.preventDefault(); host('window', { command: 'fullscreen' }); }
  if (e.ctrlKey && !e.shiftKey && !e.altKey && e.key.toLowerCase() === 'n' && !openDialogId) { e.preventDefault(); newChat(); }
  if (e.ctrlKey && e.shiftKey && e.key.toLowerCase() === 's' && !openDialogId) { e.preventDefault(); setCollapsed(!$('app').classList.contains('collapsed')); }
});

/* ---------------- start ---------------- */
document.querySelectorAll('img[data-avatar]').forEach(img => { img.src = DATA.avatar; });
window.addEventListener('resize', () => { closeMenu(); autosize(); });
if (inHost) {
  window.chrome.webview.addEventListener('message', e => receive(typeof e.data === 'string' ? JSON.parse(e.data) : e.data));
  host('ready');
} else if (window.CAPY_PREVIEW) {
  receive({ type: 'state', data: window.CAPY_PREVIEW });
}

// Guard: the shell never scrolls as a whole; only the thread and dialog bodies do.
for (const node of [document.documentElement, document.body, $('app'), $('main')]) node.addEventListener('scroll', () => { if (node.scrollLeft || node.scrollTop) { node.scrollLeft = 0; node.scrollTop = 0; } });

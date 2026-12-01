// Builds README art: assets/banner.svg (with the app avatar), assets/tagline.svg, assets/footer.svg.
// Same visual language as the CapyBrowser README (warm dark gradient, grid, copper accent).
const fs = require('fs'), path = require('path');
const root = path.resolve(__dirname, '..');
const avatar = fs.readFileSync(path.join(root, 'assets', 'avatar-192.png')).toString('base64');
const font = 'Segoe UI, Helvetica, Arial, sans-serif';
const banner = `<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="1280" height="400" viewBox="0 0 1280 400" role="img" aria-label="CapyChat.ai - local AI chat for Windows">
  <defs>
    <linearGradient id="sky" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#17110D"/><stop offset="1" stop-color="#36230F"/></linearGradient>
    <linearGradient id="accent" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#F2BE6B"/><stop offset="1" stop-color="#D98A3D"/></linearGradient>
    <radialGradient id="glow" cx="0.5" cy="0.5" r="0.5"><stop offset="0" stop-color="#E9A94F" stop-opacity="0.45"/><stop offset="1" stop-color="#E9A94F" stop-opacity="0"/></radialGradient>
    <pattern id="grid" width="32" height="32" patternUnits="userSpaceOnUse"><path d="M32 0H0V32" fill="none" stroke="#FFFFFF" stroke-opacity="0.04"/></pattern>
    <clipPath id="tile"><rect x="912" y="88" width="224" height="224" rx="52"/></clipPath>
  </defs>
  <rect width="1280" height="400" fill="url(#sky)"/>
  <rect width="1280" height="400" fill="url(#grid)"/>
  <circle cx="1024" cy="200" r="230" fill="url(#glow)"/>
  <circle cx="1210" cy="370" r="150" fill="#D98A3D" opacity="0.07"/>
  <image x="912" y="88" width="224" height="224" clip-path="url(#tile)" xlink:href="data:image/png;base64,${avatar}" href="data:image/png;base64,${avatar}"/>
  <rect x="912" y="88" width="224" height="224" rx="52" fill="none" stroke="#F2BE6B" stroke-opacity="0.35"/>
  <text x="80" y="168" textLength="600" lengthAdjust="spacingAndGlyphs" font-family="${font}" font-size="84" font-weight="800" fill="#FFF6EE">CapyChat<tspan fill="url(#accent)">.ai</tspan></text>
  <text x="84" y="220" textLength="470" lengthAdjust="spacingAndGlyphs" font-family="${font}" font-size="28" fill="#EBD9C6">Local AI chat for Windows.</text>
  <text x="84" y="260" textLength="640" lengthAdjust="spacingAndGlyphs" font-family="${font}" font-size="22" fill="#B99D84">Runs on your PC · 4 languages · web access via CapyBrowser</text>
  <rect x="84" y="292" width="470" height="50" rx="25" fill="#120C08" stroke="#E9A94F" stroke-opacity="0.7"/>
  <g transform="translate(106 305)" fill="#FFE2B8"><path d="M3 4h7v7H3zM14 4h7v7h-7zM3 15h7v7H3zM14 15h7v7h-7z"/></g>
  <text x="142" y="324" textLength="392" lengthAdjust="spacingAndGlyphs" font-family="JetBrains Mono, Consolas, monospace" font-size="19" fill="#FFE2B8">Windows x64 · v2.0.4 · portable ZIP</text>
</svg>
`;
const lines = ['Local AI chat · runs on your PC', 'Русский · English · 简体中文 · Қазақша', 'Web access through CapyBrowser (MCP)', 'Chats stay on your computer'];
const widths = [330, 400, 380, 300];
const tagline = `<svg xmlns="http://www.w3.org/2000/svg" width="720" height="40" viewBox="0 0 720 40" role="img" aria-label="${lines.join(' · ')}">
  <style>
    text { font-family: "JetBrains Mono", Consolas, Menlo, monospace; font-size: 17px; fill: #D98A3D; opacity: 0; animation: cycle 12s infinite; }
    text:nth-of-type(2) { animation-delay: 3s; } text:nth-of-type(3) { animation-delay: 6s; } text:nth-of-type(4) { animation-delay: 9s; }
    @keyframes cycle { 0%, 22% { opacity: 1; } 25%, 97% { opacity: 0; } 100% { opacity: 1; } }
    @media (prefers-reduced-motion: reduce) { text { animation: none; } text:first-of-type { opacity: 1; } }
  </style>
${lines.map((l, i) => `  <text x="360" y="26" text-anchor="middle" textLength="${widths[i]}" lengthAdjust="spacingAndGlyphs">${l}</text>`).join('\n')}
</svg>
`;
const footer = `<svg xmlns="http://www.w3.org/2000/svg" width="1280" height="90" viewBox="0 0 1280 90" role="img" aria-label="">
  <defs><linearGradient id="f" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#D98A3D"/><stop offset="0.55" stop-color="#2A1D14"/><stop offset="1" stop-color="#0E0B09"/></linearGradient></defs>
  <path d="M0 40 C 220 0, 420 80, 640 40 S 1060 0, 1280 40 V90 H0Z" fill="url(#f)" opacity="0.9"/>
</svg>
`;
for (const [n, c] of [['banner.svg', banner], ['tagline.svg', tagline], ['footer.svg', footer]]) fs.writeFileSync(path.join(root, 'assets', n), c, 'utf8');
console.log('banner', Buffer.byteLength(banner), 'bytes');

// Refreshes src/ui/mcp-icons.json: brand marks for connector cards, taken from simple-icons
// (CC0, https://simpleicons.org). Only the SVG path and the brand colour are kept.
// Services without a simple-icons entry get a monogram tile in the UI instead.
//   node tools/fetch-mcp-icons.cjs
const fs = require('fs'), path = require('path');
const VERSION = '16.39.0';
const slugs = {
  cloudflare: 'cloudflare', notion: 'notion', linear: 'linear', atlassian: 'atlassian', sentry: 'sentry',
  huggingface: 'huggingface', vercel: 'vercel', supabase: 'supabase', neon: 'neon', netlify: 'netlify',
  miro: 'miro', airtable: 'airtable', dropbox: 'dropbox', clickup: 'clickup', todoist: 'todoist',
  intercom: 'intercom', webflow: 'webflow', wix: 'wix', prisma: 'prisma', posthog: 'posthog',
  mixpanel: 'mixpanel', railway: 'railway', upstash: 'upstash', calcom: 'caldotcom', zapier: 'zapier',
  figma: 'figma', mermaid: 'mermaid', astro: 'astro', svelte: 'svelte', excalidraw: 'excalidraw',
  git: 'git', nodejs: 'nodedotjs',
};
(async () => {
  const data = await (await fetch(`https://cdn.jsdelivr.net/npm/simple-icons@${VERSION}/data/simple-icons.json`)).json();
  const out = {};
  for (const [key, slug] of Object.entries(slugs)) {
    const meta = data.find(d => (d.slug || '') === slug) || data.find(d => d.title.toLowerCase().replace(/[^a-z0-9]/g, '') === slug);
    const svg = await (await fetch(`https://cdn.jsdelivr.net/npm/simple-icons@${VERSION}/icons/${slug}.svg`)).text();
    const d = (svg.match(/<path d="([^"]+)"/) || [])[1];
    if (!meta || !d || !/^[MmLlHhVvCcSsQqTtAaZz0-9.,\s-]+$/.test(d)) { console.warn('skip', key); continue; }
    out[key] = { hex: meta.hex, path: d };
  }
  fs.writeFileSync(path.join(__dirname, '..', 'src', 'ui', 'mcp-icons.json'), JSON.stringify(out) + '\n');
  console.log('icons:', Object.keys(out).length, 'of', Object.keys(slugs).length);
})();

using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Text.Json;
namespace LocalChat;
/// <summary>Auth is "none" (public or local server) or "oauth" (sign-in in the system browser; the app keeps the
/// OAuth session on this PC). API keys, personal access tokens and secret headers are not supported.</summary>
/// Category groups the gallery (browser, cloud, dev, docs, search, work, design, data, memory); Icon is a key in
/// src/ui/mcp-icons.json (brand mark) or empty for a monogram tile.
sealed record McpPreset(string Id,string Name,string Description,string Source,string Package,string Version,string Requirement,string Url="",string Auth="none",string Category="",string Icon="");
sealed class McpCustom {
 public string Id {get;set;}="";public string Name {get;set;}="";public string Url {get;set;}="";public string Command {get;set;}="";public string[] Args {get;set;}=Array.Empty<string>();
 public Dictionary<string,string> Env {get;set;}=new();public Dictionary<string,string> Headers {get;set;}=new();
 public McpPreset Preset()=>new(Id,Name,"Импортированный MCP: список функций определяется сервером.",Url==""?"https://modelcontextprotocol.io/":Url,Command,"",Url==""?"Пользовательская команда. Проверь источник и права.":"Вход через OAuth в браузере, если сервис его требует. Ключи и токены не используются.",Url,Url==""?"none":"oauth","custom");
 /// <summary>Drops values that could carry secrets from configurations saved by older versions.</summary>
 public void StripSecrets(){Env=new();Headers=Headers.Where(h=>McpCatalog.PublicHeaders.Contains(h.Key,StringComparer.OrdinalIgnoreCase)&&!h.Value.Contains("${")).ToDictionary(h=>h.Key,h=>h.Value);}
}
sealed class McpConfiguration {public string[] Enabled {get;set;}=Array.Empty<string>();public string Folder {get;set;}="";public List<McpCustom> Custom {get;set;}=new();}
static class McpCatalog {
 public const string Bridge="mcp-remote@0.15.2";
 /// <summary>Non-secret MCP selection headers that may be imported as plain values.</summary>
 public static readonly string[] PublicHeaders={"X-MCP-Toolsets","X-MCP-Tools","X-MCP-Readonly","X-MCP-Exclude-Tools","X-MCP-Lockdown","X-MCP-Features"};
 const string OAuthSignIn="Вход через OAuth в браузере на твоём ПК. Ключи и токены не нужны.";
 const string PublicServer="Публичный сервер, без входа и без ключа. Запросы передаются сервису.";
 static McpPreset OAuth(string id,string name,string description,string url,string source,string category,string icon="")=>new(id,name,description,source,"","",OAuthSignIn,url,"oauth",category,icon);
 static McpPreset Open(string id,string name,string description,string url,string source,string category,string icon="")=>new(id,name,description,source,"","",PublicServer,url,"none",category,icon);
 const string CloudflareSource="https://developers.cloudflare.com/agents/model-context-protocol/mcp-servers-for-cloudflare";
 /// <summary>Every remote entry was checked to answer MCP initialize either publicly or with a 401 whose OAuth
 /// server supports dynamic client registration, so mcp-remote can sign in without any key. Payment services are
 /// left out on purpose: in auto-actions mode a model must not be able to move money.</summary>
 public static readonly McpPreset[] All={
  CapyBrowser.Preset,
  new("cloudflare","Cloudflare · API аккаунта","Workers, DNS, R2 и другие операции, доступные аккаунту. Подтверждение зависит от режима доступа. В режиме автодействий операции выполняются без запроса.",CloudflareSource,"","","OAuth в браузере; нужны права на аккаунт Cloudflare. Это управление аккаунтом, не только поиск документации.","https://mcp.cloudflare.com/mcp","oauth","cloud","cloudflare"),
  OAuth("cf-bindings","Cloudflare · Workers Bindings","Workers, KV, R2, D1 и Hyperdrive: создание ресурсов для приложений и управление ими.","https://bindings.mcp.cloudflare.com/mcp",CloudflareSource,"cloud","cloudflare"),
  OAuth("cf-builds","Cloudflare · Workers Builds","Сборки Workers: статус, логи и история деплоев.","https://builds.mcp.cloudflare.com/mcp",CloudflareSource,"cloud","cloudflare"),
  OAuth("cf-observability","Cloudflare · Observability","Логи и аналитика Workers для отладки приложений.","https://observability.mcp.cloudflare.com/mcp",CloudflareSource,"cloud","cloudflare"),
  OAuth("cf-logs","Cloudflare · Logpush","Задания Logpush: статус и сводки по доставке логов.","https://logs.mcp.cloudflare.com/mcp",CloudflareSource,"cloud","cloudflare"),
  OAuth("cf-radar","Cloudflare Radar","Глобальная статистика интернета: трафик, атаки, сканирование URL.","https://radar.mcp.cloudflare.com/mcp",CloudflareSource,"data","cloudflare"),
  OAuth("cf-browser","Cloudflare · Browser Rendering","Загрузка страниц, снимки экрана и преобразование страниц в Markdown в облаке Cloudflare.","https://browser.mcp.cloudflare.com/mcp",CloudflareSource,"cloud","cloudflare"),
  OAuth("cf-ai-gateway","Cloudflare · AI Gateway","Логи запросов и ответов AI Gateway и поиск по ним.","https://ai-gateway.mcp.cloudflare.com/mcp",CloudflareSource,"cloud","cloudflare"),
  OAuth("cf-dns","Cloudflare · DNS Analytics","Анализ DNS-запросов и рекомендации по настройке зон.","https://dns-analytics.mcp.cloudflare.com/mcp",CloudflareSource,"cloud","cloudflare"),
  OAuth("vercel","Vercel","Проекты, деплои и логи сборок Vercel, поиск по документации.","https://mcp.vercel.com","https://vercel.com/docs/mcp/vercel-mcp","cloud","vercel"),
  OAuth("netlify","Netlify","Сайты, деплои, формы и переменные окружения Netlify.","https://mcp.netlify.com/mcp","https://docs.netlify.com/build/build-with-ai/netlify-mcp-server/","cloud","netlify"),
  OAuth("railway","Railway","Проекты, сервисы, деплои и логи Railway.","https://mcp.railway.com/mcp","https://docs.railway.com/reference/mcp-server","cloud","railway"),
  new("notion","Notion","Страницы, базы и поиск в разрешённом рабочем пространстве.","https://developers.notion.com/guides/mcp/get-started-with-mcp","","","Вход в Notion и согласие на доступ в браузере на твоём ПК. Доступ зависит от workspace policy.","https://mcp.notion.com/mcp","oauth","work","notion"),
  new("linear","Linear","Задачи, проекты, комментарии и рабочие процессы команды.","https://linear.app/docs/mcp","","","OAuth в браузере на твоём ПК; права аккаунта Linear.","https://mcp.linear.app/mcp","oauth","work","linear"),
  new("atlassian","Jira + Confluence","Задачи Jira, проекты и страницы Confluence через Atlassian Rovo MCP.","https://support.atlassian.com/atlassian-rovo-mcp-server/","","","Atlassian OAuth. Администратор может ограничить подключения и доступные инструменты.","https://mcp.atlassian.com/v2/mcp","oauth","work","atlassian"),
  OAuth("airtable","Airtable","Базы, таблицы и записи Airtable: чтение, поиск и изменение.","https://mcp.airtable.com/mcp","https://support.airtable.com/docs/using-the-airtable-mcp-server","work","airtable"),
  OAuth("monday","monday.com","Доски, элементы, обновления и рабочие процессы monday.com.","https://mcp.monday.com/mcp","https://developer.monday.com/apps/docs/mondaycom-mcp-integration","work"),
  OAuth("clickup","ClickUp","Задачи, списки, документы и комментарии ClickUp.","https://mcp.clickup.com/mcp","https://developer.clickup.com/docs/connect-an-ai-assistant-to-clickups-mcp-server","work","clickup"),
  OAuth("todoist","Todoist","Задачи, проекты и сроки в Todoist.","https://ai.todoist.net/mcp","https://github.com/Doist/todoist-ai","work","todoist"),
  OAuth("intercom","Intercom","Переписки с клиентами, контакты и статьи справки Intercom.","https://mcp.intercom.com/mcp","https://developers.intercom.com/docs/guides/mcp","work","intercom"),
  OAuth("close","Close CRM","Лиды, сделки, звонки и письма в Close.","https://mcp.close.com/mcp","https://help.close.com/docs/mcp-server","work"),
  OAuth("attio","Attio","Записи CRM, списки и заметки в Attio.","https://mcp.attio.com/mcp","https://docs.attio.com/mcp/overview","work"),
  OAuth("dropbox","Dropbox","Поиск, чтение и упорядочивание файлов в Dropbox.","https://mcp.dropbox.com/mcp","https://www.dropbox.com/developers","work","dropbox"),
  OAuth("granola","Granola","Заметки и расшифровки встреч Granola.","https://mcp.granola.ai/mcp","https://docs.granola.ai","work"),
  OAuth("fireflies","Fireflies.ai","Расшифровки и сводки встреч Fireflies.","https://mcp.fireflies.ai/mcp","https://docs.fireflies.ai","work"),
  OAuth("calcom","Cal.com","Бронирования, типы встреч и расписание Cal.com.","https://mcp.cal.com/mcp","https://cal.com/docs","work","calcom"),
  OAuth("zapier","Zapier","Действия в тысячах приложений через инструменты, настроенные в Zapier.","https://mcp.zapier.com/api/mcp/mcp","https://zapier.com/mcp","work","zapier"),
  OAuth("canva","Canva","Создание и редактирование дизайнов, поиск по шаблонам и экспорт.","https://mcp.canva.com/mcp","https://www.canva.dev/docs/connect/canva-mcp-server-setup/","design"),
  OAuth("figma","Figma","Чтение макетов Figma: фреймы, компоненты, переменные и код по дизайну.","https://mcp.figma.com/mcp","https://help.figma.com/hc/en-us/articles/32132100833559","design","figma"),
  OAuth("miro","Miro","Доски Miro: чтение, создание стикеров, диаграмм и схем.","https://mcp.miro.com/","https://developers.miro.com/docs/miro-mcp","design","miro"),
  Open("excalidraw","Excalidraw","Рисование схем и набросков в стиле Excalidraw прямо из чата.","https://mcp.excalidraw.com/mcp","https://excalidraw.com","design","excalidraw"),
  OAuth("mermaid","Mermaid Chart","Создание и проверка диаграмм Mermaid.","https://mcp.mermaidchart.com/mcp","https://docs.mermaidchart.com","design","mermaid"),
  OAuth("webflow","Webflow","Сайты, страницы, коллекции CMS и публикация Webflow.","https://mcp.webflow.com/mcp","https://developers.webflow.com/mcp/reference/overview","design","webflow"),
  OAuth("wix","Wix","Сайты Wix: страницы, магазин, бронирования и CMS.","https://mcp.wix.com/mcp","https://dev.wix.com/docs/sdk/articles/use-the-wix-mcp/about-the-wix-mcp","design","wix"),
  OAuth("gamma","Gamma","Создание презентаций, документов и сайтов в Gamma.","https://mcp.gamma.app/mcp","https://developers.gamma.app","design"),
  new("sentry","Sentry","Ошибки приложений, события и диагностика проектов.","https://docs.sentry.io/product/sentry-mcp/","","","OAuth Sentry; нужны доступы к организации и проектам.","https://mcp.sentry.dev/mcp","oauth","dev","sentry"),
  OAuth("supabase","Supabase","Базы Postgres, таблицы, SQL-запросы, Edge Functions и логи проектов Supabase.","https://mcp.supabase.com/mcp","https://supabase.com/docs/guides/getting-started/mcp","dev","supabase"),
  OAuth("neon","Neon","Serverless Postgres: проекты, ветки базы и SQL-запросы.","https://mcp.neon.tech/mcp","https://neon.com/docs/ai/neon-mcp-server","dev","neon"),
  OAuth("prisma","Prisma Postgres","Базы Prisma Postgres, миграции и запросы.","https://mcp.prisma.io/mcp","https://www.prisma.io/docs/postgres/integrations/mcp-server","dev","prisma"),
  OAuth("upstash","Upstash","Redis, Vector и QStash в аккаунте Upstash.","https://mcp.upstash.com/mcp","https://upstash.com/docs","dev","upstash"),
  OAuth("jam","Jam","Баг-репорты Jam: записи экрана, логи консоли и сетевые запросы.","https://mcp.jam.dev/mcp","https://jam.dev/docs","dev"),
  OAuth("semgrep","Semgrep","Проверка кода на уязвимости и ошибки по правилам Semgrep.","https://mcp.semgrep.ai/mcp","https://semgrep.dev/docs/mcp","dev"),
  OAuth("globalping","Globalping","Ping, traceroute, DNS и HTTP-проверки из тысяч точек по всему миру.","https://mcp.globalping.dev/mcp","https://github.com/jsdelivr/globalping-mcp-server","dev"),
  new("huggingface","Hugging Face","Поиск моделей, datasets, статей и доступных AI-приложений.","https://github.com/huggingface/hf-mcp-server","","","Вход в Hugging Face через OAuth в браузере. Внешние приложения могут иметь отдельные лимиты.","https://huggingface.co/mcp","oauth","dev","huggingface"),
  OAuth("posthog","PostHog","Продуктовая аналитика, флаги функций, эксперименты и ошибки.","https://mcp.posthog.com/mcp","https://posthog.com/docs/model-context-protocol","data","posthog"),
  OAuth("mixpanel","Mixpanel","События, воронки и отчёты продуктовой аналитики.","https://mcp.mixpanel.com/mcp","https://docs.mixpanel.com/docs/features/mcp","data","mixpanel"),
  OAuth("amplitude","Amplitude","Графики, когорты и эксперименты Amplitude.","https://mcp.amplitude.com/mcp","https://amplitude.com/docs/amplitude-ai/amplitude-mcp","data"),
  OAuth("honeycomb","Honeycomb","Трейсы, запросы и SLO для наблюдаемости сервисов.","https://mcp.honeycomb.io/mcp","https://docs.honeycomb.io/integrations/mcp/","data"),
  OAuth("axiom","Axiom","Запросы к логам и событиям в наборах данных Axiom.","https://mcp.axiom.co/mcp","https://axiom.co/docs/console/intelligence/mcp-server","data"),
  Open("exa","Exa · веб-поиск","Поиск в интернете и чтение страниц для актуальных ответов.","https://mcp.exa.ai/mcp","https://docs.exa.ai/reference/exa-mcp","search"),
  OAuth("tavily","Tavily","Поиск в интернете и извлечение содержимого страниц для исследований.","https://mcp.tavily.com/mcp","https://docs.tavily.com/documentation/mcp","search"),
  Open("kiwi","Kiwi.com · авиабилеты","Поиск авиабилетов: маршруты, даты и цены. Покупка — только на сайте Kiwi.com.","https://mcp.kiwi.com","https://www.kiwi.com","search"),
  new("deepwiki","DeepWiki","Документация и вопросы о публичных GitHub-репозиториях.","https://docs.devin.ai/work-with-devin/deepwiki-mcp","","","Публичный удалённый сервер, без ключа. Запросы передаются DeepWiki.","https://mcp.deepwiki.com/mcp","none","docs"),
  Open("gitmcp","GitMCP","Документация любого публичного GitHub-репозитория по ссылке.","https://gitmcp.io/docs","https://gitmcp.io","docs","git"),
  new("microsoft","Microsoft Learn","Поиск и чтение официальной документации Microsoft.","https://learn.microsoft.com/en-us/training/support/mcp","","","Публичный удалённый сервер, без ключа. Действуют условия Microsoft Learn.","https://learn.microsoft.com/api/mcp","none","docs"),
  Open("aws-knowledge","AWS Knowledge","Официальная документация, справочники API и архитектурные рекомендации AWS.","https://knowledge-mcp.global.api.aws","https://awslabs.github.io/mcp/servers/aws-knowledge-mcp-server","docs"),
  new("cloudflare-docs","Cloudflare Docs","Поиск по документации Cloudflare.","https://github.com/cloudflare/mcp-server-cloudflare","","","Публичный сервер документации. Это не управление аккаунтом Cloudflare.","https://docs.mcp.cloudflare.com/mcp","none","docs","cloudflare"),
  Open("astro-docs","Astro Docs","Актуальная документация фреймворка Astro.","https://mcp.docs.astro.build/mcp","https://docs.astro.build/en/guides/build-with-ai/","docs","astro"),
  Open("svelte-docs","Svelte Docs","Документация Svelte и SvelteKit и проверка компонентов.","https://mcp.svelte.dev/mcp","https://svelte.dev/docs/mcp/overview","docs","svelte"),
  new("context7","Context7","Актуальная документация библиотек для кода.","https://github.com/upstash/context7","@upstash/context7-mcp","4.4.4","Node.js 24+. Интернет; у сервиса могут быть лимиты.","","none","docs","nodejs"),
  new("memory","Память · граф знаний","Сущности, наблюдения и связи.","https://github.com/modelcontextprotocol/servers/tree/main/src/memory","@modelcontextprotocol/server-memory","2.0.1","Node.js 24+. Локальная база отдельно от истории чата.","","none","memory"),
  new("memory-bank","Memory Bank · память проектов","Постоянные файлы памяти по проектам: читать, записывать и обновлять заметки.","https://github.com/alioshr/memory-bank-mcp","@allpepper/memory-bank-mcp","0.2.2","Node.js 24+. Локальная папка memory-bank. Включается отдельно; запись — с подтверждением.","","none","memory"),
  new("aim-memory","AIM · постоянный граф памяти","Сущности, факты и связи; отдельные хранилища и поиск без облачной LLM.","https://github.com/shaneholloman/mcp-knowledge-graph","mcp-knowledge-graph","1.3.2","Node.js 24+. Локальная папка aim-memory; не обучение весов. Включается отдельно.","","none","memory"),
  new("filesystem","Файлы · рабочая папка","Чтение, поиск и запись в выбранной папке.","https://github.com/modelcontextprotocol/servers/tree/main/src/filesystem","@modelcontextprotocol/server-filesystem","2.1.0","Node.js 24+. Выбери отдельную рабочую папку, не весь диск.","","none","memory"),
  new("playwright","Playwright · браузер","Навигация, формы, клики и тестирование в отдельном браузере.","https://github.com/microsoft/playwright-mcp","@playwright/mcp","0.0.83","Node.js 24+ и Google Chrome. Не управляет встроенным WebView CapyChat AI.","","none","browser")
 };
 public static McpPreset Find(string id)=>All.SingleOrDefault(p=>p.Id==id)??throw new Exception("Неизвестное MCP-подключение");
 public static Uri ValidateUrl(string text){
  if(!Uri.TryCreate(text,UriKind.Absolute,out var u)||u.Scheme!="https"||!u.IsDefaultPort||u.UserInfo!=""||u.Fragment!=""||u.Query!=""||Uri.CheckHostName(u.Host)!=UriHostNameType.Dns||u.Host.Equals("localhost",StringComparison.OrdinalIgnoreCase)||!u.Host.Contains('.')||u.Host.EndsWith(".local",StringComparison.OrdinalIgnoreCase))throw new Exception("Нужен публичный HTTPS MCP URL без токена, query, нестандартного порта или fragment.");return u;
 }
 public static ProcessStartInfo Npx(string root,List<string> args,bool windows){
  var portable=McpRuntime.BundledDirectory(windows);
  if(portable!=null){
   var direct=new ProcessStartInfo(Path.Combine(portable,"node.exe")){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardInputEncoding=new System.Text.UTF8Encoding(false),StandardOutputEncoding=new System.Text.UTF8Encoding(false),StandardErrorEncoding=new System.Text.UTF8Encoding(false),WorkingDirectory=root};
   direct.ArgumentList.Add(Path.Combine(portable,"node_modules","npm","bin","npx-cli.js"));foreach(var a in args)direct.ArgumentList.Add(a);
   CleanEnvironment(direct);direct.Environment["npm_config_update_notifier"]="false";direct.Environment["PATH"]=portable+Path.PathSeparator+((direct.Environment.TryGetValue("PATH",out var oldPath)?oldPath:"")??"");return direct;
  }
  var info=new ProcessStartInfo{FileName=windows?"cmd.exe":"npx",UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardInputEncoding=new System.Text.UTF8Encoding(false),StandardOutputEncoding=new System.Text.UTF8Encoding(false),StandardErrorEncoding=new System.Text.UTF8Encoding(false),WorkingDirectory=root};
  if(windows){if(args.Any(a=>a.IndexOfAny(new[]{'"','%','!','&','|','<','>','^','\r','\n'})>=0))throw new Exception("Аргумент содержит символы, небезопасные для Windows cmd. Используй env-ссылки для секретов.");info.Arguments="/d /s /c \"npx "+string.Join(" ",args.Select(a=>"\""+a+"\""))+"\"";}else foreach(var a in args)info.ArgumentList.Add(a);
  CleanEnvironment(info);return info;
 }
 static void CleanEnvironment(ProcessStartInfo info){foreach(var key in info.Environment.Keys.Where(k=>Regex.IsMatch(k,"TOKEN|SECRET|API_KEY|PASSWORD|AUTH_HEADER",RegexOptions.IgnoreCase)).ToArray())info.Environment.Remove(key);}
 /// <param name="successUrl">Optional OAuthLanding page that the browser is sent to after a sign-in (127.0.0.1 only).</param>
 public static ProcessStartInfo Start(McpPreset p,string root,string folder,bool windows,McpCustom? custom=null,string successUrl=""){
  ProcessStartInfo info;
  if(p.Id==CapyBrowser.Id&&custom==null)return CapyBrowser.Start(root);
  if(p.Url!=""){
   string url=p.Url;ValidateUrl(url);
   var args=new List<string>{"-y",Bridge,url,"--transport","http-first","--auth-timeout","240","--silent"};
   if(successUrl.StartsWith("http://127.0.0.1:",StringComparison.Ordinal)&&!successUrl.Contains('?')&&!successUrl.Contains('#'))args.AddRange(new[]{"--auth-success-url",successUrl});
   if(new[]{"HTTPS_PROXY","HTTP_PROXY","https_proxy","http_proxy"}.Any(k=>!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(k))))args.Add("--enable-proxy");
   var headers=custom?.Headers??new();int index=0;var bound=new Dictionary<string,string>();
   foreach(var pair in headers.Where(h=>PublicHeaders.Contains(h.Key,StringComparer.OrdinalIgnoreCase))){string key="CAPYRIVER_MCP_HEADER_"+index++;args.AddRange(new[]{"--header",pair.Key+":${"+key+"}"});bound[key]=pair.Value;}
   info=Npx(root,args,windows);foreach(var kv in bound)info.Environment[kv.Key]=kv.Value;
  }else if(custom!=null){
   if(Path.GetFileNameWithoutExtension(custom.Command).Equals("npx",StringComparison.OrdinalIgnoreCase))info=Npx(root,custom.Args.ToList(),windows);
   else{info=new(){FileName=custom.Command,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=root,StandardInputEncoding=new System.Text.UTF8Encoding(false),StandardOutputEncoding=new System.Text.UTF8Encoding(false),StandardErrorEncoding=new System.Text.UTF8Encoding(false)};foreach(string a in custom.Args)info.ArgumentList.Add(a);CleanEnvironment(info);}
  }else{
   var args=new List<string>{"-y",p.Package+"@"+p.Version};
   if(p.Id=="filesystem"){if(!Directory.Exists(folder)||Path.GetFullPath(folder)==Path.GetPathRoot(Path.GetFullPath(folder)))throw new Exception("Выбери существующую отдельную рабочую папку, не весь диск");args.Add(Path.GetFullPath(folder));}
   if(p.Id=="aim-memory"){string home=Path.Combine(root,"aim-memory");Directory.CreateDirectory(home);args.AddRange(new[]{"--memory-path",home});}
   if(p.Id=="playwright")args.AddRange(new[]{"--headless","--isolated"});info=Npx(root,args,windows);
  }
  if(p.Url!="")info.Environment["MCP_REMOTE_CONFIG_DIR"]=McpRuntime.AuthDirectory(root,p.Id);
  if(p.Id=="memory-bank"){string home=Path.Combine(root,"memory-bank");Directory.CreateDirectory(home);info.Environment["MEMORY_BANK_ROOT"]=home;}
  if(p.Id=="memory")info.Environment["MEMORY_FILE_PATH"]=Path.Combine(root,"mcp-memory.jsonl");return info;
 }
 public static List<McpCustom> Import(string json){
  if(json.Length>300000)throw new Exception("Конфигурация больше 300 КБ");using var doc=JsonDocument.Parse(json);var root=doc.RootElement;
  if(root.TryGetProperty("mcpServers",out var servers)||root.TryGetProperty("servers",out servers))root=servers;
  if(root.ValueKind!=JsonValueKind.Object)throw new Exception("Нужен объект mcpServers / servers");var result=new List<McpCustom>();
  foreach(var property in root.EnumerateObject()){
   if(result.Count>=50)throw new Exception("Не больше 50 серверов за импорт");var d=property.Value;if(d.ValueKind!=JsonValueKind.Object)throw new Exception("Некорректная запись MCP");
   var c=new McpCustom{Name=property.Name};if(c.Name.Length>80||c.Name.Length==0)throw new Exception("Некорректное имя коннектора");c.Id="custom-"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(c.Name)))[..16].ToLowerInvariant();
   if(d.TryGetProperty("url",out var u)||d.TryGetProperty("serverUrl",out u)){c.Url=u.GetString()??"";ValidateUrl(c.Url);}else{
    c.Command=d.GetProperty("command").GetString()??"";if(c.Command.Length==0||c.Command.Length>500||Regex.IsMatch(Path.GetFileNameWithoutExtension(c.Command),@"^(cmd|powershell|pwsh|bash|sh|wscript|cscript)$",RegexOptions.IgnoreCase))throw new Exception("Укажи исполняемый MCP сервер, node/npx/uvx/docker, не оболочку cmd/powershell/sh.");
    if(d.TryGetProperty("args",out var a))c.Args=a.EnumerateArray().Select(x=>x.GetString()??"").ToArray();if(c.Args.Any(a=>Regex.IsMatch(a,@"(?i)(?:--(?:api[-_]?key|token|password|secret)|authorization:|--header-file|--debug)")))throw new Exception("Передавай секреты через env или headers, не args; debug/header-file не импортируются.");if(c.Args.Length>80||c.Args.Any(a=>a.Length>3000||Regex.IsMatch(a,@"(?i)(?:Bearer\s+|gh[pousr]_[A-Za-z0-9]|github_pat_)")))throw new Exception("Слишком длинные аргументы или секрет в args. Перенеси секрет в переменную окружения.");
   }
   // No API keys: remote servers sign in through OAuth, so env secrets and Authorization headers are refused.
   if(d.TryGetProperty("env",out var env)&&env.ValueKind==JsonValueKind.Object&&env.EnumerateObject().Any())throw new Exception("Ключи и переменные env не поддерживаются: удалённые MCP подключаются через вход OAuth. Убери env из конфигурации.");
   if(d.TryGetProperty("headers",out var headers))foreach(var h in headers.EnumerateObject()){
    string value=h.Value.GetString()??"";if(!Regex.IsMatch(h.Name,@"^[A-Za-z][A-Za-z0-9-]{0,70}$")||value.Length>500||value.Contains('\n')||value.Contains('\r'))throw new Exception("Некорректный заголовок MCP");
    if(!PublicHeaders.Contains(h.Name,StringComparer.OrdinalIgnoreCase)||value.Contains("${"))throw new Exception("Заголовки с ключами не поддерживаются: удалённые MCP подключаются через вход OAuth. Убери Authorization и похожие headers.");c.Headers[h.Name]=value;
   }
   result.Add(c);
  }
  if(result.Count==0)throw new Exception("Серверы в конфигурации не найдены");return result;
 }
}

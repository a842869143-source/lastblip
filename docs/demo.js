'use strict';
(() => {

// Only these published fictional cases can be opened. No local captures or user-entered codes.
const examples = [
  {
    id: 'switch', code: 'LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA',
    name: ['Lost focus','游戏切出'],
    headline: ['Why did the game lose focus?','游戏怎么切到桌面了？'],
    intro: ['The headset disconnected. How long until the game regained focus?',
      '耳机断开后，声音切到了外放。再过多久，焦点才切回游戏？'],
    icon: 'M9 4H4v5m11-5h5v5M4 15v5h5m11-5v5h-5M9 12h6m-3-3v6',
  },
  {
    id: 'repeat', code: 'LB23:600.599.601:LB1DN1/-420FAB/0FBA',
    name: ['Compare clips','切窗对照'],
    headline: ['Every ten minutes?','每十分钟闪一次？'],
    intro: ['Line up four focus returns at zero. Choose a row to see when the audio output switched, or open one clip.',
      '四次切窗，音频输出也跟着变了吗？选一行看详情，或切到单段回放。'],
    icon: 'M4 10V8a3 3 0 0 1 3-3h13l-3-3M20 5l-3 3M20 14v2a3 3 0 0 1-3 3H4l3 3M4 19l3-3',
  },
  {
    id: 'usb', code: 'LB22:692.503:LB1DN0/0K-A/360OAB/1450J-A',
    name: ['Headset cut out','耳机断连'],
    headline: ['Why did audio switch?','怎么突然外放了？'],
    intro: ['Select the USB disconnect, then the output change. How far apart were they?',
      '先点 USB 断开的记录，再点默认输出改变的记录，看看两个时刻相隔多久。'],
    icon: 'M3 14v-2a9 9 0 0 1 18 0v2M3 13h4v8H5a2 2 0 0 1-2-2Zm18 0h-4v8h2a2 2 0 0 0 2-2Z',
  },
  {
    id: 'sound', code: 'LB23:38.82.144:LB1DN0/0P-A',
    name: ['Mystery sound','莫名提示音'],
    headline: ['What made that sound?','刚才哪里响了一声？'],
    intro: ['Check which playback meter rose and compare the gaps. This demo uses level changes and plays no sound.',
      '看看哪个应用的播放电平升高了，再对照四次记录的间隔。演示只显示电平变化，不会播放声音。'],
    icon: 'M2 10v4m5-9v14m5-17v20m5-15v10m5-7v4',
  }
];

// Each clip is a separate desktop export. Gaps alone cannot recreate events.
// Keep the original last-clip link and code stable.
const repeated = [
  'LB20:600.599.601:LB1DN2/-720OAB/-380FAB/0FBA',
  'LB21:600.599.601:LB1DN2/-510FAB/-280OAB/0FBA',
  'LB22:600.599.601:LB1DN1/-340FAB/0FBA/460OAB',
  examples[1].code
];
const labels = {
  measureCTA:['Measure interval','测量间隔'],
  pair:['A/B','A/B'],pairCTA:['Compare A/B','两段对照'],copyMD:['Copy Markdown','复制 Markdown'],
  pairNote:['The report includes both clips, all four tracks and no gaps.','报告仅含这两段的四条轨道，不含捕获间隔。'],
  mdHint:['Copy the selected report','请复制选中的报告'],
  shareTrial:['Copy preset link','复制条件链接'],trialLabel:['Copy the link with these triggers','请复制带触发条件的链接'],
  summaryHead:['Auto summary','自动摘要'],
  labTitle:['Which events would trigger a clip?','哪些事件会触发捕获？'],
  labNote:['Preset preview · Fictional data only','场景预设试用 · 只使用虚构数据'],
  align:['Compare','对齐对照'], single:['One clip','单段回放'],
  returned:['Focus returned','焦点切回'], routed:['Output changed','输出变化'],
  fiction:['Fictional events · No sensors','虚构示例 · 不读取本机活动'],
  duration:['4-second replay','四秒回放'], eventTitle:['Event log','事件记录'],
  tip:['Use the arrow keys, Home or End to inspect events.','聚焦事件后按方向键切换，Home 和 End 跳到首尾。'],
  linkText:['Copy link','复制链接'], testTitle:['What to check next','接下来怎么查'],
  desktop:['Windows preview','查看桌面版界面'],
  installTitle:['Catch it on your PC','在自己的电脑上捕捉异常'],
  before:['Unzip LastBlip and start it before the next interruption. Press','提前解压并运行 LastBlip。异常出现后按'],
  after:['to pin the last minute. Windows 10/11 x64, .NET Framework 4.8+. The portable app is unsigned.',
    '固定最近一分钟。支持 Windows 10/11 x64，需要 .NET Framework 4.8 或更高版本。便携程序尚未签名。'],
  release:['Release notes & checksums','版本说明与校验值'], cases:['Case index & walkthroughs','案例索引与详解'],
  offlineTitle:['Have a replay code?','已经有回放码了？'],
  offlineNote:['Download the HTML file and open it locally. Paste a code or compare up to eight matching .md or .txt clips.',
    '在本地打开 HTML 回放页。粘贴一条回放码，或一次拖入最多 8 份同类的 .md 或 .txt 单段报告。'],
  offline:['Download offline reader','下载离线回放页'],code:['Copy sample code','复制示例回放码'],
  privacy:['Only fictional data is shown. No analytics or uploads by LastBlip. GitHub Pages logs visitor IPs for security.',
    '仅展示虚构数据。LastBlip 网页不做统计、不上传记录。GitHub Pages 出于安全目的会记录访客 IP。'],
  report:['Report an issue','提交反馈'],limit:['4 s','4 秒'],
  fallbackText:['Copy this example link','请复制下面的示例链接'],codeLabel:['Copy this sample code','请复制下面的示例回放码']
};
const $ = id => document.getElementById(id);
const put = (id, value) => { $(id).textContent = value; };
const repo = 'https://github.com/a842869143-source/lastblip';
const types = ['focus','sound','output','usb'];
const trackNames = [['Focus','焦点'],['Sound','声音'],['Output','输出'],['USB','USB']];
const language = () => (navigator.language || '').toLowerCase().startsWith('zh') ? 'zh' : 'en';
let lang, scene, events, selected, position, paused = false, frame = 0;
let rows = [], marks = [], measurePage;
let capture = 3, aligned = true, dual = null;
const comparing = () => scene.id === 'repeat';
const inspected = () => dual?.side==='A'?dual.ref:capture;
const currentCode = () => comparing() ? repeated[inspected()] : scene.code;
const tr = pair => pair[lang === 'zh' ? 1 : 0];
const percent = ms => (ms + 2000) / 40 + '%';
const timeLabel = ms => (ms > 0 ? '+' : '') + ms + ' ms';
const element = (name, cls, text) => {
  const node = document.createElement(name);
  if (cls) node.className = cls;
  if (text !== undefined) node.textContent = text;
  return node;
};

function describe(type) {
  return tr({
    FAB:['App A → App B','应用 A → 应用 B'],
    FBA:['App B → App A','应用 B → 应用 A'],
    OAB:['Output A → Output B','输出 A → 输出 B'],
    'P-S':['System sound meter rose','系统声音电平升高'],
    'P-A':['App A meter rose','应用 A 电平升高'],
    'K-A':['USB A disconnected','USB A 已断开'],
    'J-A':['USB A reconnected','USB A 重新接入']
  }[type]);
}

// Short labels fit beside the events. The log and accessible names keep full descriptions.
function markLabel(ev) {
  const text = tr({
    FAB:['A → B','A → B'], FBA:['B → A','B → A'], OAB:['A → B','A → B'],
    'P-S':['System level rose','系统电平升高'], 'P-A':['App A level rose','应用 A 电平升高'],
    'K-A':['A disconnected','A 断开'], 'J-A':['A returned','A 接入']
  }[ev.type]);
  const before = ev.type === 'FAB' || ev.ms > 0 || (ev.ms === 0 && ev.type === 'K-A');
  return element('span',before ? 'note before' : 'note',text);
}

// Internal fixture layout only. Read untrusted codes with the offline reader.
function unpack(code) {
  const parts = code.split(':');
  const [header, ...lines] = parts.pop().split('/');
  const events = lines.map(line => {
    const type = line.slice(-3);
    return { ms:Number(line.slice(0,-3)), type, lane:({F:0,P:1,O:2,J:3,K:3})[type[0]] };
  });
  return {events, index:Number(header.at(-1)), gaps:parts.length ? parts[1].split('.').map(Number) : []};
}

function action(icon, text) {
  const b = element('button');
  b.type = 'button';
  const ns = 'http://www.w3.org/2000/svg';
  const svg = document.createElementNS(ns, 'svg');
  const line = document.createElementNS(ns, 'path');
  svg.setAttribute('viewBox','0 0 24 24');
  svg.setAttribute('aria-hidden','true');
  line.setAttribute('d', icon);
  svg.append(line);
  b.append(svg, document.createTextNode(text));
  return b;
}


// The rehearsal only evaluates a fictional clip. The four switches can
// travel in its link but never change the underlying sample replay code.
const profiles = [
  {mask:7, name:['General','综合观察'], icon:'M3 6h5m4 0h9M3 12h10m4 0h4M3 18h2m4 0h12M8 4v4m5 2v4m-8 2v4',
    hint:['Catch quick focus returns, USB disconnects and default output changes.',
      '捕捉短时切窗往返、USB 断开和默认输出变化。']},
  {mask:1, name:['Game loses focus','游戏被切出'], icon:'M8 8h13v11H8zM5 15H3V4h13v1M8 11h13',
    hint:['Catch a switch away and back within 2 s. If the game stays minimized, choose it in the Windows app’s Focus menu.',
      '捕捉 2 秒内切出又切回的情况。如果游戏一直停在后台，在桌面版的焦点菜单里选中它。']},
  {mask:8, name:['Mystery chime','莫名提示音'], icon:examples[3].icon,
    hint:['Keep a clip when a playback meter rises. A muted app can also trigger it.',
      '播放电平升高时保留片段。静音的应用也可能触发。']},
  {mask:2, name:['USB drops','USB 反复断开'], icon:'M8 9V3h8v6M6 9h12v5q0 4-4 4h-4q-4 0-4-4zM12 18v4M11 6v.5M14 6v.5',
    hint:['Catch a USB disconnect. A nearby connection is context and does not start a second clip.',
      'USB 断开时保留片段。附近的设备接入会作为上下文显示，接入本身不会触发。']},
  {mask:6, name:['Headset cuts out','耳机突然无声'], icon:examples[2].icon,
    hint:['Watch for an output switch or USB disconnect. Silence alone will not trigger this preset.',
      '默认输出切换或 USB 断开都会触发。如果两者都没变，单纯没声音不会触发。']}
];
const triggers = [
  [1,['Focus back within 2 s','2 秒内切回']],
  [2,['USB disconnect','USB 断开']],
  [4,['Default output change','默认输出变化']],
  [8,['Meter rise','播放电平升高']]
];
let mask = 1;
const trialMask = () => scene.id === 'usb' ? 6 : scene.id === 'sound' ? 8 : 1;
const suggestion = () => selected < 0 ? trialMask() : [1,8,6,2][events[selected].lane];
const pointsFor = list => list.map(e => ({ms:e.ms,lane:e.lane,type:e.type[0],a:e.type[1],b:e.type[2]}));

function summarize(index) {
  put('summaryTime',index < 0 ? tr(['Before the first event','首条记录之前']) : timeLabel(events[index].ms));
  const points=pointsFor(events);
  const tip=Casebook.suggest({events:points,rhythm:{regular:comparing()}},index);
  $('readCase').hidden=index<0;
  $('readCase').href='#'+lang+'/cases/'+tip.id;
  put('readCase',tr(['Explore ','查阅 '])+tip.no+' · '+tip[lang].title+' →');
  const b=index < 0 ? null : automaticBrief(points,index,lang==='zh');
  put('finding',b ? b.title : tr(['No event selected yet','还没有选中事件']));
  put('observed',b ? b.observation : tr(['Choose a mark or press Play to follow the events in order.','点选一个标记，或按播放顺序查看。']));
  put('probe',b ? b.check : tr(['Move the playhead forward to see the next check.','向前移动播放头，查看对应的排查建议。']));
  put('caveat',b ? b.limit : '');
  $('across').hidden=!comparing() || !!dual;
  if (comparing()) {
    const clips=repeated.map(code=>unpack(code).events);
    const changes=clips.map(c=>c.find(p=>p.lane===2)?.ms);
    const before=changes.filter(t=>t<0).length, after=changes.filter(t=>t>0).length;
    const missing=changes.filter(t=>t===undefined).length;
    const durations=clips.map(c=>-c.find(p=>p.type==='FAB').ms);
    const span=Math.min(...durations)+'–'+Math.max(...durations);
    put('across',tr(['Across four clips, time away was '+span+' ms. Output changed before '+before+' returns and after '+after+'. No change was recorded in '+missing+' clip.',
      '四段中切出持续 '+span+' 毫秒。默认输出有 '+before+' 次在切回前变化，'+after+' 次在切回后变化，另有 '+missing+' 段未见变化。']));
  }
  const name=tr(profiles.find(p=>p.mask===suggestion()).name);
  put('tryPreset',tr(['Try “'+name+'”','试用「'+name+'」预设']));
}

function initLab() {
  $('profiles').setAttribute('aria-label',tr(['Scenario presets','场景预设']));
  $('checks').setAttribute('aria-label',tr(['Edit triggers','调整触发条件']));
  $('profiles').replaceChildren(...profiles.map(p=>{
    const b=action(p.icon,tr(p.name));
    b.onclick=()=>{mask=p.mask;runTrial();rememberView();};
    return b;
  }));
  $('checks').replaceChildren(...triggers.map(([flag,name])=>{
    const label=element('label');
    const input=element('input');
    input.type='checkbox';
    input.onchange=()=>{mask=input.checked ? mask|flag : mask&~flag;runTrial();rememberView();};
    label.append(input,document.createTextNode(tr(name)));
    return label;
  }));
  runTrial();
}

function runTrial() {
  $('fallback').hidden=true;
  $('trialFallback').hidden=true;
  put('shareTrial',tr(labels.shareTrial));
  put('linkText',tr(labels.linkText));
  const current=profiles.find(p=>p.mask===mask);
  [...$('profiles').children].forEach((b,i)=>b.setAttribute('aria-pressed',profiles[i]===current));
  $('checks').querySelectorAll('input').forEach((input,i)=>input.checked=!!(mask&triggers[i][0]));
  put('setting',current ? tr(current.name) : tr(['Custom triggers','自定义触发条件']));
  put('guide',current ? tr(current.hint) : tr(['Any checked event can trigger a clip. Try changing one condition at a time.',
    '勾选的任一条件都可以触发记录。试着每次改一个条件，看看结果有什么不同。']));
  const points=pointsFor(events);
  const hits=matchTriggers(points,mask);
  put('testing',tr(['In the selected clip','当前样例'])+'  ·  '+tr(scene.name)+(comparing()?'  /  0'+(inspected()+1):''));
  put('matchTitle',!mask ? tr(['Choose a trigger','请勾选触发条件']) :
    hits.length ? tr([hits.length+(hits.length===1?' matching event':' matching events'),hits.length+' 个触发点']) :
    tr(['No matching events','没有匹配的事件']));
  $('matches').replaceChildren(...hits.map(e=>{
    const button=element('button',types[e.lane]);
    button.type='button';
    button.append(element('i','blip'),element('span','',tr(trackNames[e.lane])),
      element('span','hitTime',timeLabel(e.ms)),element('span','jump','↗'));
    button.onclick=()=>{
      stop();seek(e.ms);rememberView();
      const row=rows[points.indexOf(e)];
      row.focus({preventScroll:true});
      row.scrollIntoView({block:'center'});
    };
    return button;
  }));
  put('context',hits.length ? tr(['Select a match to inspect it. LastBlip keeps up to 2 s on either side from all four tracks.',
    '点触发点回看。桌面版会保留该点前后各 2 秒内四条轨道的变化。']) :
    tr(['Try another preset or example. No watch runs in this browser.','换个预设或示例试试。网页不会启动本机观察。']));
}

$('suggest').onclick=()=>{
  stop();mask=suggestion();runTrial();rememberView();
  const btn=$('profiles').querySelector('[aria-pressed=true]');
  btn.focus({preventScroll:true});
  $('labTitle').scrollIntoView({block:'center'});
};

const scheme=window.matchMedia('(prefers-color-scheme: dark)');
let manualTheme=false;
function paintTheme(dark) {
  document.documentElement.dataset.mode=dark?'dark':'light';
  const text=tr(dark?['Switch to light theme','切换浅色主题']:['Switch to dark theme','切换深色主题']);
  $('theme').title=text;
  $('theme').setAttribute('aria-label',text);
  $('themeIcon').setAttribute('d',dark?
    'M17 12a5 5 0 1 1-10 0 5 5 0 1 1 10 0M12 1v2m0 18v2M1 12h2m18 0h2M4 4l1.6 1.6m12.8 12.8L20 20M4 20l1.6-1.6M18.4 5.6 20 4':
    'M21 14A9.4 9.4 0 0 1 10 3a9.2 9.2 0 1 0 11 11Z');
  const preview = dual ? (dark?'pair-night':'pair') : scene.id === 'repeat' ? (dark ? 'repeat-night' : 'repeats') : dark ? 'night' : 'demo';
  $('desktop').href = 'images/' + preview + '-' + lang + '.png';
}
$('theme').onclick=()=>{ manualTheme=true; paintTheme(document.documentElement.dataset.mode!=='dark'); };
scheme.addEventListener('change',e=>{ if(!manualTheme)paintTheme(e.matches); });

function labelsAndButtons() {
  const zh = lang === 'zh';
  document.documentElement.lang = zh ? 'zh-CN' : 'en';
  document.title = 'LastBlip · ' + tr(scene.name);
  for (const [key,pair] of Object.entries(labels)) put(key,tr(pair));
  put('lang',zh ? 'English' : '中文');
  $('lang').lang = zh ? 'en' : 'zh-CN';
  $('lang').setAttribute('aria-label',zh ? 'English' : '中文');
  $('github').href = zh ? repo + '/blob/main/README.zh-CN.md' : repo + '#readme';
  paintTheme(manualTheme?document.documentElement.dataset.mode==='dark':scheme.matches);
  $('openBook').title=tr(['Search cases (Ctrl+K)','搜索排查案例（Ctrl+K）']);
  $('cases').href = repo + (zh ? '/blob/main/docs/cases.zh-CN.md' : '/blob/main/docs/cases.md');
  $('download').setAttribute('aria-label',tr(['Download Windows x64 portable ZIP','下载 Windows x64 便携压缩包']));
  $('scenarios').setAttribute('aria-label',tr(['Choose an example','选择示例']));
  $('player').setAttribute('aria-label',tr(['Interactive timeline','交互式时间线']));
  $('saveReplay').replaceChildren(ReplayTools.icon('save'),tr(dual?['Save A/B','保存对照']:['Save replay','保存回放']));
  $('scrub').setAttribute('aria-label',tr(['Time relative to the selected example','相对时间']));
  put('headline',tr(scene.headline));
  put('intro',tr(scene.intro));
  $('openBook').href='#'+lang+'/cases';
  put('openText',tr(['12 Windows cases','12 个排查案例']));

  $('scenarios').replaceChildren(...examples.map(ex => {
    const b = action(ex.icon,tr(ex.name));
    b.setAttribute('aria-pressed',ex === scene);
    b.onclick = () => {
      openScene(ex);
      $('scenarios').querySelector('[aria-pressed=true]').focus({preventScroll:true});
    };
    return b;
  }));
}

// Links can select only published clip numbers, an inspected side and a
// lane. Private codes are never accepted by the hosted demo.
function comparisonSlice(index) {
  const clip=unpack(repeated[index]);
  return {events:pointsFor(clip.events),index:clip.index,demo:true,trimmed:false};
}
function activePair() {
  return compareClips(comparisonSlice(dual.ref),comparisonSlice(capture),'R',dual.lane);
}
function pairCode() {
  const core=n=>repeated[n].split(':').pop();
  return 'LB3R'+'FSOU'[dual.lane]+':'+core(dual.ref)+':'+core(capture);
}
function showPair() {
  drawPairChart($('duo'),activePair(),lang==='zh');
  const label=i=>tr(['Clip '+(i+1),'片段 '+(i+1)]);
  for (const [id,index,other,letter] of [['ref',dual.ref,capture,'A'],['test',capture,dual.ref,'B']]) {
    const box=$(id);
    box.setAttribute('aria-label',letter+tr([' clip',' 片段']));
    box.replaceChildren(...repeated.map((_,i)=>{
      const o=element('option','',letter+' · '+label(i));
      o.value=i;
      o.disabled=i===other;
      o.selected=i===index;
      return o;
    }));
    const btn=$('inspect'+letter);
    btn.textContent=letter+' · '+label(index);
    btn.setAttribute('aria-pressed',dual.side===letter);
  }
  $('swapAB').title=tr(['Swap clips','交换两段']);
  $('swapAB').setAttribute('aria-label',$('swapAB').title);
  $('signal').setAttribute('aria-label',tr(['Comparison track','对照轨道']));
  $('signal').replaceChildren(...trackNames.map((name,i)=>{
    const o=element('option','',tr(name));
    o.value=i;o.selected=i===dual.lane;
    return o;
  }));
  $('inspect').setAttribute('aria-label',tr(['Inspect one clip','查看单段事件']));
  put('eventTitle',tr(['Events in ','事件明细 · '])+dual.side);
  put('pairLimit',pairSummary(activePair(),lang==='zh').scope);
  put('summaryHead',dual.side+' · '+tr(labels.summaryHead));
  put('labNote',dual.side+' · '+tr(labels.labNote));
  put('code',tr(['Copy sample LB3','复制示例 LB3 码']));
  put('headline',tr(['What changed this time?','两次切窗，差在哪？']));
  put('intro',tr(['Compare two of the four focus returns. Switch A or B to see when the audio output changed.',
     '用焦点切回的时刻对齐两段。换一组 A 和 B，看看音频输出在哪次变了。']));
}
function enterPair() {
  const i=comparing()?capture:3;
  const ref=i===3?2:3;
  openScene(examples[1],0,i,true,undefined,{ref,lane:2,side:'B'});
}
function adaptPair(ref,other,lane,side) {
  if (!dual || ref===other || !repeated[ref] || !repeated[other] || !types[lane]) return;
  openScene(scene,position,other,true,undefined,{ref,lane,side});
}
function partLink() {
  return '/'+(capture+1)+'/pair/'+(dual.ref+1)+'/'+types[dual.lane]+(dual.side==='A'?'/a':'');
}

async function copyReport() {
  if (!dual) return;
  const report=pairMarkdown(activePair(),pairCode(),lang==='zh');
  const current=()=>dual && report===pairMarkdown(activePair(),pairCode(),lang==='zh');
  clearTimeout(feedback);
  try {
    await navigator.clipboard.writeText(report);
    if (!current()) return;
    put('copyMD',tr(['Report copied','已复制报告']));
    put('notice',$('copyMD').textContent);
    feedback=setTimeout(()=>{put('copyMD',tr(labels.copyMD));put('notice','');},2100);
  } catch {
    if (!current()) return;
    const fallback=$('mdFallback');
    fallback.hidden=false; fallback.open=true;
    put('mdText',report);
    $('mdText').focus();
    getSelection().selectAllChildren($('mdText'));
  }
}

function showView(compare) {
  aligned = compare;
  const many = comparing();
  $('singleTitle').hidden = many;
  $('views').hidden = !many;
  $('views').setAttribute('aria-label',tr(['Timeline layout','时间线视图']));
  $('player').classList.toggle('paired',!!dual);
  for (const id of ['pairView','pairFoot','inspect','copyMD']) $(id).hidden=!dual;
  $('tryPair').hidden=!!dual;
  $('mdFallback').hidden=true;
  put('mdText','');
  $('pair').setAttribute('aria-label',tr(['Compare two clips','两段对照']));
  $('pair').setAttribute('aria-pressed',!!dual);
  $('align').setAttribute('aria-pressed',aligned && !dual);
  $('single').setAttribute('aria-pressed',!aligned);
  $('comparison').hidden = !many || !aligned || !!dual;
  $('groupSummary').hidden = $('comparison').hidden;
  if (!$('groupSummary').hidden) {
    GroupOverview.render($('groupSummary'),repeated.map((_,i)=>comparisonSlice(i)),lang==='zh',capture,(i,ms)=>{
      openScene(scene,ms,i,false);
      const row=rows[events.findIndex(e=>e.ms===ms)];
      row?.focus({preventScroll:true});
      $('player').scrollIntoView({block:'nearest'});
    });
  }
  $('plot').hidden = many && aligned;
  $('fallback').hidden = true;
}

// Compare the four published examples at a common origin. The moving cursor
// uses the same clock as the selected clip's event log and single-clip plot.
function drawComparison() {
  const axis = $('compareAxis');
  const ticks = element('span','compare-scale');
  for (const n of [-2,-1,0,1,2]) {
    const tick=element('span','tick'+(n===0?' zero':''),(n>0?'+':'')+n+tr([' s',' 秒']));
    tick.style.left=percent(n*1000);
    ticks.append(tick);
  }
  axis.replaceChildren(element('span','clip-no',tr(['Clip','片段'])),element('span','away',tr(['Away','切走'])),
    ticks,element('span','offset',tr(trackNames[2])));
  const clips=$('clips');
  clips.setAttribute('aria-label',tr(['Select a capture, in order of occurrence','按发生顺序选择片段']));
  clips.replaceChildren(...repeated.map((code,i) => {
    const points=unpack(code).events;
    const away=points.find(p=>p.type==='FAB').ms;
    const change=points.find(p=>p.lane===2);
    const awayText=timeLabel(-away).replace('+','');
    const delta=change ? timeLabel(change.ms).replace('-','−') : tr(['None seen','未见']);
    const button=element('button','compare-line clip');
    button.type='button';
    button.setAttribute('aria-pressed',i===capture);
    button.setAttribute('aria-label',tr(['Clip '+(i+1)+', away '+awayText+', output '+delta,
      '片段 '+(i+1)+'，切走 '+awayText+'，输出 '+delta]));
    const rail=element('span','compare-rail');
    rail.setAttribute('aria-hidden','true');
    const band=element('i','away-band');
    band.style.left=percent(away);
    band.style.width=(-away/40)+'%';
    rail.append(band);
    if (change) {
      const bridge=element('i','bridge');
      bridge.style.left=percent(Math.min(0,change.ms));
      bridge.style.width=(Math.abs(change.ms)/40)+'%';
      const mark=element('span','change output');
      mark.style.left=percent(change.ms);
      mark.append(element('i','blip'));
      rail.append(bridge,mark);
    }
    const anchor=element('span','return focus');
    anchor.append(element('i','blip'));
    rail.append(anchor,element('i','sweep'));
    button.append(element('span','clip-no','0'+(i+1)),element('span','away',awayText),rail,
      element('span','offset'+(change?' has-event':''),delta));
    button.onclick=()=>{
      openScene(scene,0,i,true);
      $('clips').children[i].focus({preventScroll:true});
      put('notice',$('eventTitle').textContent+', '+delta);
    };
    return button;
  }));
}

function drawGaps(gaps) {
  const host = $('intervals');
  host.replaceChildren();
  host.hidden = !gaps.length;
  if (!gaps.length) return;
  const times = element('div','gaps');
  times.append(element('i'));
  for (const gap of gaps) {
    times.append(element('span','',Math.floor(gap/60) + ':' + String(gap % 60).padStart(2,'0')),element('i'));
  }
  times.querySelectorAll('i')[comparing()?capture:gaps.length].classList.add('current');
  const note=comparing() ? tr(['Code includes clip '+(capture+1)+' and these gaps.','回放码包含第 '+(capture+1)+' 段和以上间隔。'])
    : tr(['Showing the last of ' + (gaps.length+1) + ' clips.','共 '+(gaps.length+1)+' 次捕获，仅展示最后一段。']);
  host.append(element('strong','',tr(['Gaps between captures (m:ss)','捕获间隔（分:秒）'])),times,element('p','',note));
}

function draw() {
  if (comparing()) {
    put('eventTitle',tr(['Clip '+(capture+1)+' of 4','第 '+(capture+1)+' 段，共 4 段']));
    drawComparison();
  }
  $('keys').replaceChildren();
  $('marks').replaceChildren();
  $('rows').replaceChildren();
  const axis = document.querySelector('.axis');
  axis.replaceChildren();
  for (let n=-4;n<=4;n++) {
    const line = element('span','grid' + (n===0?' zero':n%2?' minor':''));
    line.style.left = percent(n*500);
    line.setAttribute('aria-hidden','true');
    $('marks').append(line);
    if (n%2) continue;
    const tick = element('span','tick' + (n===0?' zero':''),(n>0?'+':'') + n/2 + tr([' s',' 秒']));
    tick.style.left = line.style.left;
    axis.append(tick);
  }
  const rails = types.map((name,i) => {
    const key = element('span','key '+name);
    key.append(element('i','blip'),tr(trackNames[i]));
    $('keys').append(key);
    const rail = element('div','rail '+name);
    $('marks').append(rail);
    return rail;
  });
  rows = []; marks = [];
  events.forEach((ev,i) => {
    const rail = rails[ev.lane], desc = describe(ev.type);
    const a11y = [timeLabel(ev.ms),tr(trackNames[ev.lane]),desc].join(', ');
    const departure = ev.type==='FBA' && events.slice(0,i).find(e=>e.type==='FAB');
    if (departure) {
      const duration = element('span','span');
      duration.style.left = percent(departure.ms);
      duration.style.width = (ev.ms-departure.ms)/40+'%';
      rail.append(duration);
    }
    const mark = element('button','pin');
    mark.type = 'button';
    mark.append(element('i','blip'),markLabel(ev));
    mark.style.left = percent(ev.ms);
    mark.setAttribute('aria-label',a11y);
    mark.title = a11y;
    rail.append(mark);
    const row = element('button','row '+types[ev.lane]);
    row.type='button';
    row.dataset.event=mark.dataset.event=i;
    row.setAttribute('aria-label',a11y);
    const dot = element('span','glyph');
    dot.append(element('i','blip'));
    row.append(element('span','ms',timeLabel(ev.ms)),dot,element('span','',desc));
    row.onclick = mark.onclick = () => { stop(); seek(ev.ms);rememberView(); };
    $('rows').append(row);
    rows.push(row); marks.push(mark);
  });
}

function seek(ms) {
  position = Math.round(Math.max(-2000, Math.min(2000,ms))/10)*10;
  let index = -1;
  for (let i=0; i<events.length && events[i].ms<=position; i++) index=i;
  if (selected !== index) {
    rows.forEach((row,i) => {
      row.setAttribute('aria-pressed', i===index);
      marks[i].setAttribute('aria-pressed', i===index);
    });
    selected=index;
    showEvent(index,events.length,lang==='zh');
    summarize(index);
    Interval.render($('intervalPanel'),measurePage,index,lang==='zh',jumpToEndpoint);
  }
  $('playhead').style.left = percent(position);
  if (comparing()) $(dual?'duo':'comparison').style.setProperty('--cursor',percent(position));
  $('scrub').style.setProperty('--progress',percent(position));
  $('scrub').value = position;
  $('scrub').setAttribute('aria-valuetext',timeLabel(position));
  put('time',timeLabel(position));
  $('trialFallback').hidden = true;
  $('fallback').hidden = true;
}

function stop(resume=false) {
  cancelAnimationFrame(frame); frame=0; paused=resume;
  $('playicon').firstElementChild.setAttribute('d','M7 4 20 12 7 20Z');
  put('playText',tr(resume ? ['Resume','继续'] : ['Play','播放']));
}
function play() {
  if (frame) { stop(true);rememberView();return; }
  const start = paused && position<2000 ? position : -2000;
  const began = performance.now();
  const reduced = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const playEvents = dual ? [dual.ref,capture].flatMap(i=>unpack(repeated[i]).events) : comparing() && aligned ? repeated.flatMap(code=>unpack(code).events) : events;
  const stops = [-2000,...playEvents.map(ev=>ev.ms),2000];
  $('playicon').firstElementChild.setAttribute('d','M6 5H10V19H6ZM14 5H18V19H14Z');
  put('playText',tr(['Pause','暂停']));
  seek(start);
  const step = now => {
    const next = Math.min(2000, start + now-began);
    const display = reduced ? stops.reduce((at,t)=>t>at && t<=next ? t : at,start) : next;
    if (display !== position) seek(display);
    if (next>=2000) { stop(); rememberView(); }
    else frame=requestAnimationFrame(step);
  };
  frame=requestAnimationFrame(step);
}

function jumpToEndpoint(i) {
  stop();
  seek(events[i].ms);
  rememberView();
}
function paintEndpoints() {
  const span=Interval.range($('intervalPanel'));
  const band=$('measureBand');
  band.hidden=!span;
  put('duration',span ? tr(['A to B','两点间隔'])+'   ·   '+
    Math.abs(events[span[0]].ms-events[span[1]].ms)+' ms' : tr(labels.duration));
  for (let i=0;i<rows.length;i++) {
    if (span?.includes(i)) rows[i].dataset.endpoint=i===span[0]?'A':'B';
    else delete rows[i].dataset.endpoint;
  }
  if (!span) return;
  const [a,b]=span.map(i=>events[i].ms);
  band.style.left=percent(Math.min(a,b));
  band.style.width=Math.abs(a-b)/40+'%';
  band.dataset.first=a<=b?'A':'B';
  band.dataset.last=a<=b?'B':'A';
}
function openScene(ex,ms,index=3,compare=true,flags=undefined,pair=null,range=null) {
  dual=pair;
  clearTimeout(feedback);
  const other = scene !== ex;
  if (!readingAddress && (other || !compare || pair)) $('groupSummary').open=false;
  scene=ex;
  if (other || flags!==undefined) mask=flags ?? trialMask();
  capture=index;
  showView(compare);
  const fixture=unpack(currentCode());
  events=fixture.events;
  measurePage={events:pointsFor(events),index:fixture.index,demo:true,trimmed:false};
  $('tryMeasure').hidden=events.length<2 || comparing();
  selected=null;
  stop();
  labelsAndButtons();
  draw();
  drawGaps(dual ? [] : fixture.gaps);
  if (dual) showPair();
  initLab();
  seek(ms === undefined ? events[fixture.index].ms : ms);
  if(range) Interval.show($('intervalPanel'),...range);
  paintEndpoints();
  $('codeFallback').hidden=true;
  put('notice','');
  rememberView();
}
// Links carry the four switches and two bounded positions in a published example.
// Keep every v0.4 link valid and omit the suffix for the usual selection.
const switches = ['focus','usb','output','sound'];
function selectedFlags(value) {
  return switches.filter((_,i)=>value & (1<<i)).join(',') || 'none';
}
function readFlags(value) {
  if (value==='none') return 0;
  if (!value || value.length>22) return null;
  const parts=value.split(',');
  if (parts.length>4 || new Set(parts).size!==parts.length || !parts.every(n=>switches.includes(n))) return null;
  return parts.reduce((n,key)=>n | (1<<switches.indexOf(key)),0);
}
function readOptions(settings) {
  if (!settings || settings.length>40) return null;
  const match=settings.match(/^(?:on=([a-z,]+)(?:&(?=measure=)|$))?(?:measure=([1-9])-([1-9]))?$/);
  if (!match) return null;
  const flags=match[1] ? readFlags(match[1]) : null;
  if ((match[1] && flags===null) || (match[2] && match[2]===match[3])) return null;
  return {flags,range:match[2]?[+match[2]-1,+match[3]-1]:null};
}
function matchTriggers(points,mask) {
  let prev=null;
  return points.filter(e=>{
    if(e.type==='F'){
      const back=prev && e.ms-prev.ms<=2000 && prev.a===e.b && prev.b===e.a;
      prev=back ? null : e;
      return back && (mask&1);
    }
    return mask & ({P:8,O:4,K:2}[e.type] || 0);
  });
}
function bookTitle(c) {
  document.title=c[lang].title+' · '+c.no+' · LastBlip';
  put('report',tr(['Contribute a case','贡献排查案例'])+'  ·  '+c.no+'  ↗');
  $('report').href=repo+'/issues/new?template=case.yml&case_number='+c.no;
  const route=c.no==='F02'?'repeat':c.preset===4?'usb/360':c.preset===3?'usb/0?on=usb':c.preset===2?'sound':'switch';
  $('caseHub').querySelector('.bk-back').href='#'+lang+'/'+route;
}
const book=Casebook.mount($('caseHub'),{select(c) {
  const hash='#'+lang+'/cases/'+c.id;
  if (location.hash!==hash) history.pushState(null,'',hash);
  bookTitle(c);
}});
let readingAddress=false;
function route() {
  readingAddress=true;
  try { loadAddress(); } finally { readingAddress=false; }
}
function loadAddress() {
  const guide=location.hash.match(/^#(en|zh)\/cases(?:\/([a-z-]{2,38}))?$/);
  const showBook=!!(guide && (!guide[2] || Casebook.byId(guide[2])));
  const departing=!$('caseHub').hidden && !showBook;
  $('caseHub').hidden=!showBook;
  $('demoHome').hidden=document.querySelector('.hero').hidden=showBook;
  if (showBook) {
    if (frame) stop();
    lang=guide[1];
    scene=examples[0];
    labelsAndButtons();
    book.show(lang==='zh',guide[2]);
    const nav=element('a','bk-back',tr(['Try the timeline →','打开四轨演示 →']));
    $('caseHub').querySelector('.bk-head').append(nav);
    bookTitle(book.current());
    window.scrollTo(0,0);
    return;
  }
  book.clear();
  $('report').href=repo+'/issues/new/choose';
  if (departing || $('groupSummary').open || (scene && location.hash.split('/')[1]!==scene.id)) window.scrollTo(0,0);
  const [address,settings,extra] = location.hash.split('?');
  const [,locale,id,ms,num,view,ref,lane,inspect] = address.match(/^#(en|zh)(?:\/(switch|repeat|usb|sound)(?:\/(-?\d{1,4})(?:\/([1-4])(?:\/(one|group|pair\/([1-4])\/(focus|sound|output|usb)(\/a)?))?)?)?)?$/) || [];
  lang=locale || language();
  const ex=examples.find(item=>item.id===id && (!num || id==='repeat'));
  const options=ex && extra===undefined ? readOptions(settings) : null;
  const flags=options?.flags ?? null;
  const range=options?.range ?? null;
  const pair=ref && ex && ref!==num ? {ref:Number(ref)-1,lane:types.indexOf(lane),side:inspect?'A':'B'} : null;
  $('groupSummary').open=view==='group' && ex?.id==='repeat';
  openScene(ex || examples[0],ms!==undefined && Math.abs(+ms)<=2000 ? Number(ms) : undefined,
    num && ex ? Number(num)-1 : 3,view!=='one',flags,pair,range);
  if ($('groupSummary').open) $('groupSummary').scrollIntoView({block:'nearest'});
}

function publicHash() {
  const group=comparing() && !dual && aligned && $('groupSummary').open;
  const suffix=dual ? partLink() : group ? '/'+(capture+1)+'/group' :
    comparing() && (capture!==3 || !aligned) ? '/'+(capture+1)+(aligned?'':'/one') : '';
  const options=[];
  if (mask!==trialMask()) options.push('on='+selectedFlags(mask));
  const span=Interval.range($('intervalPanel'));
  if (span) options.push('measure='+span.map(i=>i+1).join('-'));
  return '#'+lang+'/'+scene.id+'/'+position+suffix+(options.length?'?'+options.join('&'):'');
}
// Preserve explicit navigation across reload without writing during playback.
// The allowlist is the same as Copy link. No search, answer or file data.
function rememberView() {
  if (readingAddress || !$('caseHub').hidden || !scene) return;
  const next=publicHash();
  if (location.hash!==next) history.replaceState(null,'',next);
}
let feedback;
async function copy(link,lab=false) {
  if (link && frame) stop(true);
  const url = document.querySelector('meta[property="og:url"]').content+publicHash();
  const text = link ? url : dual ? pairCode() : currentCode();
  const id = lab ? 'shareTrial' : link ? 'linkText' : 'code';
  const caption=key=>key==='code' && dual ? tr(['Copy sample LB3','复制示例 LB3 码']) : tr(labels[key]);
  clearTimeout(feedback);
  for (const label of ['linkText','code','shareTrial','copyMD']) put(label,caption(label));
  $('fallback').hidden=true; $('codeFallback').hidden=true; $('trialFallback').hidden=true;
  try {
    await navigator.clipboard.writeText(text);
    const msg=tr(['Copied','已复制']);
    put(id,msg); put('notice',msg);
    feedback=setTimeout(()=>{put(id,caption(id));put('notice','');},2100);
  } catch {
    const input = $(lab?'trialLink':link?'address':'copyCode');
    $(lab?'trialFallback':link?'fallback':'codeFallback').hidden=false;
    input.value=text; input.focus(); input.select();
  }
}
const showEvent=ReplayTools.pager($('count'),$('rows'),$('marks'),index=>{
  stop();seek(events[index].ms);rememberView();
});
$('saveReplay').onclick=()=>{
  if (frame) stop(true);
  const code=currentCode(), {events,index,gaps}=unpack(code);
  const slice={events:pointsFor(events),index,demo:true,trimmed:false,
    rhythm:gaps.length?{gaps,example:+code[3]}:null};
  ReplayTools.preview($('saveReplay'),slice,dual?activePair():null,lang==='zh');
};
$('intervalPanel').addEventListener('intervalchange',()=>{
  if(frame) stop(true);
  paintEndpoints();
  $('fallback').hidden=$('trialFallback').hidden=true;
  rememberView();
});
function tryMeasure() {
  const host=$('intervalPanel');
  if(host.hidden) return;
  if (!Interval.range(host)) {
    const end=scene.id==='usb'?1:events.length-1;
    Interval.show(host,0,end);
    jumpToEndpoint(end);
  }
  host.querySelector('.iv-a').focus({preventScroll:true});
  host.scrollIntoView({block:'nearest'});
}
$('tryMeasure').onclick=tryMeasure;
$('play').onclick=play;
$('scrub').oninput=()=>{stop(true);seek(+$('scrub').value);};
$('scrub').onchange=rememberView;
$('groupSummary').addEventListener('toggle',()=>{if(!$('groupSummary').hidden)rememberView();});
$('align').onclick=()=>{ if(dual) openScene(scene,position,capture,true); else { showView(true);rememberView(); } };
$('single').onclick=()=>{ if(dual) openScene(scene,position,dual.side==='A'?dual.ref:capture,false); else { showView(false);rememberView(); } };
$('pair').onclick=()=>{if(!dual)enterPair();};
$('tryPair').onclick=()=>{
  enterPair(); $('pair').focus({preventScroll:true});
  $('player').scrollIntoView({block:'nearest'});
};
$('ref').onchange=()=>adaptPair(+$('ref').value,capture,dual.lane,dual.side);
$('test').onchange=()=>adaptPair(dual.ref,+$('test').value,dual.lane,dual.side);
$('swapAB').onclick=()=>adaptPair(capture,dual.ref,dual.lane,dual.side);
$('signal').onchange=()=>adaptPair(dual.ref,capture,+$('signal').value,dual.side);
for(const side of ['A','B']) $('inspect'+side).onclick=()=>adaptPair(dual.ref,capture,dual.lane,side);
$('copyMD').onclick=copyReport;
$('lang').onclick=()=>{
  lang=lang==='en'?'zh':'en';
  if (!$('caseHub').hidden) {
    const detail=location.hash.includes('/cases/')?'/'+book.current().id:'';
    history.replaceState(null,'','#'+lang+'/cases'+detail);
    route();
  }
  else openScene(scene,position,capture,aligned,undefined,dual,Interval.range($('intervalPanel')));
};
$('link').onclick=()=>copy(true);
$('shareTrial').onclick=()=>copy(true,true);
$('code').onclick=()=>copy(false);
document.addEventListener('visibilitychange',()=>{if (document.hidden && frame) stop(true);});
document.addEventListener('keydown',e=>{
  if(e.isComposing || e.altKey || e.metaKey || e.shiftKey || document.querySelector('dialog[open]')) return;
  const shortcut=e.ctrlKey && e.key.toLowerCase()==='k';
  if(!shortcut && (e.ctrlKey || e.key!=='/' || e.target.closest('input,textarea,select,[contenteditable]'))) return;
  e.preventDefault();
  if($('caseHub').hidden) {
    rememberView();
    history.pushState(null,'','#'+lang+'/cases');
    route();
  }
  book.focusSearch();
});
window.addEventListener('hashchange',route);
route();
})();

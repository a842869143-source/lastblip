'use strict';
(() => {

// Only these published fictional cases can be opened. No local captures or user-entered codes.
const examples = [
  {
    id: 'switch', code: 'LB1DN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA',
    name: ['Lost focus','游戏切出'],
    headline: ['Which app took focus?','谁切到了前台？'],
    intro: ['Step through four seconds on Windows. Watch the blue track as App B comes forward and App A returns.',
      '回放这四秒，看蓝色轨道上的应用 A 和应用 B 何时切换。'],
    icon: 'M9 4H4v5m11-5h5v5M4 15v5h5m11-5v5h-5M9 12h6m-3-3v6',
    title: ['Focus returned in 420 ms','切窗只持续了 420 毫秒'],
    observation: ['USB A disconnected first. The default audio output changed 360 ms later. App B came forward after the sound meter rose. Those times alone cannot tell you what caused the switch.',
      'USB 设备 A 先断开，360 毫秒后默认音频输出发生变化。随后系统声音电平升高，应用 B 切到前台。仅凭这些时间还无法断定谁触发了切窗。'],
    test: ['Pin the last minute the next time the game blinks. Look for the same foreground app, including when the USB track is quiet.',
      '下次游戏闪动时固定最近一分钟。留意 USB 没有变化时，是否也有同一个应用切到前台。']
  },
  {
    id: 'repeat', code: 'LB23:600.599.601:LB1DN1/-420FAB/0FBA',
    name: ['Compare clips','切窗对照'],
    headline: ['Every ten minutes?','每十分钟闪一次？'],
    intro: ['Line up four focus returns at zero. Choose a row to see when the audio output switched, or open one clip.',
      '四次切窗，音频输出也跟着变了吗？选一行看详情，或切到单段回放。'],
    icon: 'M4 10V8a3 3 0 0 1 3-3h13l-3-3M20 5l-3 3M20 14v2a3 3 0 0 1-3 3H4l3 3M4 19l3-3',
    title: ['Three output changes, four focus returns','四次焦点切回，三次输出变化'],
    observation: ['The output changed before the first two focus returns and after the third. No output change was recorded in the fourth. These four fictional clips are separate examples. A replay code contains only the selected clip and the gaps.',
      '前两次，音频输出在焦点切回前改变，第三次发生在切回之后，第四段未见变化。这里有四段独立的虚构记录。复制的回放码只含选中片段和三次间隔。'],
    test: ['In Repeats, choose quick focus returns. Avoid manual switches around the next ten-minute mark and see which app appears.',
      '打开“重复观察”，选择短暂切窗。快到十分钟时先别主动切换窗口，看看是哪个应用到了前台。']
  },
  {
    id: 'usb', code: 'LB22:692.503:LB1DN0/0K-A/360OAB/1450J-A',
    name: ['Headset cut out','耳机断连'],
    headline: ['Why did audio switch?','怎么突然外放了？'],
    intro: ['Select the USB disconnect, then the output change. How far apart were they?',
      '先点 USB 断开的记录，再点默认输出改变的记录，看看两个时刻相隔多久。'],
    icon: 'M3 14v-2a9 9 0 0 1 18 0v2M3 13h4v8H5a2 2 0 0 1-2-2Zm18 0h-4v8h2a2 2 0 0 0 2-2Z',
    title: ['The output switched 360 ms later','USB 断开 360 毫秒后，默认输出从 A 切到 B'],
    observation: ['USB A reappeared 1.45 seconds after it vanished. A device reset can look like a disconnect. USB and audio outputs use separate aliases.',
      'USB 设备 A 在 1.45 秒后重新出现。设备重置也可能留下这样的记录。USB 和音频输出分别编号，同一个字母不一定代表同一件设备。'],
    test: ['Check the output selected inside the app as well as the Windows default. Compare a second interruption before blaming a cable.',
      '分别查看应用内选择的输出和 Windows 默认输出。再观察一次，确认每次断开时是否都会切换。']
  },
  {
    id: 'sound', code: 'LB23:38.82.144:LB1DN0/0P-A',
    name: ['Mystery sound','莫名提示音'],
    headline: ['What made that sound?','刚才哪里响了一声？'],
    intro: ['Check which playback meter rose and compare the gaps. This demo uses level changes and plays no sound.',
      '看看哪个应用的播放电平升高了，再对照四次记录的间隔。演示只显示电平变化，不会播放声音。'],
    icon: 'M2 10v4m5-9v14m5-17v20m5-15v10m5-7v4',
    title: ['A playback meter rose, with no clear rhythm','四次播放电平升高，间隔并不固定'],
    observation: ['The gaps were 38, 82 and 144 seconds. The last clip shows a rise in App A. A moving meter alone cannot tell you whether a sound was audible.',
      '四次记录分别相隔 38 秒、82 秒和 144 秒。最后一段里，应用 A 的播放电平升高了。单看电平无法判断当时是否能听见声音。'],
    test: ['Compare the named app on your PC with Windows Volume Mixer. Check again during the next chime. This browser demo plays no sound.',
      '在自己的电脑上对照 Windows 音量混合器。下次响铃时，核对是不是同一个应用的电平又升高了。网页演示不会播放声音。']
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
  align:['Compare','对齐对照'], single:['One clip','单段回放'],
  returned:['Focus returned','焦点切回'], routed:['Output changed','输出变化'],
  fiction:['Fictional events · No sensors','虚构示例 · 不读取本机活动'],
  duration:['4-second replay','四秒回放'], eventTitle:['Event log','事件记录'],
  tip:['Select an event to jump to it.','点选事件，跳到对应时刻。'],
  linkText:['Copy link','复制链接'], testTitle:['What to check next','接下来怎么查'],
  desktop:['Windows preview','查看桌面版界面'],
  installTitle:['Catch it on your PC','在自己的电脑上捕捉异常'],
  before:['Unzip LastBlip and start it before the next interruption. Press','提前解压并运行 LastBlip。异常出现后按'],
  after:['to pin the last minute. Windows 10/11 x64, .NET Framework 4.8+. The portable app is unsigned.',
    '固定最近一分钟。支持 Windows 10/11 x64，需要 .NET Framework 4.8 或更高版本。便携程序尚未签名。'],
  release:['Release notes & checksums','版本说明与校验值'], cases:['Four case guides','四个排查案例'],
  offlineTitle:['Have a replay code?','已经有回放码了？'],
  offlineNote:['Download the HTML reader and open it locally. You can try it with the code for this example.',
    '下载 HTML 回放页，在本地浏览器里粘贴回放码。也可以先复制当前示例的回放码试试。'],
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
let rows = [], marks = [];
let capture = 3, aligned = true;
const comparing = () => scene.id === 'repeat';
const currentCode = () => comparing() ? repeated[capture] : scene.code;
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

function labelsAndButtons() {
  const zh = lang === 'zh';
  document.documentElement.lang = zh ? 'zh-CN' : 'en';
  document.title = 'LastBlip · ' + tr(scene.name);
  for (const [key,pair] of Object.entries(labels)) put(key,tr(pair));
  put('lang',zh ? 'English' : '中文');
  $('lang').lang = zh ? 'en' : 'zh-CN';
  $('lang').setAttribute('aria-label',zh ? 'English' : '中文');
  $('github').href = zh ? repo + '/blob/main/README.zh-CN.md' : repo + '#readme';
  const dark = window.matchMedia('(prefers-color-scheme: dark)').matches;
  const preview = scene.id === 'repeat' ? (dark ? 'repeat-night' : 'repeats') : dark ? 'night' : 'demo';
  $('desktop').href = 'images/' + preview + '-' + lang + '.png';
  $('cases').href = repo + (zh ? '/blob/main/docs/cases.zh-CN.md' : '/blob/main/docs/cases.md');
  $('download').setAttribute('aria-label',tr(['Download Windows x64 portable ZIP','下载 Windows x64 便携压缩包']));
  $('scenarios').setAttribute('aria-label',tr(['Choose an example','选择示例']));
  $('player').setAttribute('aria-label',tr(['Interactive timeline','交互式时间线']));
  $('scrub').setAttribute('aria-label',tr(['Time relative to the selected example','相对时间']));
  put('headline',tr(scene.headline));
  put('intro',tr(scene.intro));
  put('finding',tr(scene.title));
  put('observed',tr(scene.observation));
  put('probe',tr(scene.test));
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

function showView(compare) {
  aligned = compare;
  const many = comparing();
  $('singleTitle').hidden = many;
  $('views').hidden = !many;
  $('views').setAttribute('aria-label',tr(['Timeline layout','时间线视图']));
  $('align').setAttribute('aria-pressed',aligned);
  $('single').setAttribute('aria-pressed',!aligned);
  $('comparison').hidden = !many || !aligned;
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
  const count = events.length;
  if (comparing()) {
    put('eventTitle',tr(['Clip '+(capture+1)+' of 4','第 '+(capture+1)+' 段，共 4 段']));
    drawComparison();
  }
  put('count',tr([count + (count === 1 ? ' event' : ' events'),count+' 条']));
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
    row.setAttribute('aria-label',a11y);
    const dot = element('span','glyph');
    dot.append(element('i','blip'));
    row.append(element('span','ms',timeLabel(ev.ms)),dot,element('span','',desc));
    row.onclick = mark.onclick = () => { stop(); seek(ev.ms); };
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
  }
  $('playhead').style.left = percent(position);
  if (comparing()) $('comparison').style.setProperty('--cursor',percent(position));
  $('scrub').style.setProperty('--progress',percent(position));
  $('scrub').value = position;
  $('scrub').setAttribute('aria-valuetext',timeLabel(position));
  put('time',timeLabel(position));
  $('fallback').hidden = true;
}

function stop(resume=false) {
  cancelAnimationFrame(frame); frame=0; paused=resume;
  $('playicon').firstElementChild.setAttribute('d','M7 4 20 12 7 20Z');
  put('playText',tr(resume ? ['Resume','继续'] : ['Play','播放']));
}
function play() {
  if (frame) return stop(true);
  const start = paused && position<2000 ? position : -2000;
  const began = performance.now();
  const reduced = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const playEvents = comparing() && aligned ? repeated.flatMap(code=>unpack(code).events) : events;
  const stops = [-2000,...playEvents.map(ev=>ev.ms),2000];
  $('playicon').firstElementChild.setAttribute('d','M6 5H10V19H6ZM14 5H18V19H14Z');
  put('playText',tr(['Pause','暂停']));
  seek(start);
  const step = now => {
    const next = Math.min(2000, start + now-began);
    const display = reduced ? stops.reduce((at,t)=>t>at && t<=next ? t : at,start) : next;
    if (display !== position) seek(display);
    if (next>=2000) stop();
    else frame=requestAnimationFrame(step);
  };
  frame=requestAnimationFrame(step);
}

function openScene(ex,ms,index=3,compare=true) {
  scene=ex;
  capture=index;
  showView(compare);
  const fixture=unpack(currentCode());
  events=fixture.events;
  selected=null;
  stop();
  labelsAndButtons();
  draw();
  drawGaps(fixture.gaps);
  seek(ms === undefined ? events[fixture.index].ms : ms);
  $('codeFallback').hidden=true;
  put('notice','');
}
function route() {
  const [,locale,id,ms,num,view] = location.hash.match(/^#(en|zh)(?:\/(switch|repeat|usb|sound)(?:\/(-?\d{1,4})(?:\/([1-4])(?:\/(one))?)?)?)?$/) || [];
  lang=locale || language();
  const ex=examples.find(item=>item.id===id && (!num || id==='repeat')) || examples[0];
  openScene(ex,ms!==undefined && Math.abs(+ms)<=2000 ? Number(ms) : undefined,num ? Number(num)-1 : 3,view!=='one');
}

let feedback;
async function copy(link) {
  if (link && frame) stop(true);
  const suffix=comparing() && (capture!==3 || !aligned) ? '/'+(capture+1)+(aligned?'':'/one') : '';
  const url = document.querySelector('meta[property="og:url"]').content+'#'+lang+'/'+scene.id+'/'+position+suffix;
  const text = link ? url : currentCode();
  const id = link ? 'linkText' : 'code';
  clearTimeout(feedback);
  put('linkText',tr(labels.linkText)); put('code',tr(labels.code));
  $('fallback').hidden=true; $('codeFallback').hidden=true;
  try {
    await navigator.clipboard.writeText(text);
    const msg=tr(['Copied','已复制']);
    put(id,msg); put('notice',msg);
    feedback=setTimeout(()=>{put(id,tr(labels[id]));put('notice','');},2100);
  } catch {
    const input = $(link?'address':'copyCode');
    $(link?'fallback':'codeFallback').hidden=false;
    input.value=text; input.focus(); input.select();
  }
}
$('play').onclick=play;
$('scrub').oninput=()=>{stop(true);seek(+$('scrub').value);};
$('align').onclick=()=>showView(true);
$('single').onclick=()=>showView(false);
$('lang').onclick=()=>{lang=lang==='en'?'zh':'en';openScene(scene,position,capture,aligned);};
$('link').onclick=()=>copy(true);
$('code').onclick=()=>copy(false);
document.addEventListener('visibilitychange',()=>{if (document.hidden && frame) stop(true);});
window.addEventListener('hashchange',route);
route();
})();

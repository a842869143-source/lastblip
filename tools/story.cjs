'use strict';
// README artwork for the public example. No rendering of user files.
const fs = require('node:fs');
const path = require('node:path');
const dir = path.join(__dirname,'../docs/images');
const check = process.argv.includes('--check');
function save(name,lines) {
  const p=path.join(dir,name+'.svg');
  const value=lines.join('\n')+'\n';
  if (!check) fs.writeFileSync(p,value);
  else if (fs.readFileSync(p,'utf8').replace(/\r\n/g,'\n')!==value) {
    throw Error(name+' is out of date. Run node tools/story.cjs');
  }
}
const fonts='Segoe UI, Helvetica Neue, Arial, PingFang SC, Microsoft YaHei, sans-serif';
function story(lang,mobile) {
  const zh=lang==='zh';
  const t=(en,cn)=>zh?cn:en;
  const w=mobile?680:1200, h=mobile?632:384;
  const lines=[
    '<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="'+h+'" viewBox="0 0 '+w+' '+h+'" role="img" aria-labelledby="title" font-family="'+fonts+'">',
    '  <title id="title">'+t('4 focus returns. Output changed 720 and 280 ms before, 460 ms after, and once no change was seen.',
      '游戏切回四次。输出两次提前变化，一次晚了 460 毫秒，还有一段未见变化。')+'</title>',
    '  <defs>',
    '    <linearGradient id="bg" x2="1" y2="0.45"><stop stop-color="#0b172c"/><stop offset="1" stop-color="#142d52"/></linearGradient>',
    '    <linearGradient id="time"><stop stop-color="#435c85" stop-opacity="0"/><stop offset=".28" stop-color="#52719e"/><stop offset=".72" stop-color="#52719e"/><stop offset="1" stop-color="#435c85" stop-opacity="0"/></linearGradient>',
    '    <linearGradient id="focus"><stop stop-color="#7db7ff" stop-opacity=".26"/><stop offset="1" stop-color="#7db7ff" stop-opacity=".75"/></linearGradient>',
    '  </defs>',
    '  <rect width="100%" height="100%" rx="24" fill="url(#bg)"/>'
  ];
  const put=(x,y,size,text,color='#f7faff',weight=500,align='start',extra='')=>
    lines.push('  <text x="'+x+'" y="'+y+'" font-size="'+size+'" font-weight="'+weight+'" fill="'+color+'" text-anchor="'+align+'"'+extra+'>'+text+'</text>');
  const rule=(d,color,stroke=1,extra='')=>lines.push('  <path d="'+d+'" stroke="'+color+'" stroke-width="'+stroke+'" fill="none"'+extra+'/>');
  const mint='#78efd6',purple='#d9b9ff',sky='#91c3ff',gray='#c0d1e8';
  const left=mobile?38:54;
  for(let i=0;i<3;i++) rule('M'+left+' '+(47+i*7)+'h'+[22,14,26][i],mint,3,' stroke-linecap="round"');
  put(left+42,61,mobile?22:18,t('FOCUS   /   4 CLIPS','焦点切回   /   4 段对照'),mint,650,'start',' letter-spacing="1.3"');
  if (mobile) {
    put(left,129,zh?41:39,t('Did audio switch every time?','每次切回游戏，输出都换了吗？'),'#f9fbff',700);
    put(left,179,26,t('Output changed in 3 of the 4 clips.','两次在切回前，一次在切回后，一段未见。'),gray);
  } else {
    put(left,135,zh?45:46,t('Did the output','每次切回游戏，'),'#f9fbff',700);
    put(left,191,zh?45:46,t('switch every time?','输出都换了吗？'),'#f9fbff',700);
    put(left,243,zh?21:22,t('Output changed in 3 of the 4 clips.','两次在切回前，一次在切回后，一段未见。'),gray);
    rule('M514 43V341','#364d70');
  }
  const y0=mobile?240:63,center=mobile?295:810,dx=mobile?191:179;
  const x1=center-dx,x2=center+dx,right=w-(mobile?36:48);
  const top=y0+22;
  const row=mobile?64:57;
  for(let i=-2;i<=2;i++) {
    const x=center+i*dx/2;
    rule('M'+x+' '+top+'v'+(row*4),i?'#486080':mint,i?1:2,i?' stroke-dasharray="3 6"':'');
  }
  put(x1,y0,20,'−1 s',gray,500,'middle');
  put(center,y0,21,t('Focus returns','切回游戏'),mint,650,'middle');
  put(x2,y0,20,'+1 s',gray,500,'middle');
  put(right,y0,21,t('Output','输出变化'),purple,600,'end');
  lines.push('  <path d="M'+(center-8)+' '+(top-9)+'h16l-8 9z" fill="'+mint+'"/>');
  const clips=[[-380,-720],[-510,-280],[-340,460],[-420,null]];
  for (const [i,[away,change]] of clips.entries()) {
    const y=top+Math.round(row*(i+.5)), from=center+Math.round(away*dx/1000);
    if(i===2) lines.push('  <rect x="'+(x1-78)+'" y="'+(y-25)+'" width="'+(right-x1+96)+'" height="50" rx="10" fill="#4882da" fill-opacity=".18" stroke="#4c74ad"/>');
    put(x1-29,y+8,22,'0'+(i+1),i===2?'white':gray,600,'end');
    rule('M'+(x1-10)+' '+y+'H'+(x2+13),'url(#time)',2);
    lines.push('  <rect x="'+from+'" y="'+(y-6)+'" width="'+(center-from)+'" height="12" rx="3" fill="url(#focus)"/>');
    rule('M'+from+' '+(y-8)+'v16',sky,2);
    if (change!==null) {
      const x=center+Math.round(change*dx/1000);
      rule('M'+center+' '+y+'H'+x,purple,2);
      if (i===2) lines.push('  <circle cx="'+x+'" cy="'+y+'" r="17" fill="#bf94ff" fill-opacity=".14" stroke="#d2b1ff" stroke-width="1.5"/>');
      lines.push('  <path d="M'+x+' '+(y-12)+'l12 12-12 12-12-12z" fill="'+purple+'" stroke="#142747" stroke-width="2.5"/>');
    }
    lines.push('  <rect x="'+(center-9)+'" y="'+(y-9)+'" width="18" height="18" rx="4" fill="'+sky+'" stroke="#112545" stroke-width="3"/>');
    put(right,y+8,mobile?24:22,change===null?t('None seen','未见'):(change<0?'−':'+')+Math.abs(change)+' ms',change===null?gray:purple,600,'end',' font-variant-numeric="tabular-nums"');
  }
  const y=mobile?588:322;
  put(left,y,mobile?27:22,t('Explore the four clips','打开整组对照'),mint,650);
  const ax=left+(mobile?(zh?188:286):(zh?153:236));
  rule('M'+ax+' '+(y-8)+'h27m-10-10 10 10-10 10',mint,2.6,' stroke-linecap="round" stroke-linejoin="round"');
  lines.push('</svg>');
  save('align-'+(mobile?'mobile-':'')+lang,lines);
}
function handoff(lang) {
  const t=(en,cn)=>lang==='zh'?cn:en;
  const title=t('Share just the focus changes','只分享焦点变化');
  const lines=[
    '<svg xmlns="http://www.w3.org/2000/svg" width="680" height="496" viewBox="0 0 680 496" role="img" aria-labelledby="title" font-family="'+fonts+'">',
    '  <title id="title">'+title+' · 2 / 5</title>',
    '  <rect width="680" height="496" rx="24" fill="#101f38"/>',
    '  <text x="38" y="60" font-size="25" font-weight="600" fill="#81ead5">'+t('SHARE PREVIEW','分享前预览')+'</text>',
    '  <text x="640" y="60" text-anchor="end" font-size="26" font-weight="600" fill="#c2d9fb">'+t('2 of 5 events','2 / 5 条事件')+'</text>',
    '  <text x="36" y="126" font-size="40" font-weight="700" fill="white">'+title+'</text>'
  ];
  t(['Focus','Sound','Output','USB'],['焦点','声音','输出','USB']).forEach((name,i)=>{
    const x=[40,198,365,545][i];
    lines.push('  <rect x="'+x+'" y="163" width="28" height="28" rx="6" fill="'+(i?'none':'#7cb8ff')+'" stroke="'+(i?'#8aa0bd':'#7cb8ff')+'" stroke-width="2.5"/>');
    lines.push('  <text x="'+(x+42)+'" y="186" font-size="25" font-weight="550" fill="'+(i?'#bdcce3':'#a6d4ff')+'">'+name+'</text>');
  });
  lines.push('  <path d="M46 177l6 6 11-13" stroke="#102041" stroke-linecap="round" stroke-linejoin="round" stroke-width="4" fill="none"/>');
  [0,1].forEach(i=>{
    const y=270+i*70;
    lines.push('  <rect x="32" y="'+(y-43)+'" width="616" height="64" rx="12" fill="'+(i?'#203f6c':'#182e50')+'"/>');
    lines.push('  <text x="60" y="'+y+'" font-size="28" font-weight="600" fill="#a6d4ff">'+(i?'0':'−420')+' ms</text>');
    lines.push('  <text x="262" y="'+y+'" font-size="28" font-weight="600" fill="#f5f9ff">'+(i?t('App B → App A','应用 B → 应用 A'):t('App A → App B','应用 A → 应用 B'))+'</text>');
  });
  lines.push('  <text x="40" y="413" font-size="23" fill="#c2d2e6">'+t('Fictional excerpt · Names replaced','示例节选 · 名称已替换')+'</text>');
  lines.push('  <text x="40" y="460" font-size="31" font-family="Consolas, monospace" fill="#80efd8">LB1DT1/-420FAB/0FBA</text>');
  lines.push('</svg>');
  save('share-mobile-'+lang,lines);
}
for (const lang of ['en','zh']) {
  handoff(lang);
  const label=lang==='zh'?'试用整组对照':'Try a replay';
  const x=lang==='zh'?31:35;
  save('try-group-'+lang,[
    '<svg xmlns="http://www.w3.org/2000/svg" width="202" height="50" viewBox="0 0 202 50" role="img" aria-label="'+label+'">',
    '  <rect x="3" y="1" width="196" height="46" rx="10" fill="#214fdb" stroke="#416ae3"/>',
    '  <path transform="translate('+x+' 24)" d="M0-8Q0-11 3-9L16-1Q18 0 16 2L3 10Q0 11 0 8Z" fill="#fff"/>',
    '  <text x="115" y="29.5" fill="white" font-size="16" font-weight="600" text-anchor="middle" font-family="'+fonts+'">'+label+'</text>',
    '</svg>'
  ]);
  for (const mobile of [false,true]) story(lang,mobile);
}

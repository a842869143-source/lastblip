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

// The first row of the sample is at −1320 ms and the game returns at zero.
// Distances, the two bounds and the four symbols come from that same sample.
function measurement(lang,mobile) {
  const zh=lang==='zh',t=(a,b)=>zh?b:a;
  const width=mobile?680:1200, height=mobile?718:398;
  const first=mobile?155:638,last=mobile?622:1143;
  const at=ms=>+(first+(last-first)*ms/1320).toFixed(2);
  const top=mobile?302:78, gap=mobile?60:62, left=mobile?36:53;
  const fg='#f8fbff',muted='#c4d4ef',mint='#83f1dd';
  const lines=[
    '<svg xmlns="http://www.w3.org/2000/svg" width="'+width+'" height="'+height+'" viewBox="0 0 '+width+' '+height+'" role="img" aria-labelledby="title" font-family="'+fonts+'">',
    '  <title id="title">'+t('USB disconnected 1320 ms before the game regained focus. The focus switch lasted 420 ms.',
      '游戏切回前 1320 毫秒，USB 已断开。焦点离开了 420 毫秒。')+'</title>',
    '  <defs><linearGradient id="ink" x2="1" y2=".38"><stop stop-color="#0c192f"/><stop offset="1" stop-color="#132d51"/></linearGradient></defs>',
    '  <rect width="100%" height="100%" rx="24" fill="url(#ink)"/>'
  ];
  const put=(x,y,size,label,color=fg,weight=500,anchor='start')=>lines.push(
    '  <text x="'+x+'" y="'+y+'" fill="'+color+'" font-size="'+size+'" font-weight="'+weight+'" text-anchor="'+anchor+'">'+label+'</text>');
  const line=(x,y,xx,yy,color,weight=2,dash='')=>lines.push(
    '  <path d="M'+x+' '+y+'L'+xx+' '+yy+'" fill="none" stroke="'+color+'" stroke-width="'+weight+'"'+(dash?' stroke-dasharray="'+dash+'"':'')+'/>');
  const title=t(['When did the','headset drop?'],['先断连，','还是先切窗？']);
  const body=t(['The game lost focus for 420 ms.','USB dropped 900 ms earlier.'],
    ['游戏失去焦点 420 毫秒。','耳机在切出前 900 毫秒就已断开。']);
  if(mobile) {
    put(left,69,zh?42:36,t('When did the headset drop?','先断连，还是先切窗？'),fg,700);
    put(left,126,27,body[0],muted);
    put(left,167,27,body[1],muted);
    line(36,207,644,207,'#294462');
  } else {
    put(left,96,zh?47:42,title[0],fg,700);
    put(left,155,zh?47:42,title[1],fg,700);
    put(left,225,23,body[0],muted);
    put(left,262,23,body[1],muted);
    line(487,47,487,351,'#274567');
  }
  const by=top-17,mid=(first+last)/2;
  line(first,by,mid-90,by,mint); line(mid+90,by,last,by,mint);
  for (const x of [first,last]) {
    line(x,by-9,x,by+9,mint,3);
    line(x,by+13,x,top+4*gap+21,'#689db8',1.5,'4 6');
  }
  put(mid,by+9,29,'1320 ms',mint,700,'middle');
  const labels=t(['USB','Output','Sound','Focus'],['USB','输出','声音','焦点']);
  const names=t(['Disconnected','Changed','Level rose','420 ms'],['已断开','切换输出','电平升高','420 ms']);
  const hues=['#ffbd7a','#d3b4ff','#64e1ce','#84baff'];
  for(let i=0;i<4;i++) {
    const y=top+gap*(i+1),x=at([0,360,580,900][i]),tone=hues[i];
    put(mobile?36:521,y+8,mobile?25:22,labels[i],muted,550);
    line(first,y,last,y,'#3c5779',1.5);
    for(let v=1;v<22;v++)line(at(v*60),y-4,at(v*60),y+4,'#3c5779',1.2);
    if(i===3) {
      lines.push('  <rect x="'+x+'" y="'+(y-20)+'" width="'+(last-x)+'" height="40" rx="7" fill="#214876"/>');
      for (const pos of [x,last]) lines.push('  <rect x="'+(pos-9)+'" y="'+(y-9)+'" width="18" height="18" rx="4" fill="'+tone+'"/>');
      put((last+x)/2,y+8,23,names[i],fg,650,'middle');
    } else {
      const mark=i===0?'M0-12 12 10H-12Z':i===1?'M0-12 12 0 0 12-12 0Z':'M10 0A10 10 0 1 1-10 0A10 10 0 1 1 10 0Z';
      lines.push('  <path d="'+mark+'" transform="translate('+x+' '+y+')" fill="'+tone+'"/>');
      lines.push('  <rect x="'+(x+17)+'" y="'+(y-19)+'" width="'+(zh?125:157)+'" height="38" rx="6" fill="#112644"/>');
      put(x+25,y+8,mobile?24:22,names[i],tone,550);
    }
    if(i!==3) line(x,y+16,at([360,580,900][i]),y+gap-16,'#7fa0bf',1.8,'4 7');
  }
  const link=t('Measure two events','换两个事件量一量');
  const y=mobile?666:341, size=mobile?29:23;
  put(left,y,size,link,mint,650);
  const arrow=left+Math.round(size*(zh?8.8:10.5));
  lines.push('  <path d="M'+arrow+' '+(y-8)+'h34m-11-11 11 11-11 11" fill="none" stroke="'+mint+'" stroke-linecap="round" stroke-linejoin="round" stroke-width="3"/>');
  lines.push('</svg>');
  save('measure-'+(mobile?'mobile-':'')+lang,lines);
}
function measureButton(lang) {
  const label=lang==='zh'?'试用间隔测量':'Try the timeline';
  save('try-measure-'+lang,[
    '<svg xmlns="http://www.w3.org/2000/svg" width="202" height="50" viewBox="0 0 202 50" role="img" aria-label="'+label+'">',
    '  <rect x="3" y="1" width="196" height="46" rx="10" fill="#214fdb" stroke="#416ae3"/>',
    '  <path transform="translate('+(lang==='zh'?30:22)+' 24)" d="M0-8V8 M20-8V8 M0 0H20 M5-5 0 0 5 5 M15-5 20 0 15 5" stroke="white" stroke-linecap="round" stroke-linejoin="round" stroke-width="1.8" fill="none"/>',
    '  <text x="117" y="29.5" fill="white" font-size="16" font-weight="600" text-anchor="middle" font-family="'+fonts+'">'+label+'</text>',
    '</svg>'
  ]);
}
for (const lang of ['en','zh']) {
  measureButton(lang);
  for (const mobile of [false,true]) measurement(lang,mobile);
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

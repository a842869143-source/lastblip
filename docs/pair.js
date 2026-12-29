// Shared by the fictional web demo and the standalone HTML reader. Match
// ClipPair and PairWords in the Windows app, including earlier-wins ties.
'use strict';
function compareClips(a, b, trigger, lane) {
  if (!a || !b || a.demo !== b.demo || a.rhythm || b.rhythm ||
      !Number.isInteger(lane) || lane < 0 || lane > 3) return null;
  function inspect(slice) {
    const {events,index} = slice, center = events[index];
    const trip = trigger === 'R' ? tripAt(events,center) : null;
    if (trigger === 'R' ? trip?.[1] !== center :
        trigger === 'D' ? center.type !== 'F' || center.a === '-' :
        !['O','K','P'].includes(trigger) || center.type !== trigger) return null;
    const offsets = Array(4).fill(null);
    for (const e of events) {
      if (e === center || e === trip?.[0]) continue;
      if (offsets[e.lane] === null || Math.abs(e.ms) < Math.abs(offsets[e.lane]))
        offsets[e.lane] = e.ms;
    }
    return {slice,center,offsets,away:trip ? -trip[0].ms : null};
  }
  const left=inspect(a), right=inspect(b);
  return left && right ? {left,right,trigger,lane,demo:a.demo,partial:a.trimmed || b.trimmed} : null;
}
function pairSummary(pair, zh) {
  const {left,right,trigger,lane}=pair, t=(en,cn)=>zh?cn:en;
  const a=left.offsets[lane], b=right.offsets[lane], d=b-a;
  const signed=n=>(n>0?'+':'')+n+' ms';
  const names=t(['Focus','Sound','Output','USB'],['焦点','声音','输出','USB']);
  const anchor=({R:t('Focus return','焦点切回'),D:t('Focus left','焦点切出'),P:t('Level rise','电平升高'),
    K:t('USB disconnect','USB 断开'),O:t('Output switch','音频输出切换')})[trigger];
  const item=(lane===left.center.lane?t('extra ','额外的'):'')+
    t(['focus switch','level rise','output change','USB event'],['焦点变化','电平升高','输出切换','USB 变化'])[lane];
  let headline;
  if (a!==null && b!==null)
    headline=d===0 ? t('Same '+item+' offset in both clips','两段的'+item+'出现在相同偏移处') :
      t('B’s '+item+' is '+Math.abs(d)+' ms '+(d>0?'later':'earlier'),
        'B 的'+item+'比 A '+(d>0?'晚 ':'早 ')+Math.abs(d)+' 毫秒');
  else if ((a===null && left.slice.trimmed) || (b===null && right.slice.trimmed))
    headline=t('Incomplete evidence for this track','这条轨道的记录不足，无法判断');
  else if (a===null && b===null) headline=t('No '+item+' seen in either clip','两段均未见'+item);
  else {
    const who=a!==null?'A':'B';
    headline=t('Only '+who+' shows '+(/^[eo]/.test(item)?'an ':'a ')+item,'仅 '+who+' 记录到'+item);
  }
  const diff=right.away-left.away;
  const basis='0 ms = '+anchor+(trigger!=='R' ? t('   ·   Nearest extra event per track','   ·   每条轨道取最近的额外变化') :
    t('   ·   Time away    A ','   ·   切出时长    A ')+left.away+' ms    B '+right.away+' ms    ('+
    (!diff?t('same','相同'):'B − A   '+signed(diff))+')');
  const scope=(pair.partial?t('Partial record. ','记录不完整。'):'')+
    t('Aliases reset for each clip. Timing alone cannot establish cause.','两段分别编号，同名代号不代表同一对象。时间接近不能证明因果。');
  const times=[left,right].map(side=>side.offsets.map(offset=>offset!==null?signed(offset):
    side.slice.trimmed?t('Unknown','未知'):t('None seen','未见')));
  return {headline,basis,scope,times,names,anchor};
}
function pairMarkdown(pair,code,zh) {
  const {headline,basis,scope,times,names}=pairSummary(pair,zh);
  const t=(en,cn)=>zh?cn:en;
  const rows=names.map((name,i)=>{
    const hi=pair.lane===i?'**':'';
    return '| '+hi+name+hi+' | '+times[0][i]+' | '+times[1][i]+' |';
  });
  return ['**LastBlip A/B'+(pair.demo?t(' · Demo',' · 演示'):'')+'**  ',headline+'  ',basis,'',
    t('| Nearest extra event | A | B |','| 最近的额外变化 | A | B |'),'| --- | ---: | ---: |',...rows,'',scope,
    t('Open in LastBlip 0.6+ or its [offline reader](https://github.com/a842869143-source/lastblip/releases/latest).','用 LastBlip 0.6+ 或配套的[离线回放页](https://github.com/a842869143-source/lastblip/releases/latest)打开。'),'',code].join('\n');
}

// Common ruler. A and B always keep their own zero, even if the event
// inspector below is measuring offsets from a different selected event.
function drawPairChart(container,pair,zh) {
  const {headline,basis,times,names}=pairSummary(pair,zh);
  const node=(tag,cls,text='')=>{
    const el=document.createElement(tag);
    el.className=cls;
    el.textContent=text;
    return el;
  };
  const {left,right,lane}=pair;
  const chart=node('div','ab-chart');
  chart.dataset.lane=lane;
  chart.dataset.trigger=left.center.lane;
  const scale=node('div','ab-scale'), head=node('div','ab-line ab-head');
  for(let i=-2;i<=2;i++) {
    const tick=node('span','ab-tick',i===0?'0 ms':(i<0?'−':'+')+Math.abs(i)+' s');
    tick.style.left=(i+2)*25+'%';
    scale.append(tick);
  }
  head.append(node('span','',zh?'片段':'Clip'),scale,node('span','ab-track',names[lane]));
  chart.append(head);
  [left,right].forEach((side,i)=>{
    const line=node('div','ab-line');
    const rail=node('span','ab-rail'), offset=side.offsets[lane];
    rail.setAttribute('aria-hidden','true');
    if (side.away!==null) {
      const band=node('i','ab-away');
      band.style.width=side.away/40+'%';
      rail.append(band);
    }
    rail.append(node('i','ab-anchor'));
    if (offset!==null) {
      const connector=node('i','ab-distance');
      connector.style.left=50+Math.min(offset,0)/40+'%';
      connector.style.width=Math.abs(offset)/40+'%';
      const mark=node('i','ab-mark'+(Math.abs(offset)<280?' ab-lift':''));
      mark.style.left=50+offset/40+'%';
      rail.append(connector,mark);
    }
    const name=node('strong','ab-side','AB'[i]+(side.slice.trimmed?'*':''));
    line.append(name,rail,node('strong',offset===null?'ab-none':'ab-value',times[i][lane].replace('-','−')));
    chart.append(line);
  });
  const title=node('h2','ab-headline',headline);
  const sub=node('p','ab-basis',basis);
  container.replaceChildren(title,sub,chart);
}

// Shared with the offline reader. Only parsed slices or first-party fixtures
// enter the writer. The input field, filenames and page location never do.
'use strict';
const ReplayTools = (() => {
  const signed=n=>(n>0?'+':'')+n+' ms';
  const names=zh=>zh?['焦点','声音','输出','USB']:['Focus','Sound','Output','USB'];

  function actor(e, alias, zh) {
    if (alias==='-') return zh?'无输出设备':'No output';
    if (alias==='S') return zh?'系统声音':'System sounds';
    if (alias==='X') return zh?'共享会话':'Shared session';
    return (e.lane===3?'USB':e.lane===2?(zh?'输出':'Output'):(zh?'应用':'App'))+' '+alias;
  }
  function flow(e, zh) {
    const to=actor(e,e.b,zh);
    if (e.type==='K') return to+(zh?' 已断开':' disconnected');
    if (e.type==='J') return to+(zh?' 已连接':' connected');
    if (e.type==='P') return to+(zh?' · 电平升高':' · level rose');
    if (e.type==='F' && e.a==='-') return to+(zh?' 位于前台':' in front');
    return actor(e,e.a,zh)+' → '+to;
  }
  function codeFor(slice, gaps=true) {
    const {events,index,demo,trimmed,rhythm}=slice;
    const prefix=gaps && rhythm ? 'LB2'+rhythm.example+':'+rhythm.gaps.join('.')+':' : '';
    const header='LB1'+(demo?'D':'R')+(trimmed?'T':'N')+index;
    return prefix+[header,...events.map(e=>String(e.ms)+e.type+e.a+e.b)].join('/');
  }
  function forPair(pair) {
    return 'LB3'+pair.trigger+'FSOU'[pair.lane]+':'+codeFor(pair.left.slice,false)+':'+codeFor(pair.right.slice,false);
  }
  // Match ReplayFiles.Restrict. Only entire tracks can be hidden. Removing
  // a single focus edge could otherwise create an apparent return trip.
  function restrict(slice,mask,gaps=true) {
    const center=slice.events[slice.index];
    mask|=1<<center.lane;
    const kept=slice.events.filter(e=>mask & (1<<e.lane));
    const rhythm=gaps?slice.rhythm:null;
    if (kept.length===slice.events.length) return {...slice,rhythm};
    const apps=new Map(),outputs=new Map(),devices=new Map();
    const events=kept.map(e=>{
      const aliases=e.lane===3?devices:e.lane===2?outputs:apps;
      const rename=id=>{
        if (id==='-' || id==='S' || id==='X') return id;
        if (!aliases.has(id)) aliases.set(id,String.fromCharCode(65+aliases.size));
        return aliases.get(id);
      };
      return {...e,a:rename(e.a),b:rename(e.b)};
    });
    return {events,index:kept.indexOf(center),trimmed:true,demo:slice.demo,rhythm};
  }
  // Inspecting a row or measuring relative offsets is a view operation.
  // Reports use the recorded anchor even if several events share zero.
  function report(slice, zh, gaps=true) {
    const {events,index,demo,trimmed,rhythm}=slice;
    const t=(en,cn)=>zh?cn:en;
    const brief=automaticBrief(events,index,zh,trimmed);
    const lanes=names(zh);
    const lines=[
      '## LastBlip'+(demo?t(' · Demo',' · 演示'):'')+' · '+brief.title,
      '',brief.observation,'',t('**Next check** ','**下一步排查** ')+brief.check,'',brief.limit,''
    ];
    if (gaps && rhythm) {
      const n=rhythm.example+1, total=rhythm.gaps.length+1;
      lines.push(t('Clip '+n+' of '+total+'. Gaps in seconds','第 '+n+' 段，共 '+total+' 段。捕获间隔（秒）')+
        ' · '+rhythm.gaps.join(' / '),'');
    }
    lines.push(t('| Time | Track | Event |','| 时间 | 轨道 | 事件 |'),'| ---: | --- | --- |');
    events.forEach((e,i)=>{
      const hi=i===index?'**':'';
      lines.push('| '+hi+signed(e.ms)+hi+' | '+lanes[e.lane]+' | '+flow(e,zh)+' |');
    });
    lines.push('',t('Names replaced. Timing alone cannot establish cause.','名称已替换。时间接近不能证明因果。'),
      '',codeFor(slice,gaps));
    return lines.join('\n');
  }

  const paths={
    prev:'M15 5l-7 7 7 7',next:'M9 5l7 7-7 7',close:'M6 6l12 12M6 18 18 6',
    save:'M12 3v12m-5-5 5 5 5-5M4 16v3a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-3',
    copy:'M7 7V4a1 1 0 0 1 1-1h12a1 1 0 0 1 1 1v12a1 1 0 0 1-1 1h-3M4 7h12a1 1 0 0 1 1 1v12a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1V8a1 1 0 0 1 1-1Z',
    open:'M3 18V6a2 2 0 0 1 2-2h4l3 3h7a2 2 0 0 1 2 2v2M3 19l3-8h16l-3 8a1 1 0 0 1-1 1H4Z',
    swap:'M3 7h18l-4-4M21 17H3l4 4'
  };
  function icon(name) {
    const ns='http://www.w3.org/2000/svg';
    const svg=document.createElementNS(ns,'svg'), path=document.createElementNS(ns,'path');
    svg.setAttribute('class','ho-icon');
    svg.setAttribute('viewBox','0 0 24 24');
    svg.setAttribute('aria-hidden','true');
    path.setAttribute('d',paths[name]);svg.append(path);
    return svg;
  }
  function node(tag, id, text) {
    const el=document.createElement(tag);
    if (id) el.id=id;
    if (tag==='button') el.type='button';
    if (text) el.textContent=text;
    return el;
  }
  function tool(id, name) {
    const button=node('button',id);
    button.append(icon(name));
    return button;
  }
  function nameTool(button,label) {
    button.setAttribute('aria-label',label);button.title=label;
  }

  // Keep timeline marks and the chronological event list in lockstep.
  // Scope shortcuts to those controls, so sliders and text fields keep
  // their native behavior. Equal timestamps are resolved by row index.
  function pager(count, rows, plot, choose) {
    const holder=node('div','eventNav'), prev=tool('prevEvent','prev'), next=tool('nextEvent','next');
    const live=node('span','eventNotice');
    holder.setAttribute('role','group');
    live.setAttribute('role','status');
    const hint=node('span','eventKeys');
    if (!rows.hasAttribute('aria-describedby')) {
      rows.setAttribute('aria-describedby',hint.id);
      rows.before(hint);
    }
    count.replaceWith(holder);
    holder.append(prev,count,next,live);
    let current=-1, size=0, locale;
    function go(index,origin) {
      if (index<0 || index>=size) return;
      choose(index);
      if (origin) {
        const target=origin.querySelector('[data-event="'+index+'"]');
        target?.focus({preventScroll:true});
        target?.scrollIntoView({block:'nearest',inline:'nearest'});
      } else {
        const row=rows.children[index];
        if (size===1) row.focus({preventScroll:true});
        live.textContent=row.getAttribute('aria-label') || row.innerText;
      }
    }
    for (const group of [rows,plot]) {
      group.addEventListener('keydown',event=>{
        if (event.altKey || event.ctrlKey || event.metaKey || event.shiftKey || event.isComposing) return;
        const mark=event.target.closest('button[data-event]');
        if (!mark) return;
        const i=Number(mark.dataset.event);
        const index=({ArrowLeft:i-1,ArrowUp:i-1,ArrowRight:i+1,ArrowDown:i+1,Home:0,End:size-1})[event.key];
        if (!Number.isInteger(index)) return;
        event.preventDefault();
        go(index,group);
      });
    }
    prev.onclick=()=>go(current-1);
    next.onclick=()=>go(current+1);
    return (index,n,zh)=>{
      current=index;size=n;
      live.textContent='';
      if (locale!==zh) {
        locale=zh;
        hint.textContent=zh?'聚焦事件后按方向键切换，Home 和 End 跳到首尾。':
          'Use the arrow keys on an event, or Home and End to jump to either end.';
        rows.setAttribute('role','group');rows.setAttribute('aria-label',zh?'事件记录':'Event log');
        holder.setAttribute('aria-label',zh?'选择事件':'Choose an event');
        nameTool(prev,zh?'上一条事件':'Previous event');
        nameTool(next,zh?'下一条事件':'Next event');
        for (const button of [prev,next]) button.setAttribute('aria-controls',rows.id);
      }
      count.textContent=n===1 && index>=0?(zh?'1 条':'1 event'):(index<0?'—':index+1)+' / '+n;
      count.title=index<0?(zh?'首条记录之前':'Before the first event'):
        zh?'第 '+(index+1)+' 条，共 '+n+' 条':'Event '+(index+1)+' of '+n;
      for (const button of [prev,next]) button.hidden=!n || (n===1 && index>=0);
      prev.setAttribute('aria-disabled',index<1);
      next.setAttribute('aria-disabled',index>=n-1);
    };
  }

  function preview(trigger, slice, pair, zh) {
    const t=(en,cn)=>zh?cn:en;
    const dialog=node('dialog','replayExport');
    const title=node('h2','replayTitle',pair?t('Save A/B comparison','保存两段对照'):t('Save replay','保存回放'));
    dialog.setAttribute('aria-labelledby',title.id);
    const close=tool('closeExport','close');
    nameTool(close,t('Close preview','关闭预览'));
    close.onclick=()=>dialog.close();
    const scope=node('p','exportScope',(pair?pair.demo:slice.demo)?t('Fictional sample. ','虚构示例。'):
      t('Names are masked. Check the events and times before sharing. ','名称已替换。分享前请核对事件和时间。'));
    const lanes=names(zh), anchor=slice.events[slice.index].lane;
    const tracks=node('div','exportTracks');
    tracks.setAttribute('role','group');
    tracks.setAttribute('aria-label',t('Tracks to include','保留的轨道'));
    let mask=15;
    if (!pair) lanes.forEach((label,lane)=>{
      if (!slice.events.some(e=>e.lane===lane)) return;
      const item=node('label'),box=node('input');
      box.type='checkbox';box.checked=true;box.disabled=lane===anchor;
      box.dataset.lane=lane;
      box.onchange=()=>{
        mask=box.checked?mask | (1<<lane):mask & ~(1<<lane);
        refresh(txt.getAttribute('aria-pressed')==='true');
      };
      item.append(box,label);tracks.append(item);
    });
    const canFilter=tracks.childElementCount>1;
    scope.textContent+=pair?t('Includes both clips on all tracks, without gaps.','包含两段的所有轨道，不含捕获间隔。'):
      canFilter?t('Choose tracks to keep. '+lanes[anchor]+' stays on to preserve 0 ms.',
        '选择要保留的轨道。原始零点位于'+lanes[anchor]+'轨道，始终保留。'):
      t('Includes one clip at the original zero.','保留一段和原始零点。');
    dialog.setAttribute('aria-describedby',scope.id);
    const modes=node('div','replayModes'), md=node('button','reportMode',t('Report .md','报告 .md')),
      txt=node('button','codeMode',t('Code only .txt','纯码 .txt'));
    modes.setAttribute('role','group');
    modes.setAttribute('aria-label',t('File format','文件格式'));
    modes.append(md,txt);
    const option=node('label','exportGaps'), include=node('input','includeGaps');
    include.type='checkbox';include.checked=true;
    option.append(include,t('Include gaps','附上捕获间隔'));
    const controls=node('div','replaySettings');controls.append(modes);
    if (!pair && slice.rhythm) controls.append(option);
    const content=node('pre','filePreview');
    content.tabIndex=0;
    content.setAttribute('role','region');
    content.setAttribute('aria-label',t('File contents','文件内容'));
    const status=node('p','exportStatus');status.setAttribute('role','status');
    const buttons=node('div','exportActions');
    const copy=tool('copyReplay','copy'),save=tool('downloadReplay','save');
    copy.append(t('Copy','复制'));
    const extension=node('span');
    save.append(extension);
    const refresh=codeOnly=>{
      md.setAttribute('aria-pressed',!codeOnly);
      txt.setAttribute('aria-pressed',codeOnly);
      const view=pair?null:restrict(slice,mask,include.checked);
      const code=pair?forPair(pair):codeFor(view);
      content.textContent=codeOnly?code:pair?pairMarkdown(pair,code,zh):report(view,zh);
      const suffix=codeOnly?'.txt':'.md';
      save.dataset.file='LastBlip-'+code.slice(0,3)+((pair?pair.demo:slice.demo)?'-demo':'')+suffix;
      extension.textContent=t('Save ','保存 ')+suffix;
      content.scrollTop=0;
      status.textContent=!pair && view.events.length<slice.events.length ?
        t('Partial clip with '+view.events.length+' of '+slice.events.length+' events. Aliases reassigned.',
          '已节选 '+view.events.length+' / '+slice.events.length+' 条事件，代号已重新分配。'):'';
    };
    md.onclick=()=>refresh(false);txt.onclick=()=>refresh(true);
    include.onchange=()=>refresh(txt.getAttribute('aria-pressed')==='true');
    refresh(false);
    function selectPreview() {
      content.focus();
      window.getSelection()?.selectAllChildren(content);
    }
    content.onkeydown=e=>{
      if ((e.ctrlKey || e.metaKey) && !e.altKey && e.key.toLowerCase()==='a') {
        e.preventDefault();selectPreview();
      }
    };
    function fallback() {
      selectPreview();
      status.textContent=t('Copy the highlighted text manually.','请手动复制已选中的文字。');
    }
    copy.onclick=async()=>{
      const value=content.textContent;
      try {
        await navigator.clipboard.writeText(value);
        if (dialog.open && content.textContent===value) status.textContent=t('Copied','已复制');
      } catch {
        if (dialog.open && content.textContent===value) fallback();
      }
    };
    save.onclick=()=>{
      try {
        const a=node('a');
        if (!('download' in a)) return fallback();
        a.download=save.dataset.file;
        const url=URL.createObjectURL(new Blob([content.textContent],{type:'text/plain;charset=utf-8'}));
        setTimeout(()=>URL.revokeObjectURL(url),30000);
        a.href=url;a.click();
        status.textContent=t('Download requested','已请求下载')+' · '+a.download;
      } catch { fallback(); }
    };
    buttons.append(copy,save);
    dialog.append(title,close,scope,controls);
    if (canFilter) dialog.append(tracks);
    dialog.append(content,status,buttons);
    dialog.addEventListener('close',()=>{
      dialog.remove();
      if (trigger.isConnected) trigger.focus({preventScroll:true});
    });
    document.body.append(dialog);
    dialog.showModal();
    md.focus({preventScroll:true});
  }
  return {actor,flow,codeFor,forPair,restrict,report,preview,pager,icon};
})();

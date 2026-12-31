'use strict';
// Offline only. A set exists in memory, never on the wire. The public
// demo has no file reader, parser or report import controls.
const ReportSet = (() => {
  function looksLikeSet(raw) {
    if (typeof raw !== 'string' || raw.length>2048) return false;
    const lines=raw.trim().split('\n');
    return lines.length>=3 && (lines[0].startsWith('LB') ||
      lines.slice(0,-1).some(s=>/^LB[123]/.test(s.trim())));
  }

  function problem(slice,first) {
    if (!slice) return {error:'single'};
    const trigger=inferTrigger(slice);
    if (!['R','D','O','K','P'].includes(trigger)) return {error:'unsupported'};
    if (first && slice.demo!==first.demo) return {error:'source'};
    if (first && trigger!==inferTrigger(first)) return {error:'trigger',expected:inferTrigger(first)};
    return null;
  }
  function scan(raw) {
    if (!looksLikeSet(raw)) return {error:'code'};
    const lines=raw.trim().split('\n');
    if (lines.length>8) return {error:'many'};
    const clips=[];
    for (const line of lines) {
      const s=line.length>256 ? null : parseSlice(line);
      const issue=problem(s,clips[0]);
      if (issue) return {...issue,number:clips.length+1};
      clips.push(s);
    }
    return {clips};
  }
  function triggerLabel(trigger,zh) {
    return ({R:['focus return','焦点切回'],D:['switch away','切走'],O:['output switch','输出切换'],
      K:['disconnect','设备断开'],P:['meter rise','电平升高']})[trigger][+zh];
  }
  function errorText(issue,zh,files) {
    const t=(en,cn)=>zh?cn:en;
    if (issue.error==='many') return t('Compare up to 8 single clips at a time.','每次最多对照 8 份单段报告。');
    const prefix=t('Clip '+issue.number+' · ','第 '+issue.number+' 段 · ');
    if (issue.error==='source') return prefix+t('Keep demo and shared clips separate.','演示与实际记录不能混用。');
    if (issue.error==='unsupported') return prefix+t('Open this clip on its own. Its trigger does not support comparison.',
      '该触发类型无法对照，请单独打开此段。');
    if (issue.error==='trigger') return prefix+t('Match the trigger in clip 1 (','请匹配第 1 段的触发类型（')+
      triggerLabel(issue.expected,zh)+t(').','）。');
    return prefix+(files?t('Choose a single UTF-8 .txt or .md report, up to 8 KiB and 2,048 characters.',
      '请选择一份 UTF-8 的 .txt 或 .md 单段报告，最多 8 KiB、2,048 字符。'):
      t('Use one complete LB1 or LB2 code on this line.','这一行应为一条完整的 LB1 或 LB2 码。'));
  }

  // Use the same trigger inference as two pasted codes. Each LB2 contains
  // exactly one excerpt. Its inter-capture gaps have no meaning across files.
  function parse(raw) {
    const {clips}=scan(raw);
    if (!clips) return null;
    const trigger=inferTrigger(clips[0]),demo=clips[0].demo;
    for (const s of clips) s.rhythm=null;
    const codes=clips.map(s=>ReplayTools.codeFor(s,false));
    const duplicates=new Set(codes).size!==codes.length;
    const rows=clips.map(s=>compareClips(s,clips[0],trigger,2).left.offsets);
    const center=clips[0].events[clips[0].index].lane;
    const hits=[0,1,2,3].map(j=>rows.filter(row=>row[j]!==null).length);
    const primary=[2,1,3,0].sort((a,b)=>hits[b]-hits[a] || Number(a===center)-Number(b===center))[0];
    return {clips,trigger,demo,duplicates,rows,hits,primary,code:codes.join('\n')};
  }

  // Mirror PairSelection.Suggest. Give a complete presence/absence contrast
  // priority over a timing difference, and insufficient evidence last place.
  function suggest(group,b,lane) {
    const {clips,rows}=group, other=rows[b][lane];
    let best=-1, score=-Infinity;
    for (let a=0;a<clips.length;a++) {
      if (a===b) continue;
      const value=rows[a][lane];
      const contrast=value!==null && other!==null ? Math.abs(value-other) :
        clips[a].trimmed || clips[b].trimmed ? -2 : value!==other ? 4001 : -1;
      if (contrast>score || (contrast===score && Math.abs(a-b)<Math.abs(best-b))) {
        best=a;score=contrast;
      }
    }
    return best;
  }
  function pairFor(group,a,b,lane) {
    const pair=compareClips(group.clips[a],group.clips[b],group.trigger,lane);
    pair.code=ReplayTools.forPair(pair);
    return pair;
  }
  // A trigger and an extra change can have the same timestamp. Inspect the
  // actual extra event by index, excluding both edges of a focus return.
  function eventIndex(group,b,lane) {
    const {events,index}=group.clips[b], value=group.rows[b][lane];
    if (value===null) return index;
    const partner=group.trigger==='R' ? tripAt(events,events[index])[0] : null;
    return events.findIndex((e,i)=>i!==index && e!==partner && e.lane===lane && e.ms===value);
  }

  // Match GroupSummary. No event names, aliases, paths, codes, arbitrary
  // strings from the input, absolute timestamps or selected A/B state.
  function report(group,zh) {
    const t=(en,cn)=>zh?cn:en;
    const {clips,rows,trigger,demo,hits,primary,duplicates}=group;
    const tracks=t(['Focus','Sound','Output','USB'],['焦点','声音','输出','USB']);
    const label=triggerLabel(trigger,zh);
    const title=t('Report comparison','多份对照')+(demo?t(' · Demo',' · 演示'):'');
    const basis='0 ms = '+label+t('   ·   Nearest extra event on each track within ±2 s',
      '   ·   每条轨道取触发前后各 2 秒内最近的额外变化');
    const count=clips.length, partial=clips.filter(s=>s.trimmed).length;
    const values=rows.map(row=>row[primary]);
    const unknown=values.filter((n,i)=>n===null && clips[i].trimmed).length;
    const counts=[values.filter(n=>n<0).length,values.filter(n=>n===0).length,
      values.filter(n=>n>0).length,count-hits[primary]-unknown,unknown];
    const phrases=t([' before',' at zero',' after',' with none seen',' unknown'],
      [' 次在触发前',' 次同时',' 次在触发后',' 段未见',' 段未知']);
    const insight=hits[primary] ? tracks[primary]+'   ·   '+counts.map((n,i)=>n?n+phrases[i]:'')
      .filter(Boolean).join(t(', ','，'))+t('.','。') : partial ?
      t('No extra events confirmed. Evidence is incomplete in '+partial+' of '+count+' clips.',
        '未能确认额外变化，'+count+' 段中有 '+partial+' 段记录不完整。') :
      t('No additional events recorded in these clips.','这些片段中未记录到额外变化。');
    const legend=t('− before   ·   + after   ·   0 ms same time   ·   — none seen',
      '− 触发前   ·   + 触发后   ·   0 ms 同一毫秒   ·   — 未见额外变化')+
      (partial?t('   ·   * partial clip   ·   ? unknown','   ·   * 片段不完整   ·   ? 无法判断'):'');
    const limit=t('Input order. Sources unverified. ','按输入顺序排列，来源未经验证。')+
      (duplicates?t('Identical clips counted separately. ','相同片段已逐份计数。'):'')+
      t('Timing alone cannot establish cause.','时间接近不能证明因果。');
    const offset=(n,i)=>n===null ? (clips[i].trimmed?'?':'—') : (n>0?'+':'')+n+' ms';
    const lines=['**LastBlip · '+title+'**  ',basis+'  ',insight,'',
      '| '+t('Clip','片段')+' | '+tracks.map((name,i)=>name+' ('+hits[i]+'/'+count+')').join(' | ')+' |',
      '| --- | ---: | ---: | ---: | ---: |',
      ...rows.map((row,i)=>'| '+(i+1)+(clips[i].trimmed?'\\*':'')+' | '+row.map(n=>offset(n,i)).join(' | ')+' |'),
      '',legend.replace('*','\\*')+'  ',limit];
    return {title,tracks,count,partial,basis,insight,legend,limit,offset,markdown:lines.join('\n')};
  }
  return {looksLikeSet,problem,scan,errorText,parse,suggest,pairFor,eventIndex,report};
})();

// The table and its controls persist while inspecting events. This keeps
// native focus, text selection and a single keyboard stop for up to 40 cells.
function mountReportSet(host,group,zh,choose) {
  const t=(en,cn)=>zh?cn:en;
  const view=ReportSet.report(group,zh);
  const clip=i=>t('Clip ','片段 ')+(i+1);
  const make=(tag,id,text)=>{
    const item=el(tag,'',text);
    if (id) item.id=id;
    if (tag==='button') item.type='button';
    return item;
  };
  const top=make('div','setHead');
  const copy=make('button','copySet',t('Copy table','复制表格'));
  copy.prepend(ReplayTools.icon('copy'));
  const title=make('h2','setTitle',view.title);
  if (!zh) {
    title.replaceChildren(el('span','set-wide','Report comparison'),el('span','set-short',view.count+' reports'));
    if (group.demo) title.append(' · Demo');
  }
  top.append(title,copy);
  const insight=make('p','setInsight',view.insight);
  const table=make('table','setTable');
  table.setAttribute('aria-describedby','setLegend setHint');
  table.createCaption().textContent=view.basis;
  const head=table.createTHead().insertRow();
  const first=make('th',null,t('Clip','片段'));
  first.scope='col';first.append(el('small','set-scale','ms'));head.append(first);
  view.tracks.forEach((name,j)=>{
    const h=make('th',null,name);
    h.scope='col';
    h.style.setProperty('--tint',colors[j]);
    h.prepend(glyph(j));
    h.append(make('small',null,group.hits[j]+'/'+view.count));
    head.append(h);
  });

  let current,active;
  const body=table.createTBody();
  const cells=group.rows.map((values,i)=>{
    const row=body.insertRow();
    return [null,...values].map((n,col)=>{
      const lane=col-1;
      const cell=make(col?'td':'th');
      const button=make('button');
      button.dataset.clip=i;
      button.tabIndex=-1;
      button.setAttribute('aria-controls','dual result');
      if (col===0) {
        cell.scope='row';
        button.textContent=String(i+1)+(group.clips[i].trimmed?'*':'');
        button.prepend(el('span','set-side'));
      } else {
        button.dataset.lane=lane;
        button.style.setProperty('--tint',colors[lane]);
        const value=view.offset(n,i);
        if (n===null) {
          button.textContent=value;
          button.className='set-missing';
        } else {
          const text=el('span','',value.slice(0,-3).replace('-','−'));
          text.append(el('span','set-unit',' ms'));
          const axis=el('span','set-axis');
          axis.setAttribute('aria-hidden','true');
          const dot=glyph(lane);
          dot.style.left=(50+n/40)+'%';
          axis.append(dot);
          button.append(text,axis);
        }
        const desc=n!==null ? value : group.clips[i].trimmed ? t('Unknown','无法判断') : t('None seen','未见额外变化');
        button.title=clip(i)+' · '+view.tracks[lane]+' · '+desc;
        button.setAttribute('aria-label',button.title+t(', set as B','，设为 B'));
      }
      button.onfocus=()=>focusCell(button);
      button.onkeydown=e=>{
        if (e.altKey || e.ctrlKey || e.metaKey || e.shiftKey || e.isComposing) return;
        const target=({ArrowLeft:cells[i][col-1],ArrowRight:cells[i][col+1],
          ArrowUp:cells[i-1]?.[col],ArrowDown:cells[i+1]?.[col],Home:cells[i][0],End:cells[i][4]})[e.key];
        if (target) { e.preventDefault();target.focus(); }
        else if (e.key.startsWith('Arrow')) e.preventDefault();
      };
      button.onclick=event=>{
        const track=col?lane:current.lane;
        const index=col?ReportSet.eventIndex(group,i,lane):group.clips[i].index;
        choose(ReportSet.suggest(group,i,track),i,track,1,index);
        // On a small touchscreen the result may be a full screen away.
        // With the keyboard, keep focus and position in the table instead.
        if (event.detail && matchMedia('(max-width:835px)').matches)
          picker.scrollIntoView({block:'start'});
      };
      cell.append(button);row.append(cell);
      return button;
    });
  });
  function focusCell(button) {
    if (active) active.tabIndex=-1;
    active=button;active.tabIndex=0;
  }

  const legend=make('p','setLegend',view.legend);
  const hint=make('p','setHint',t('Select a cell for B. A is suggested on that track. ',
    '点表格选 B，自动在所选轨道上推荐 A。')+view.limit);
  hint.append(el('span','reader-sr',t(' Use the arrow keys to move and Enter to select.',
    '用方向键移动，按 Enter 选择。')));
  const details=make('details','setMarkdown');
  const preview=make('summary',null,t('Preview Markdown without codes','预览 Markdown，不含回放码'));
  const text=make('textarea','setText');
  text.readOnly=true;text.spellcheck=false;text.rows=10;
  text.setAttribute('aria-label',view.title);
  text.value=view.markdown;
  details.append(preview,text);
  const feedback=make('span','setFeedback');
  feedback.setAttribute('role','status');
  top.append(feedback);
  copy.onclick=async()=>{
    try {
      await navigator.clipboard.writeText(view.markdown);
      feedback.textContent=t('Table copied without codes.','已复制表格，不含回放码。');
    } catch {
      if (!text.isConnected) return;
      details.open=true;text.focus();text.select();
      feedback.textContent=t('Copy the selected text.','请手动复制已选文字。');
    }
  };

  const picker=make('div','setPicker');
  const selects=['A','B'].map((letter,side)=>{
    const label=make('label',null,letter);
    const select=make('select','pickReport'+letter);
    select.setAttribute('aria-label',t('Choose clip ','选择片段 ')+letter);
    group.clips.forEach((s,i)=>{
      const option=make('option',null,clip(i)+(s.trimmed?'*':''));
      option.value=i;select.append(option);
    });
    select.onchange=()=>{
      const {a,b,lane}=current, index=Number(select.value);
      choose(side?a:index,side?index:b,lane,side);
    };
    label.append(select);picker.append(label);
    return select;
  });
  const suggest=make('button','suggestA',t('Suggest A','推荐 A'));
  suggest.title=t('Prioritize a complete difference in presence, then the largest timing difference.',
    '先找记录完整、仅一段有变化的对照，再找时间差最大的对照。');
  suggest.onclick=()=>{
    const {b,lane}=current;
    choose(ReportSet.suggest(group,b,lane),b,lane,1);
  };
  picker.append(suggest);
  host.replaceChildren(top,insight,table,legend,hint,details,picker);
  return {group,zh,update(a,b,lane) {
    current={a,b,lane};
    selects.forEach((select,side)=>{
      [...select.options].forEach((option,i)=>option.disabled=i===(side?a:b));
      select.value=side?b:a;
    });
    cells.forEach((row,i)=>{
      const side=i===a?'A':i===b?'B':'';
      row[0].firstChild.textContent=side;
      row[0].setAttribute('aria-label',(side?side+' · ':'')+clip(i)+
        (group.clips[i].trimmed?t(', partial','，不完整'):'')+t(', set as B','，设为 B'));
      row[0].closest('tr').dataset.side=side;
      row.forEach((button,col)=>{
        button.classList.toggle('set-selected',!!side && lane===col-1);
        if (i===b && lane===col-1) button.setAttribute('aria-current','true');
        else button.removeAttribute('aria-current');
      });
    });
    if (!table.contains(document.activeElement)) focusCell(cells[b][lane+1]);
  }};
}

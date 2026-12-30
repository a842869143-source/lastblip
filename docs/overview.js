'use strict';
// The public overview is restricted to the same four published focus
// returns as Compare. Derive the table from their events, never a URL code.
const GroupOverview = (() => {
  function model(slices,zh) {
    const t=(en,cn)=>zh?cn:en;
    const tracks=t(['Focus','Sound','Output','USB'],['焦点','声音','输出','USB']);
    const count=slices.length;
    const rows=slices.map((slice,i)=>{
      if (!slice.demo || slice.trimmed) throw new Error('Expected the complete public example.');
      return compareClips(slice,slices[(i+1)%count],'R',2).left.offsets;
    });
    const hits=tracks.map((_,lane)=>rows.filter(row=>row[lane]!==null).length);
    const values=rows.map(row=>row[2]);
    const counts=[values.filter(n=>n<0).length,values.filter(n=>n===0).length,
      values.filter(n=>n>0).length,count-hits[2]];
    const phrases=t([' before',' at zero',' after',' with none seen'],[' 次在触发前',' 次同时',' 次在触发后',' 段未见']);
    const insight=tracks[2]+'   ·   '+counts.map((n,i)=>n?n+phrases[i]:'').filter(Boolean)
      .join(t(', ','，'))+t('.','。');
    const basis=t('0 ms = focus return   ·   Nearest extra event on each track within ±2 s',
      '0 ms = 焦点切回   ·   每条轨道取触发前后各 2 秒内最近的额外变化');
    const legend=t('− before   ·   + after   ·   0 ms same time   ·   — none seen',
      '− 触发前   ·   + 触发后   ·   0 ms 同一毫秒   ·   — 未见额外变化');
    const limit=t('Timing alone cannot establish cause.','时间接近不能证明因果。');
    const offset=n=>n===null?'—':(n>0?'+':'')+n+' ms';
    const lines=[
      t('**LastBlip · Group overview · Demo**  ','**LastBlip · 整组对照 · 演示**  '),
      basis+'  ',insight,'',
      '| '+t('Clip','片段')+' | '+tracks.map((name,i)=>name+' ('+hits[i]+'/'+count+')').join(' | ')+' |',
      '| --- | ---: | ---: | ---: | ---: |',
      ...rows.map((row,i)=>'| '+(i+1)+' | '+row.map(offset).join(' | ')+' |'),
      '',legend+'  ',limit
    ];
    return {tracks,count,rows,hits,insight,basis,legend,limit,offset,markdown:lines.join('\n')};
  }
  function render(target,slices,zh,selected,inspect) {
    const t=(en,cn)=>zh?cn:en;
    const data=model(slices,zh);
    const styles=['focus','sound','output','usb'];
    const make=(tag,text,cls)=>{
      const el=document.createElement(tag);
      if(text) el.textContent=text;
      if(cls) el.className=cls;
      if(tag==='button') el.type='button';
      return el;
    };
    const top=make('summary');
    const title=make('strong',t('Group overview','整组对照'));
    const value=make('span',data.insight);
    top.append(title,value);
    const view=make('div',null,'group-body');
    const table=make('table');
    table.createCaption().textContent=data.basis;
    const head=table.createTHead().insertRow();
    const header=make('th',t('Clip','片段')); header.scope='col'; head.append(header);
    data.tracks.forEach((name,i)=>{
      const h=make('th',name,styles[i]);
      h.prepend(make('span',null,'blip'));
      h.scope='col';h.dataset.lane=i;
      h.append(make('small',data.hits[i]+'/'+data.count));
      head.append(h);
    });
    const body=table.createTBody();
    data.rows.forEach((row,i)=>{
      const tr=body.insertRow();
      const label=t('Clip ','片段 ')+(i+1);
      const open=make('button',String(i+1));
      open.setAttribute('aria-label',t('Open ','打开')+label);
      open.onclick=()=>inspect(i,0);
      if(i===selected) open.setAttribute('aria-current','true');
      const col=make('th');col.scope='row';col.append(open);tr.append(col);
      row.forEach((n,j)=>{
        const cell=tr.insertCell();
        if(n===null) {
          cell.append(make('span','—'),make('span',t('None seen','未见额外变化'),'sr'));
          return;
        }
        const jump=make('button',data.offset(n).replace('-','−'));
        jump.dataset.lane=j;
        jump.className=styles[j];
        const axis=make('span',null,'offset-axis');
        axis.setAttribute('aria-hidden','true');
        // Place the same shape on the same ±2 s scale as the chart.
        const marker=make('span',null,'blip');
        marker.style.left=(50+n/40)+'%';
        axis.append(marker);
        jump.append(axis);
        const caption=label+' · '+data.tracks[j]+' · '+data.offset(n);
        jump.setAttribute('aria-label',caption);
        jump.title=caption;
        jump.onclick=()=>inspect(i,n);
        cell.append(jump);
      });
    });
    const note=make('p',t('Select a time to open that event. A dash means no extra change was seen. ',
      '点时间回看原事件。横线表示未见额外变化。')+data.limit);
    const actions=make('div',null,'group-actions');
    const toggle=make('button',t('Preview Markdown','预览 Markdown'));
    const copy=make('button',t('Copy table','复制表格'));
    const feedback=make('span');feedback.setAttribute('role','status');
    const text=make('textarea');
    text.readOnly=true;text.hidden=true;text.value=data.markdown;text.rows=10;
    text.setAttribute('aria-label',t('Group report','整组对照表'));
    function expand(show) {
      text.hidden=!show;
      toggle.textContent=show?t('Hide Markdown','收起 Markdown'):t('Preview Markdown','预览 Markdown');
      toggle.setAttribute('aria-expanded',show);
    }
    expand(false);
    toggle.onclick=()=>expand(text.hidden);
    copy.onclick=async()=>{
      try {
        await navigator.clipboard.writeText(data.markdown);
        feedback.textContent=t('Table copied without replay codes.','表格已复制，不含回放码。');
      } catch {
        if(!text.isConnected) return;
        expand(true);text.focus();text.select();
        feedback.textContent=t('Copy the selected text.','请手动复制所选文字。');
      }
    };
    actions.append(copy,toggle,feedback);
    view.append(table,note,actions,text);
    target.replaceChildren(top,view);
  }
  return {model, render};
})();

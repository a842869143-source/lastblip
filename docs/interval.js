// One self-contained component for the public examples and the offline reader.
// Keep values used for export separate from the event labels and the playback UI.
const Interval = (() => {
  'use strict';
  const kinds = {
    F:['Focus','焦点'], P:['Sound','声音'], O:['Output','输出'],
    J:['USB connected','USB 接入'], K:['USB disconnected','USB 断开']
  };
  const tracks = [kinds.F,kinds.P,kinds.O,['USB','USB']];
  const hosts = new WeakMap();

  function measure(page, a, b) {
    const e=page.events;
    if (!Number.isInteger(a) || !Number.isInteger(b) || a===b || !e[a] || !e[b]) return null;
    const left=Math.min(e[a].ms,e[b].ms), right=Math.max(e[a].ms,e[b].ms);
    const span={a:e[a].type,b:e[b].type,delta:e[b].ms-e[a].ms,
      counts:[0,0,0,0],between:0,peers:0,partial:!!page.trimmed,demo:!!page.demo};
    e.forEach(({ms,lane},i)=>{
      if (i===a || i===b) return;
      if (ms===left || ms===right) span.peers++;
      else if (ms>left && ms<right) { span.between++; span.counts[lane]++; }
    });
    return span;
  }
  function describe(s, zh) {
    const t=+zh;
    return {
      order: s.delta===0 ? (zh?'同一毫秒':'Same millisecond') :
        s.delta>0 ? (zh?'B 晚于 A':'B after A') : (zh?'B 早于 A':'B before A'),
      endpoints:'A · '+kinds[s.a][t]+'   |   B · '+kinds[s.b][t],
      between:(zh?'两点之间的记录 · ':'Recorded between A and B · ')+s.between,
      counts:tracks.map((track,i)=>track[t]+' '+s.counts[i]),
      peers: s.peers ? (zh?'与端点同毫秒的其他记录 · ':'Other events at the endpoints · ')+s.peers : '',
      limit:(s.partial ? (zh?'记录不完整。':'Partial record. '):'')+
        (zh?'时间接近不能证明因果。':'Timing alone cannot establish cause.')
    };
  }
  function markdown(s, zh) {
    const d=describe(s,zh);
    return ['**LastBlip · '+(zh?'测量间隔':'Interval')+(s.demo?(zh?' · 演示':' · Demo'):'')+'**',
      d.endpoints,Math.abs(s.delta)+' ms · '+d.order,d.between,d.counts.join(' · '),d.peers,d.limit]
      .filter(Boolean).join('  \n');
  }

  function el(tag, cls, str) {
    const e=document.createElement(tag);
    if(cls) e.className=cls;
    if(str!==undefined) e.textContent=str;
    return e;
  }
  function icon(path) {
    const ns='http://www.w3.org/2000/svg', svg=document.createElementNS(ns,'svg');
    svg.setAttribute('viewBox','0 0 24 24');
    svg.setAttribute('aria-hidden','true');
    const p=document.createElementNS(ns,'path');
    p.setAttribute('d',path);
    svg.append(p);
    return svg;
  }
  function button(cls,text,path) {
    const b=el('button',cls);
    b.type='button';
    if(path) b.append(icon(path));
    if(text) b.append(text);
    return b;
  }
  // Render only the exact values allowed in the public text. The ruler is
  // schematic. Neither a name nor the times of intervening rows are inputs.
  function picture(span, zh) {
    const canvas=el('canvas'), d=describe(span,zh);
    canvas.width=1200; canvas.height=630;
    const ctx=canvas.getContext('2d',{alpha:false});
    if (!ctx) return null;
    const bright=['#84b7ff','#56dfcf','#c1a3ff','#ffb874'];
    const deep=['#255cc7','#047566','#7942bd','#9e500f'];
    const dark='#0e1c34',muted='#485b77',mint='#88eedc';
    const track=k=>bright[({F:0,P:1,O:2,J:3,K:3})[k]];
    function box(x,y,w,h,ink,round=0) {
      ctx.fillStyle=ink;
      if(round && ctx.roundRect) {
        ctx.beginPath();ctx.roundRect(x,y,w,h,round);ctx.fill();
      } else ctx.fillRect(x,y,w,h);
    }
    function label(str,x,y,px,ink,align='left',max=1040,weight=600) {
      ctx.font=weight+' '+px+'px "Segoe UI","Microsoft YaHei UI",system-ui,sans-serif';
      ctx.textBaseline='middle'; ctx.textAlign=align; ctx.fillStyle=ink;
      ctx.fillText(str,x,y,max);
    }
    function dot(x,y,r,ink) {
      ctx.fillStyle=ink; ctx.beginPath(); ctx.arc(x,y,r,0,2*Math.PI); ctx.fill();
    }
    box(0,0,1200,380,dark);
    box(0,380,1200,250,'#f6f9ff');
    box(52,38,40,40,'#2355d9',10);
    ctx.beginPath(); ctx.moveTo(58,59); ctx.lineTo(65,59); ctx.lineTo(69,48);
    ctx.lineTo(74,69);ctx.lineTo(78,55);ctx.lineTo(81,59);ctx.lineTo(85,59);
    ctx.strokeStyle='#fff';ctx.lineWidth=3;ctx.lineCap=ctx.lineJoin='round';ctx.stroke();
    dot(85,59,3,mint);
    label('LastBlip',108,58,30,'white');
    label((zh?'测量间隔':'Measured interval')+(span.demo?(zh?'  /  演示':'  /  Demo'):''),
      1148,58,23,'#b6c9e1','right',650,500);
    box(52,103,1096,2,'#2b405c');
    label('A',54,192,48,track(span.a));
    label('B',1146,192,48,track(span.b),'right');
    label(kinds[span.a][+zh],54,242,26,track(span.a),'left',302);
    label(kinds[span.b][+zh],1146,242,26,track(span.b),'right',302);
    label(Math.abs(span.delta)+' ms',600,196,76,'#fff','center',470);
    label(d.order,600,255,23,mint,'center');
    for(let i=0;i<=80;i++) {
      const height=i%10===0?28:i%5===0?18:10;
      box(67+i*13.3,321-height/2,2,height,'#58708f');
    }
    box(68,320,1064,2,span.delta===0?'#58708f':mint);
    if(span.delta===0) { dot(600,321,15,mint);dot(600,321,10,dark);dot(600,321,6,mint); }
    else {
      for(const x of [68,1132]) { dot(x,321,10,mint);dot(x,321,5,dark); }
    }
    label(d.between,52,435,29,dark,'left',572);
    if(span.peers) label(d.peers,1148,435,22,muted,'right',518,500);
    d.counts.forEach((entry,i)=>{
      const x=52+274*i, color=deep[i];
      if(i===0) box(x,491,18,18,color,4);
      if(i===1) dot(x+9,500,9,color);
      if(i===2) {
        ctx.save();ctx.translate(x+9,500);ctx.rotate(Math.PI/4);box(-8,-8,16,16,color,2);ctx.restore();
      }
      if(i===3) { ctx.fillStyle=color;ctx.beginPath();ctx.moveTo(x,509);ctx.lineTo(x+10,490);ctx.lineTo(x+20,509);ctx.fill(); }
      label(entry,x+34,500,25,color,'left',220);
    });
    box(52,547,1096,2,'#d5dfee');
    label(d.limit,52,589,22,muted,'left',1096,500);
    canvas.setAttribute('role','img');
    canvas.setAttribute('aria-label',markdown(span,zh));
    return canvas;
  }

  function defaults(state) {
    const n=state.page.events.length;
    state.a=state.chosen>=0 ? state.chosen : state.page.index;
    state.b=state.a===n-1 ? state.a-1 : state.a+1;
  }
  function notify(host, state) {
    const detail=state.open ? [state.a,state.b] : null;
    host.dispatchEvent(new CustomEvent('intervalchange',{detail}));
  }
  function render(host,page,chosen,zh,select) {
    let state=hosts.get(host);
    if (!page || page.events.length<2) {
      hosts.delete(host);
      host.replaceChildren();
      host.hidden=true;
      return;
    }
    host.hidden=false;
    host.classList.add('iv');
    if (state && state.page===page && state.zh===zh) {
      state.select=select;
      state.chosen=chosen;
      if (!state.open) { defaults(state); state.heading(); }
      else state.follow();
      return;
    }
    const prior=state && state.page===page ? state : null;
    state={page,chosen,zh,select,open:prior?.open ?? false};
    if (prior) { state.a=prior.a; state.b=prior.b; }
    else defaults(state);
    hosts.set(host,state);
    const t=(en,cn)=>zh?cn:en;
    const toggle=button('iv-toggle',null,'M3 5v14m18-14v14M3 12h18m-14-4-4 4 4 4m10-8 4 4-4 4');
    const title=el('span','iv-title',t('Measure interval','测量间隔'));
    const compact=el('span','iv-compact'), result=el('span','iv-duration');
    toggle.append(title,compact,result,icon('m6 9 6 6 6-6'));
    const body=el('div','iv-body');
    body.id=host.id+'-body';
    toggle.setAttribute('aria-controls',body.id);
    const fields=el('div','iv-fields');
    const endpoints={};
    for (const id of ['a','b']) {
      const name=id.toUpperCase(), option=el('select','iv-'+id);
      option.setAttribute('aria-label',t('Event ','事件 ')+name);
      page.events.forEach((e,i)=>{
        const time=(e.ms>0?'+':'')+e.ms+' ms';
        option.add(new Option((i+1)+' · '+time+' · '+kinds[e.type][+zh],''+i));
      });
      const wrap=el('div','iv-field');
      const label=el('label');
      label.append(el('span','iv-letter',name),option);
      const use=button('iv-use',t('Set from selection','取选中事件'));
      use.setAttribute('aria-label',t('Set '+name+' to the selected event','将选中事件设为 '+name));
      const set=(i,jump)=>{
        if (i===state[id==='a'?'b':'a'] || !page.events[i]) return;
        state[id]=i;
        update();
        if(jump) state.select(i);
        notify(host,state);
      };
      use.onclick=()=>set(state.chosen,false);
      option.onchange=()=>set(+option.value,true);
      endpoints[id]={option,use};
      wrap.append(label,use);
      fields.append(wrap);
    }
    const swap=button('iv-swap',null,'M3 7h17l-4-4m5 14H4l4 4');
    swap.title=t('Swap A and B','交换 A 和 B');
    swap.setAttribute('aria-label',swap.title);
    swap.onclick=()=>{ [state.a,state.b]=[state.b,state.a]; update(); notify(host,state); };
    fields.insertBefore(swap,fields.lastChild);

    const ledger=el('div','iv-ledger'), tally=el('div','iv-tally');
    const spoken=el('span','iv-sr');
    spoken.setAttribute('role','status');
    ledger.setAttribute('aria-hidden','true');
    const fine=el('p','iv-fine');
    const foot=el('div','iv-foot');
    const md=el('details','iv-md');
    const summary=el('summary',null,t('Preview Markdown','预览 Markdown'));
    const pre=el('pre');
    pre.tabIndex=0;
    md.append(summary,pre);
    const copy=button('iv-copy',t('Copy measurement','复制测量结果'),'M9 8h12v13H9zM5 16H3V3h12v2');
    const feedback=el('span','iv-feedback');
    feedback.setAttribute('role','status');
    let revision=0;
    copy.onclick=async()=>{
      const current=++revision;
      try {
        await navigator.clipboard.writeText(pre.textContent);
        if (revision===current) feedback.textContent=t('Copied','已复制');
      } catch {
        if (revision!==current || hosts.get(host)!==state || !state.open) return;
        md.open=true;
        pre.focus();
        const range=document.createRange();
        range.selectNodeContents(pre);
        const s=window.getSelection();
        s.removeAllRanges();
        s.addRange(range);
        feedback.textContent=t('Copy the selected text','请复制选中的内容');
      }
    };
    const image=button('iv-image',t('Image','测量图'),'M3 4h18v16H3z M3 16l6-6 5 5 3-3 4 4M16 8h.5');
    image.setAttribute('aria-expanded','false');
    const figure=el('div','iv-figure');
    figure.hidden=true;
    figure.id=host.id+'-figure';
    image.setAttribute('aria-controls',figure.id);
    const save=button('iv-save',t('Save PNG','保存 PNG'),'M12 3v12m-5-5 5 5 5-5M3 15v5h18v-5');
    const note=el('span','',t('No names, clock times or replay codes.','图片不含名称、绝对时刻和回放码。'));
    const actions=el('div','iv-actions');
    actions.append(note,save);
    const unavailable=()=>{ feedback.textContent=t('Image unavailable. Copy the text instead.','无法生成图片，请复制文字。'); };
    function drawImage() {
      try {
        const output=picture(measure(page,state.a,state.b),zh);
        if (!output) throw Error();
        figure.replaceChildren(output,actions);
      } catch {
        figure.replaceChildren();
        figure.hidden=true;
        image.setAttribute('aria-expanded','false');
        unavailable();
      }
    }
    image.onclick=()=>{
      figure.hidden=!figure.hidden;
      image.setAttribute('aria-expanded',!figure.hidden);
      if(!figure.hidden) {
        drawImage();
        figure.scrollIntoView({block:'nearest'});
      } else figure.replaceChildren();
    };
    save.onclick=()=>{
      const canvas=figure.querySelector('canvas');
      if (!canvas) return;
      try {
        // Keep the small, fixed-size export inside the user gesture. Some
        // browsers defer toBlob callbacks for background/offline tabs.
        const data=canvas.toDataURL('image/png');
        if (!data.startsWith('data:image/png;base64,')) { unavailable(); return; }
        const link=el('a');
        link.href=data;
        link.download='LastBlip-interval.png';
        link.click();
      } catch { unavailable(); }
    };
    foot.append(fine,feedback,copy,image);
    body.append(fields,ledger,tally,spoken,foot,figure,md);
    host.replaceChildren(toggle,body);

    state.heading=()=>{
      const a=page.events[state.a], b=page.events[state.b];
      toggle.setAttribute('aria-expanded',state.open);
      body.hidden=!state.open;
      compact.textContent=state.open ? '' :
        'A · '+kinds[a.type][+zh]+'   /   B · '+kinds[b.type][+zh];
      result.textContent=Math.abs(b.ms-a.ms)+' ms';
    };
    state.follow=()=>{
      for(const id of ['a','b']) {
        const use=endpoints[id].use;
        use.disabled=state.chosen<0 || state.chosen===state.a || state.chosen===state.b;
        use.title=use.disabled ? t('Select a different event in the timeline or use the list.','可从时间线选另一条记录，或用下拉列表。') :
          t('Use selected event ','使用事件 ')+(state.chosen+1);
      }
    };
    function update() {
      state.heading();
      revision++;
      feedback.textContent='';
      if (!state.open) return;
      const span=measure(page,state.a,state.b), d=describe(span,zh);
      for (const id of ['a','b']) {
        const option=endpoints[id].option;
        for (const opt of option.options) opt.disabled=+opt.value===state[id==='a'?'b':'a'];
        option.value=''+state[id];
      }
      state.follow();
      const order=el('span','iv-order',d.order);
      ledger.replaceChildren(el('strong','',Math.abs(span.delta)+' ms'),order);
      const line=el('div','iv-ruler');
      const start=Math.min(page.events[state.a].ms,page.events[state.b].ms);
      const end=start+Math.abs(span.delta);
      if (start!==end) {
        const scale=el('div','iv-scale');
        line.append(scale);
        for (const e of page.events) if(e.ms>start && e.ms<end) {
          const tick=el('i','iv-lane'+e.lane);
          tick.style.left=100*(e.ms-start)/(end-start)+'%';
          scale.append(tick);
        }
        line.dataset.first=span.delta>0?'A':'B';
        line.dataset.last=span.delta>0?'B':'A';
        ledger.append(line);
      }
      tally.replaceChildren(el('span','iv-between',d.between),...d.counts.map((x,i)=>el('span','iv-lane'+i,x)));
      fine.textContent=(d.peers?d.peers+' · ':'')+d.limit;
      pre.textContent=markdown(span,zh);
      if (!figure.hidden) drawImage();
      spoken.textContent=[d.endpoints,Math.abs(span.delta)+' ms',d.order,d.between,d.peers].filter(Boolean).join(' · ');
    }
    state.show=(a,b)=>{
      if(!measure(page,a,b)) return false;
      Object.assign(state,{a,b,open:true});
      update();
      notify(host,state);
      return true;
    };
    toggle.onclick=()=>{
      state.open=!state.open;
      if (!state.open) {
        defaults(state);
        md.open=false;
        figure.hidden=true;
        figure.replaceChildren();
        image.setAttribute('aria-expanded','false');
      }
      update();
      notify(host,state);
    };
    update();
  }

  function show(host,a,b) { return hosts.get(host)?.show(a,b) || false; }
  function range(host) { const s=hosts.get(host); return s?.open ? [s.a,s.b] : null; }
  return {measure,markdown,render,show,range};
})();

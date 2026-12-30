'use strict';
// Only built-in examples can become links. The offline reader supplies a lane
// suggestion, never its input, report, search string or selection to sharing.
const Casebook = (() => {
  const address = 'https://a842869143-source.github.io/lastblip/';
  const labels = [['Matches','吻合'],['Different','不吻合'],['Not captured','没抓到']];
  const outcomes = ['yes','no','miss'];
  const tracks = [['Focus','焦点'],['Sound','声音'],['Output','输出'],['USB','USB']];
  const presets = ['', ['Game loses focus','游戏被切出'], ['Mystery chime','莫名提示音'],
    ['USB drops','USB 反复断开'], ['Headset cuts out','耳机突然无声']];
  function byId(id) { return lastBlipCases.find(c => c.id === id); }
  function canonical(c, zh) {
    return address + '#' + (zh ? 'zh' : 'en') + '/cases/' + byId(c.id).id;
  }
  function checklist(id, zh, choice) {
    const c = byId(id);
    const w = zh ? c.zh : c.en;
    const lines = ['### ['+c.no+' · '+w.title+']('+canonical(c,zh)+')', '',
      '1. '+w.first, '2. '+w.second, '', w.question];
    if (outcomes[choice]) lines.push('', '**'+labels[choice][+zh]+'** · '+w[outcomes[choice]]);
    lines.push('',zh?'_LastBlip 排查清单 · 不含本机事件_':'_LastBlip checklist · No device events_');
    return lines.join('\n');
  }
  function search(query, lane) {
    const phrase=query.trim().toLowerCase();
    const terms=phrase.split(/\s+/);
    // Keep in step with Casebook.MatchRank. A bare lane wins over keywords.
    const rank=c=>{
      const names=[c.en.title.toLowerCase(),c.zh.title.toLowerCase()];
      if (c.no.toLowerCase()===phrase || names.includes(phrase)) return 0;
      if (tracks[c.lane].some(name=>name.toLowerCase()===phrase)) return 1;
      if (names.some(name=>name.startsWith(phrase))) return 2;
      return names.some(name=>name.includes(phrase)) ? 3 : 4;
    };
    return lastBlipCases.filter(c=>{
      const text = [c.no,c.en.title,c.zh.title,c.keys,...tracks[c.lane]].join(' ').toLowerCase();
      return (lane < 0 || lane === c.lane) && terms.every(term=>text.includes(term));
    }).sort((a,b)=>rank(a)-rank(b));
  }
  // This decoder only reads the twelve embedded demo constants. Tests check
  // every row against the full offline LB1/LB2 parser and the Windows codec.
  function sample(id) {
    const parts = byId(id).code.split(':');
    const rows = parts.pop().split('/');
    const head = rows.shift();
    const events = rows.map(line=>{
      const [type,a,b] = line.slice(-3);
      return {ms:+line.slice(0,-3), type,a,b, lane:Math.min(3,'FPOJK'.indexOf(type))};
    });
    return {events,index:+head[5],trimmed:head[4]==='T',gaps:parts.length?parts[1].split('.').map(Number):[]};
  }
  // Map event shapes to a reading suggestion, never to a diagnosis.
  function suggest(view, index) {
    if (!view || !view.events[index]) return byId('game-flash');
    const rows = view.events, e = rows[index];
    const has = type=>rows.some(p=>p.type===type);
    let no;
    if (e.type==='F') no = tripAt(rows,e) ? view.rhythm?.regular ? 'F02' : 'F01' : 'F03';
    else if (e.type==='P') no = has('K') ? 'S03' : e.b==='S' ? 'S02' : 'S01';
    else if (e.type==='O') no = has('K') ? 'O01' : has('J') ? 'O02' : 'O03';
    else if (rows.filter(p=>p.type==='K').length > 1) no = 'U02';
    else if (e.type==='J' && !has('K')) no = has('O') ? 'O02' : 'U01';
    else no = rows.some(p=>p.b===e.b && (e.type==='J'
      ? p.type==='K' && p.ms<e.ms
      : p.type==='J' && p.ms>e.ms)) ? 'U01' : 'U03';
    return lastBlipCases.find(c=>c.no===no);
  }

  function node(tag, cls, value) {
    const el = document.createElement(tag);
    if (cls) el.className = 'bk-'+cls;
    if (value!==undefined) el.textContent = value;
    return el;
  }
  const paths = {
    photo:'M3 4h18v16H3z M4 17l5-6 4 4 3-3 4 4M14 9h1',
    book:'M3 4h6q3 0 3 3v14q0-3-3-3H3z M21 4h-6q-3 0-3 3v14q0-3 3-3h6z',
    find:'M16 16l5 5 M18 10.5a7.5 7.5 0 1 1-15 0 7.5 7.5 0 0 1 15 0',
    link:'M9 15l6-6m-5 0 4-4a4.25 4.25 0 0 1 6 6l-4 4m-2 0-4 4a4.25 4.25 0 0 1-6-6l4-4',
    copy:'M9 9h11v12H9zM4 15V3h11', next:'M4 12h16m-6-6 6 6-6 6', more:'M6 9l6 6 6-6',
    check:'M5 12l4 5L19 6', close:'M6 6l12 12M6 18 18 6', none:'M4 12h16',
    open:'M6 18 18 6M7 6h11v11', chart:'M2 13h5l3-9 4 16 3-10 2 3h3',
    0:'M9 4H4v5m11-5h5v5M4 15v5h5m11-5v5h-5M9 12h6m-3-3v6',
    1:'M3 10v4m4-9v14m5-17v20m5-15v10m4-7v4',
    2:'M3 14v-3a9 9 0 0 1 18 0v3M3 13h4v7H5a2 2 0 0 1-2-2zM21 13h-4v7h2a2 2 0 0 0 2-2z',
    3:'M12 19V4m-3 3 3-4 3 4M5 10v3l7 4 7-5V9m-15 1h2V8H4zm13-1h4V6h-4zm-7 11a2 2 0 1 0 4 0 2 2 0 0 0-4 0'
  };
  function icon(name) {
    const ns='http://www.w3.org/2000/svg';
    const el=document.createElementNS(ns,'svg'), path=document.createElementNS(ns,'path');
    el.setAttribute('viewBox','0 0 24 24');
    el.setAttribute('aria-hidden','true');
    path.setAttribute('d',paths[name]);
    el.append(path);
    return el;
  }
  function btn(cls, text, action, name) {
    const b=node('button',cls,text);
    b.type='button';
    if (name!==undefined) b.prepend(icon(name));
    b.onclick=action;
    return b;
  }
  function eventText(e, zh) {
    if (e.type==='F' || e.type==='O') return e.a+' → '+e.b;
    if (e.type==='P') return e.b==='S' ? zh?'系统声音':'System sounds' : (zh?'应用 ':'App ')+e.b;
    return e.b+' '+(e.type==='K'? zh?'断开':'left' : zh?'接入':'joined');
  }

  function mount(host, opts={}) {
    let zh=false, lane=-1, chosen, choice=-1, list, filter, count, pane, nav, input, toggle;
    const t=(en,cn)=>zh?cn:en;
    const words=c=>zh?c.zh:c.en;
    const name=c=>c.no+' · '+words(c).title;
    const folded=()=>window.matchMedia('(max-width: 850px)').matches;
    function expand(show) {
      nav.classList.toggle('is-open',show);
      toggle.setAttribute('aria-expanded',show);
    }
    function open(c) {
      if (!search(input.value,lane).includes(c)) { lane=-1;input.value=''; }
      if (chosen!==c) choice=-1;
      chosen=c;
      expand(false);
      renderList();
      renderDetail();
      opts.select?.(c,zh);
      const title=pane.querySelector('h2');
      title.focus({preventScroll:true});
      if (folded() || pane.getBoundingClientRect().top<0) host.scrollIntoView({block:'start'});
    }
    function renderList() {
      filter.replaceChildren(...[-1,0,1,2,3].map(i=>{
        const b=btn('filter',i<0?t('All','全部'):tracks[i][+zh],()=>{
          lane=i;
          renderList();
          filter.children[i+1].focus({preventScroll:true});
        });
        b.setAttribute('aria-pressed',i===lane);
        return b;
      }));
      const hits=search(input.value,lane);
      count.textContent=t(hits.length+(hits.length===1?' case':' cases'),hits.length+' 个案例');
      toggle.querySelector('.bk-total').textContent=String(hits.length);
      list.replaceChildren(...hits.map(c=>{
        const b=btn('item','',()=>open(c));
        const badge=node('span','id',c.no);
        b.dataset.lane=c.lane;
        badge.prepend(icon(c.lane));
        b.append(badge, node('span','item-name',words(c).title));
        if (chosen===c) b.setAttribute('aria-current','true');
        return b;
      }));
      if (!hits.length) {
        const msg=node('div','empty',t('No matches. Try “USB” or “chime”.','没找到，试试“USB”或“声音”。'));
        msg.append(btn('reset',t('Show all cases','显示全部案例'),()=>{
          input.value='';lane=-1;renderList();input.focus();
        }));
        list.append(msg);
      }
    }

    function timeline(c) {
      const data=sample(c.id);
      const box=node('div','scope');
      const top=node('div','scope-head');
      const caption=node('div','caption',t('Sample replay','示例回放'));
      caption.prepend(icon('chart'));
      top.append(caption,node('span','fiction',t('Fictional','虚构事件')+
        (data.trimmed?t(' · Partial',' · 片段不完整'):'')+'   /   ±2 s'));
      const chart=node('div','chart');
      const scale=node('div','scale');
      for (let i=-2;i<=2;i++) scale.append(node('span','tick',(i>0?'+':'')+i+' s'));
      const plot=node('div','plot');
      const markers=node('div','marks');
      const rows=node('div','events');
      const status=node('p','explain');
      status.setAttribute('aria-live','polite');
      function inspect(index) {
        const ev=data.events[index];
        [...rows.children].forEach((row,i)=>{
          row.setAttribute('aria-pressed',i===index);
          markers.children[i].classList.toggle('is-active',i===index);
        });
        const prev=data.events[index-1];
        const ms=prev?ev.ms-prev.ms:ev.ms;
        status.textContent=words(c).clue;
        if (index!==data.index) {
          const detail=prev ? ms===0 ? t('Same timestamp as previous row','与上一条记录时间相同') :
            t(ms+' ms after the previous row','距上一条记录 '+ms+' 毫秒') :
            t(Math.abs(ms)+' ms before the reference','比参照点早 '+Math.abs(ms)+' 毫秒');
          status.textContent=tracks[ev.lane][+zh]+' · '+eventText(ev,zh)+'   /   '+detail;
        }
      }
      data.events.forEach((e,i)=>{
        const mark=node('span','mark');
        mark.dataset.lane=e.lane;
        mark.style.left=((e.ms+2000)/40)+'%';
        mark.setAttribute('aria-hidden','true');
        markers.append(mark);
        const row=btn('event','',()=>inspect(i));
        row.dataset.lane=e.lane;
        const field=node('span','field',tracks[e.lane][+zh]);
        field.prepend(icon(e.lane));
        row.append(node('span','ms',(e.ms>0?'+':'')+e.ms+' ms'),field,node('span','flow',eventText(e,zh)));
        rows.append(row);
      });
      plot.append(markers);
      plot.title=t('Select the nearest event','选择离这里最近的事件');
      plot.onclick=e=>{
        const bounds=plot.getBoundingClientRect();
        const ms=(e.clientX-bounds.left)*4000/bounds.width-2000;
        const index=data.events.reduce((best,p,i)=>
          Math.abs(p.ms-ms)<Math.abs(data.events[best].ms-ms)?i:best,0);
        inspect(index);
      };
      chart.append(plot,scale);
      box.append(top,chart,rows,status);
      if (data.gaps.length) {
        box.append(node('div','gaps',t('Capture gaps','捕获间隔')+'   /   '+data.gaps.join(' s  ·  ')+' s'));
      }
      inspect(data.index);
      return box;
    }
    function renderDetail() {
      const c=chosen, w=words(c);
      const title=node('div','title');
      const imprint=node('div','imprint');
      imprint.dataset.lane=c.lane;
      const meta=node('span','track',tracks[c.lane][+zh]+'   /   '+c.no);
      meta.prepend(icon(c.lane));
      imprint.append(meta,node('span','scene',t('Preset','预设')+' · '+presets[c.preset][+zh]));
      const heading=node('h2','heading',w.title);
      heading.tabIndex=-1;
      title.append(imprint,heading);
      const steps=node('div','steps');
      steps.append(node('h3','minor',t('Check on your PC','在自己的电脑上核对')));
      [w.first,w.second].forEach((s,i)=>{
        const line=node('p','step',s);
        line.prepend(node('span','num',String(i+1)));
        steps.append(line);
      });
      const branch=node('div','branch');
      const question=node('h3','question',w.question);
      const pick=node('div','pick');
      pick.setAttribute('role','group');
      pick.setAttribute('aria-label',w.question);
      const answer=node('div','answer');
      answer.setAttribute('aria-live','polite');
      const share=node('div','share');
      const link=btn('link',t('Copy case link','复制案例链接'),()=>copy(canonical(c,zh),false),'link');
      const copyList=btn('copy',t('Copy checklist','复制排查清单'),()=>copy(pre.textContent,true),'copy');
      const details=node('details','details');
      const pre=node('pre','note');
      const result=node('span','result');
      result.setAttribute('role','status');
      details.append(node('summary','summary',t('Preview Markdown','预览 Markdown')),pre);
      const notice=node('div','notice',t('Links open only the example. Notes and images include the chosen answer, without device events.','链接只打开示例。清单和排查卡带有所选回答，均不含本机事件。'));
      const manual=node('input','manual');
      manual.readOnly=true;
      manual.hidden=true;
      manual.setAttribute('aria-label',t('Public case link','公开案例链接'));
      async function copy(value, note) {
        try {
          await navigator.clipboard.writeText(value);
          result.textContent=note?t('Checklist copied','清单已复制'):t('Link copied','链接已复制');
          manual.hidden=true;
        } catch {
          result.textContent=t('Select and copy below','请手动复制下方内容');
          if (note) {
            details.open=true;
            const range=document.createRange();range.selectNodeContents(pre);
            const sel=window.getSelection();sel.removeAllRanges();sel.addRange(range);
          } else {
            manual.value=value;manual.hidden=false;manual.select();
          }
        }
      }
      function select(index) {
        choice=index;
        [...pick.children].forEach((b,n)=>b.setAttribute('aria-pressed',n===index));
        answer.hidden=index<0;
        answer.replaceChildren();
        if (index>=0) answer.append(node('strong','next',t('Next check','下一步')),node('p','advice',w[outcomes[index]]));
        pre.textContent=checklist(c.id,zh,choice);
        result.textContent='';
        manual.hidden=true;
      }
      labels.forEach((s,i)=>pick.append(btn('response',s[+zh],()=>select(i),['check','close','none'][i])));
      select(choice);
      branch.append(question,pick,answer);
      const actions=node('div','actions');
      const card=btn('copy',t('Case image','排查卡'),()=>{
        const canvas=caseImage(c.id,zh,choice);
        const modal=node('dialog','dialog');
        const title=node('h3','card-title',t('Share a case','分享排查卡'));
        modal.setAttribute('aria-label',title.textContent);
        canvas.setAttribute('role','img');
        canvas.setAttribute('aria-label',pre.textContent);
        const note=node('p','card-note',t('The QR code opens only the public example.','扫码只会打开这篇公开案例。'));
        note.setAttribute('role','status');
        const actions=node('div','card-actions');
        const done=btn('response',t('Back','返回'),()=>modal.close(),'close');
        const png=new Promise(resolve=>canvas.toBlob(resolve,'image/png'));
        const save=btn('copy',t('Save PNG','保存 PNG'),async()=>{
          const blob=await png;
          if (!blob) { note.textContent=t('Image unavailable','未能生成图片');return; }
          const a=document.createElement('a');
          a.href=URL.createObjectURL(blob);
          a.download='LastBlip-'+c.no+'-'+(zh?'zh':'en')+'.png';
          a.click();
          setTimeout(()=>URL.revokeObjectURL(a.href),30000);
          note.textContent=t('PNG ready','图片已生成');
        },'photo');
        save.classList.add('bk-save');
        const copyPng=btn('link',t('Copy image','复制图片'),async()=>{
          try {
            await navigator.clipboard.write([new ClipboardItem({'image/png':png})]);
            note.textContent=t('Image copied','图片已复制');
          } catch {
            note.textContent=t('Clipboard unavailable. Save the PNG instead.','无法写入剪贴板，请点「保存 PNG」。');
          }
        },'copy');
        copyPng.hidden=!navigator.clipboard?.write || !window.ClipboardItem;
        actions.append(copyPng,save,done);
        modal.append(title,canvas,note,actions);
        modal.addEventListener('close',()=>{modal.remove();card.focus({preventScroll:true});});
        share.append(modal);
        modal.showModal();
      },'photo');
      card.classList.add('bk-card');
      actions.append(link,copyList,card,result);
      share.append(actions,manual,notice,details);
      const related=byId(c.related);
      const foot=node('div','foot');
      const next=btn('related',t('See also','另查')+'  ·  '+name(related),()=>open(related));
      next.append(icon('next'));
      const source=node('a','source',t('Background','问题背景'));
      source.href=c.source;source.target='_blank';source.rel='noopener noreferrer';
      source.append(icon('open'));
      foot.append(next,source);
      pane.replaceChildren(title,timeline(c),steps,branch,share,foot);
    }
    function show(Chinese,id) {
      // Preserve the current task across a language change. Search text
      // stays in memory and never becomes part of the canonical case URL.
      const prior=chosen && zh!==Chinese && (!id || id===chosen.id) ?
        {q:input.value,lane,expanded:nav.classList.contains('is-open'),top:list.scrollTop} : null;
      zh=Chinese;
      const target=byId(id)||lastBlipCases[0];
      if (chosen!==target) choice=-1;
      chosen=target;
      lane=prior?.lane??-1;
      const head=node('div','head');
      const heading=node('h1','name',t('Windows casebook','Windows 异常排查案例库'));
      heading.prepend(icon('book'));
      head.append(heading,node('p','intro',t('Pick a symptom, inspect a fictional replay and choose what happened on your PC.',
        '按症状查找，跟着虚构回放一步步核对。')));
      const grid=node('div','grid');
      nav=node('div','nav');
      const tools=node('div','tools');
      const index=node('span','index',t('Browse by symptom','按症状查找'));
      count=node('span','count');
      count.setAttribute('role','status');
      tools.append(index,count);
      const searchbox=node('div','search');
      input=node('input','query');
      input.type='search';
      input.maxLength=80;
      input.autocomplete='off';
      input.spellcheck=false;
      input.placeholder=t('Search “chime”, “USB”…','搜“掉桌面”“外放”“断连”…');
      input.setAttribute('aria-label',t('Search cases','搜索案例'));
      input.value=prior?.q||'';
      input.oninput=renderList;
      input.onkeydown=e=>{
        if (e.isComposing) return;
        if (e.key==='ArrowDown') { e.preventDefault();list.querySelector('.bk-item')?.focus(); }
        if (e.key==='Enter') { e.preventDefault();list.querySelector('.bk-item')?.click(); }
        if (e.key==='Escape') { input.value='';renderList(); }
      };
      searchbox.append(icon('find'),input);
      filter=node('div','filters');
      filter.setAttribute('role','group');
      filter.setAttribute('aria-label',t('Filter track','轨道筛选'));
      list=node('div','list');
      list.onkeydown=e=>{
        if(e.isComposing || e.altKey || e.ctrlKey || e.metaKey) return;
        const row=e.target.closest('.bk-item');
        if(!row) return;
        const next=e.key==='ArrowDown'?row.nextElementSibling||row:
          e.key==='ArrowUp'?row.previousElementSibling||input:e.key==='Escape'?input:
          e.key==='Home'?list.firstElementChild:e.key==='End'?list.lastElementChild:null;
        if(next){ e.preventDefault();next.focus(); }
      };
      nav.append(tools,searchbox,filter,list);
      pane=node('div','pane');
      toggle=btn('toggle',t('Search all cases','查找全部案例'),()=>{
        expand(!nav.classList.contains('is-open'));
        if (nav.classList.contains('is-open')) input.focus();
      },'find');
      toggle.append(node('span','total'),icon('more'));
      expand(prior ? prior.expanded : !id);
      grid.append(nav,pane);
      host.replaceChildren(head,toggle,grid);
      renderList();
      if(prior) list.scrollTop=prior.top;
      renderDetail();
    }
    return {show, current:()=>chosen,
      focusSearch:()=>{expand(true);input.focus();input.select();},
      clear:()=>{host.replaceChildren();chosen=null;choice=-1;input=list=filter=nav=toggle=pane=count=null;}};
  }
  return {mount, byId, canonical, sample, suggest, checklist, search};
})();

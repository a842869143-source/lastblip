'use strict';
// Run after build.ps1 -Test. Exercise production reader code without a browser
// or package install. All file contents, names and events in this test are fixtures.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const read = path => fs.readFileSync(path,'utf8').replace(/\r\n/g,'\n');
const fixtures = name => read('build/'+name+'.tsv').trim().split('\n').map(line=>line.split('\t'));
const html = read('web/LastBlip-Replay.html');
const site = read('docs/index.html');
const shared = read('docs/handoff.js').trim();
const codec = html.match(/<script id="codec">([\s\S]+?)<\/script>/)[1];
const api = {TextDecoder};
const {ReplayTools:tools,ReportSet:sets} = vm.runInNewContext(codec+'\n;({ReplayTools,ReportSet})',api);
for (const [,script] of html.matchAll(/<script[^>]*>([\s\S]*?)<\/script>/g)) new vm.Script(script);
assert.ok(codec.includes(shared));
assert.ok(html.includes(read('docs/handoff.css').trim()));
const ids=[...html.split('<body>')[1].split('<script')[0].matchAll(/\bid="([^"]+)"/g)].map(m=>m[1]);
assert.equal(ids.length,new Set(ids).size,'unique reader control IDs');
for (const file of ['web/report-set.js','web/report-set.css','docs/interval.js','docs/interval.css'])
  assert.ok(html.includes(read(file).trim()),file+' embedded in the offline reader');
assert.ok(!/ReportSet|report-set\.(js|css)/.test(site));
assert.ok(!/innerHTML|fetch\(|sendBeacon|localStorage|sessionStorage|clipboard\.read|\.name\b/.test(read('web/report-set.js')));
assert.ok(site.includes('href="handoff.css"') && site.includes('src="handoff.js"'));
assert.ok(site.indexOf('src="handoff.js"')<site.indexOf('src="demo.js"'));
assert.ok(!/(?:innerHTML|XMLHttpRequest|fetch\(|sendBeacon|localStorage|sessionStorage|clipboard\.read)/i.test(shared));
assert.ok(!/type=["']file|readReplayFiles|parseSlice\(|\.arrayBuffer\(|FileReader|dataTransfer/i.test(site+shared+read('docs/demo.js')));
assert.ok(!/\blocation\.(?:hash|search|href)\b/.test(html),'never inspect reader URL for replay data');
for (const name of ['lastblip-replay','lastblip-language']) {
  const marker='<meta name="'+name+'" content="">';
  assert.equal(html.split(marker).length,2,marker);
}
const a='LB1DN1/-340FAB/0FBA/460OAB';
const b='LB23:600.599.601:LB1DN1/-420FAB/0FBA';
const ab='LB3RO:'+a+':'+b.split(':').pop();
const dense='LB27:512.512.512.512.512.512.512:LB1RT4/-2000K-A/-1700OAB/-1500P-S/-1100FAB/0FBA/1020OBA/1300J-A/1820P-X/2000FAE';
const sameTime='LB1DN1/0FAB/0FBA/0P-S';
for (const code of [a,b,ab,dense,sameTime]) {
  assert.ok(api.exactReplay(code));
  for (const value of [' '+code,code+'\n',code+'\r',code+'\0',code+' ',code+'#en',code+'\n'+code,
    'Title\n'+code,'LB2'+code,'#'+code,code+'<br>',code+'"',code+'='.repeat(256)]) assert.equal(api.exactReplay(value),false);
}
for (const value of [null,undefined,false,{},0,'',[],a+'\n'+b]) assert.equal(api.exactReplay(value),false);
assert.equal(tools.codeFor(api.parseSlice(sameTime)),sameTime);
assert.ok(tools.report(api.parseSlice(sameTime),false).includes('| **0 ms** | Focus | App B → App A |'));
for (const value of [a+'\n'+b+'\n'+a,'Report\n'+a+'\n'+ab,'  '+a+'  \n\n'+b]) {
  assert.equal(api.parseSlice(value),null);
  assert.equal(api.parsePair(value),null);
}
assert.equal(api.parseSlice('private\0\n'+a),null);
console.log('PASS: offline metadata, isolated public demo, strict one-line prefill and equal-time selection.');

function file(contents,name='PRIVATE-NAME.txt') {
  const bytes=typeof contents==='string'?new TextEncoder().encode(contents):contents;
  return {name,size:bytes.length,arrayBuffer:async()=>bytes.buffer};
}
async function imported(files,expected) {
  const result=await api.readReplayFiles(files);
  assert.equal(JSON.stringify(result),JSON.stringify({code:expected}));
}
async function rejected(files,reason) {
  const result=await api.readReplayFiles(files);
  assert.equal(JSON.stringify(result),JSON.stringify(typeof reason==='string'?{error:reason}:reason));
}
async function checkSets() {
  const usb=JSON.parse(html.match(/const sampleSet=(\[[^\]]+\])/)[1]).join('\n');
  const demo=sets.parse(usb);
  assert.equal(demo.primary,2);
  assert.equal(demo.hits[2],3);
  assert.equal(demo.rows[3][2],null);
  assert.equal(sets.suggest(demo,0,2),2);
  assert.equal(sets.suggest(demo,3,2),2);
  assert.equal(sets.eventIndex(demo,2,1),2,'same-ms sound is distinct from the USB trigger');
  assert.equal(sets.eventIndex(demo,2,2),0,'an event before the trigger can be selected');
  assert.ok(sets.report(demo,false).insight.includes('1 before, 2 after, 1 unknown'));
  assert.ok(sets.report(demo,true).markdown.includes('| 4\\* | ? | ? | ? | ? |'));
  const windows=fixtures('report-sets'), counts=new Set(), triggers=new Set();
  const decode=s=>Buffer.from(s,'base64').toString('utf8');
  let inspected=0,sampleMatched=false;
  for (const [source,en,zh,suggested] of windows) {
    const raw=decode(source);
    if (raw===usb) sampleMatched=true;
    const one=raw.split('\n');
    const group=sets.parse('  '+one.join('\r\n')+'\n');
    counts.add(group.clips.length);
    triggers.add(group.trigger);
    assert.ok(sets.looksLikeSet(raw));
    assert.ok(!group.code.includes('LB2') && !group.clips.some(c=>c.rhythm));
    assert.equal(group.code,one.map(c=>c.split(':').pop()).join('\n'));
    assert.equal(api.parseSlice(raw),null);
    assert.equal(api.parsePair(raw),null);
    assert.ok(!api.exactReplay(raw));
    const files=one.map((code,i)=>i%2 ?
      file('\ufeffPRIVATE\r\n'+code+'\r\n','PRIVATE.MD') :
      file(tools.report(api.parseSlice(code),!!(i%3)),'PRIVATE.txt'));
    await imported(files,group.code);
    await imported(files.slice().reverse(),group.code.split('\n').reverse().join('\n'));
    for (const [lang,expected] of [[false,en],[true,zh]]) {
      const text=sets.report(group,lang).markdown;
      assert.equal(text,decode(expected));
      assert.ok(!/LB[123]|PRIVATE/.test(text));
    }
    const b=group.clips.length-1, a=sets.suggest(group,b,group.primary);
    assert.equal(sets.pairFor(group,a,b,group.primary).code,suggested);
    for (let i=0;i<group.clips.length;i++) for (let lane=0;lane<4;lane++) {
      const other=sets.suggest(group,i,lane);
      assert.notEqual(other,i);
      const pair=sets.pairFor(group,other,i,lane);
      assert.equal(pair.right.slice,group.clips[i]);
      assert.ok(api.exactReplay(pair.code));
      const chosen=sets.eventIndex(group,i,lane), {events,index}=group.clips[i];
      const ms=group.rows[i][lane];
      assert.equal(pair.right.offsets[lane],ms);
      if (ms===null) assert.equal(chosen,index);
      else {
        assert.notEqual(chosen,index);
        assert.equal(events[chosen].lane,lane);
        assert.equal(events[chosen].ms,ms);
        if(group.trigger==='R') assert.notEqual(events[chosen],api.tripAt(events,events[index])[0]);
      }
      inspected++;
    }
  }
  assert.ok(sampleMatched,'same four USB clips in both viewers');
  assert.equal(counts.size,6);
  assert.equal(triggers.size,5);
  console.log('PASS: '+windows.length+' Windows report sets, bilingual Markdown, suggested pairs and '+inspected+' table cells.');

  const wrong='LB1DN0/0K-A',local=a.replace('DN','RN'),unusable='LB1DN0/0J-A';
  for (const [raw,issue] of [
    [[a,'',b],{error:'single',number:2}],
    [[a,ab,b],{error:'single',number:2}],
    [['LB4','PRIVATE',a],{error:'single',number:1}],
    [['PRIVATE',a,b],{error:'single',number:1}],
    [[a,unusable,b],{error:'unsupported',number:2}],
    [[a,b,wrong],{error:'trigger',expected:'R',number:3}],
    [[a,local,wrong],{error:'source',number:2}],
    [[a,a,a,a,a,a,a,a,a],{error:'many'}]
  ]) {
    const input=raw.join('\n');
    assert.equal(sets.parse(input),null);
    assert.equal(api.parseSlice(input),null);
    assert.equal(api.parsePair(input),null);
    assert.equal(JSON.stringify(sets.scan(input)),JSON.stringify(issue));
    for (const zh of [false,true]) {
      const message=sets.errorText(issue,zh,false);
      assert.ok(message.length && !message.includes('PRIVATE'));
      if (issue.number) assert.ok(message.startsWith(zh?'第 '+issue.number+' 段':'Clip '+issue.number));
    }
  }
  for (const raw of [null,undefined,3,{},a,a+'\n'+b,usb+'\0',' '.repeat(2049)+usb])
    assert.equal(sets.parse(raw),null);
  const dup=sets.parse([a,a,b].join('\n'));
  assert.ok(dup.duplicates && sets.report(dup,false).markdown.includes('Identical clips counted separately.'));
  await imported([file(a),file(a),file(b)],dup.code);
  await rejected([file(usb)],'code');
  await rejected([file(a),file(b),file(wrong)],{error:'trigger',expected:'R',number:3});
  await rejected([file(a),file(local),file(ab)],{error:'source',number:2});
  await rejected([file(unusable),file(a),file(b)],{error:'unsupported',number:1});
  await rejected(Array(9).fill(file(a)),{error:'many'});
  for (const invalid of [file(ab),file(a,'bad.html'),file(a+'\n'+b),file(usb),
    file(' '.repeat(2049)+a),file(new Uint8Array([0xff])),file('private\0\n'+a)])
    await rejected([file(a),invalid,file(b)],{error:'single',number:2});
  let reads=0;
  const counted=()=>({...file(a),arrayBuffer:async()=>{reads++;return new TextEncoder().encode(a).buffer;}});
  const stale=await api.readReplayFiles([counted(),counted(),counted()],()=>reads===0);
  assert.ok(stale.error && reads===1,'a newer drop stops further reads');
  console.log('PASS: input order, earliest errors, size limits, stale reads, duplicate and partial evidence.');
}
async function main() {
  const samples=[...fixtures('replay-cases'),...fixtures('spacing-cases'),[dense],[sameTime]];
  let longest=0,checked=0;
  for (const [code] of samples) {
    const slice=api.parseSlice(code);
    const anchor=slice.events[slice.index];
    for (let mask=0;mask<16;mask++) {
      const view=tools.restrict(slice,mask,true);
      const expected=slice.events.filter(e=>e.lane===anchor.lane || (mask & (1<<e.lane)));
      assert.equal(view.events.length,expected.length);
      assert.equal(view.events[view.index].ms,0);
      assert.equal(view.events[view.index].lane,anchor.lane);
      assert.equal(view.events[view.index].type,anchor.type);
      assert.equal(view.demo,slice.demo);
      assert.equal(view.trimmed,slice.trimmed || expected.length!==slice.events.length);
      const reduced=tools.codeFor(view);
      assert.equal(tools.codeFor(api.parseSlice(reduced)),reduced);
    }
    assert.equal(tools.codeFor(slice),code);
    for (const zh of [false,true]) {
      const text=tools.report(slice,zh);
      assert.equal(text.split('\n').pop(),code);
      assert.equal(tools.codeFor(api.parseSlice(text)),code);
      assert.ok(text.length<=2048);
      assert.ok(!text.includes('PRIVATE'));
      assert.equal(text.includes(zh?'记录不完整。':'Partial record.'),slice.trimmed);
      await imported([file(text,'report.md')],code);
      longest=Math.max(longest,text.length);
      checked++;
      if (slice.rhythm) {
        const stripped=tools.report(slice,zh,false);
        const inner=code.split(':').pop();
        assert.equal(tools.codeFor(slice,false),inner);
        assert.equal(stripped,tools.report(api.parseSlice(inner),zh));
        await imported([file(stripped)],inner);
        checked++;
      }
    }
  }
  for (const [code] of fixtures('pair-cases')) {
    const pair=api.parsePair(code);
    assert.equal(tools.forPair(pair),code);
    for (const zh of [false,true]) {
      const text=api.pairMarkdown(pair,code,zh);
      await imported([file(text)],code);
      checked++;
    }
  }
  console.log('PASS: '+checked+' masked file round trips including gap removal, longest single report '+longest+' characters.');
  const notes='\uFEFFPRIVATE-TITLE <b>user</b>\r\n';
  await imported([file(notes+a+'\r\n','报告.MD')],a);
  await imported([file(notes+ab,'A.TXT')],ab);
  await imported([file(notes+a),file(notes+b)],ab);
  await imported([file(a+'\r\n'+b)],ab);
  await imported([file(tools.report(api.parseSlice(a),false),'en.md'),file(tools.report(api.parseSlice(b),true),'zh.md')],ab);
  await imported([file('x'.repeat(2047-a.length)+'\n'+a)],a);
  await rejected([file('x'.repeat(2048-a.length)+'\n'+a)],'size');
  await rejected([file(a,'other.png')],'type');
  await rejected([file(a,'report.txt.exe')],'type');
  await checkSets();
  await rejected([],'type');
  await rejected([file(new Uint8Array([0xff,0xfe,0x80]))],'encoding');
  await rejected([file('x\0y\n'+b)],'encoding');
  await rejected([file('PRIVATE\n<img>')],'code');
  await rejected([file('')],'code');
  await rejected([file('Report\n'+a+'\n'+b)],'code');
  await rejected([file(ab),file(a)],'pair');
  await rejected([file(a),file(b.replace('DN','RN'))],'pair');
  await rejected([file(a),file('LB1DN0/0K-A')],'pair');
  await rejected([file(a+'\n'+b),file(b)],'pair');
  await rejected([{name:'big.txt',size:8193,arrayBuffer(){throw Error('never read oversized input');}}],'size');
  await rejected([{name:'error.txt',size:4,arrayBuffer(){throw Error('PRIVATE');}}],'read');
  console.log('PASS: UTF-8, BOM, CRLF, paired files, size, mismatched triggers, mixed demos and invalid inputs.');

  const windows=fixtures('file-cases');
  assert.ok(windows.length>=30);
  const fourTrack=api.parseSlice('LB23:600.599.601:LB1RN4/-1320K-A/-960OAB/-740P-S/-420FAB/0FBA');
  const masks=new Set();
  for (let mask=0;mask<16;mask++) for (const gaps of [false,true]) {
    const code=tools.codeFor(tools.restrict(fourTrack,mask,gaps));
    assert.ok(windows.some(row=>row[0]===code),code);
    masks.add(code);
  }
  assert.equal(masks.size,16);
  // A removed sound can shift app labels. USB and output keep separate
  // namespaces. System and shared-session labels must remain special.
  const mixed=api.parseSlice('LB1RN2/-520P-A/-420FBC/0FCB/20OCD/24J-D/40P-X');
  assert.equal(tools.codeFor(tools.restrict(mixed,0)),'LB1RT1/-420FAB/0FBA');
  assert.equal(tools.codeFor(tools.restrict(mixed,12)),'LB1RT1/-420FAB/0FBA/20OAB/24J-A');
  const special=api.parseSlice('LB1RN3/-620FGH/-400P-X/-300P-S/0P-H/3P-G');
  assert.equal(tools.codeFor(tools.restrict(special,0)),'LB1RT2/-400P-X/-300P-S/0P-A/3P-B');
  assert.equal(tools.codeFor(tools.restrict(api.parseSlice(sameTime),0)),'LB1DT1/0FAB/0FBA');
  console.log('PASS: '+(samples.length*16)+' track masks, 16 distinct Windows outputs and independent alias maps.');
  for (const [code,en,zh] of windows) {
    const slice=api.parseSlice(code);
    for (const [chinese,encoded] of [[false,en],[true,zh]]) {
      const markdown=Buffer.from(encoded,'base64').toString('utf8');
      assert.equal(tools.report(slice,chinese),markdown,code);
      await imported([file(markdown,'windows.md')],code);
    }
  }
  console.log('PASS: '+(2*windows.length)+' Windows Markdown reports match the shared browser writer byte for byte.');
  for (const lang of ['en','zh']) for (const version of ['LB1','LB2','LB3']) {
    const stem='build/file-fixtures/'+version+'-'+lang;
    const code=read(stem+'.txt'),md=read(stem+'.md'),portable=read(stem+'.html');
    assert.ok(api.exactReplay(code) && code.startsWith(version));
    assert.ok(portable.includes('<meta name="lastblip-replay" content="'+code+'">'));
    assert.ok(portable.includes('<meta name="lastblip-language" content="'+lang+'">'));
    await imported([file(code)],code);
    await imported([file(md,'saved.md')],code);
    const pair=api.parsePair(code);
    assert.equal(md,pair?api.pairMarkdown(pair,code,lang==='zh'):tools.report(api.parseSlice(code),lang==='zh'));
  }
  console.log('PASS: six Windows exports in all three formats, with language and code metadata.');
}
main().catch(error=>{console.error(error);process.exitCode=1;});

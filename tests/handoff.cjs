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
const tools = vm.runInNewContext(codec+'\n;ReplayTools',api);
for (const [,script] of html.matchAll(/<script[^>]*>([\s\S]*?)<\/script>/g)) new vm.Script(script);
assert.ok(codec.includes(shared));
assert.ok(html.includes(read('docs/handoff.css').trim()));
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
  assert.equal(JSON.stringify(result),JSON.stringify({error:reason}));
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
  await rejected([file(a),file(a),file(b)],'type');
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

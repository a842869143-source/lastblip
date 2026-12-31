'use strict';
// Optional cross-check. Run after build.ps1 -Test. Uses Node's built-ins only.
const fs = require('node:fs');
const assert = require('node:assert/strict');
const vm = require('node:vm');
const html = fs.readFileSync('web/LastBlip-Replay.html', 'utf8');
const codec = html.match(/<script id="codec">([\s\S]+?)<\/script>/)[1];
const rules = fs.readFileSync('docs/brief.js','utf8').replace(/\r/g,'').trim();
assert.ok(codec.replace(/\r/g,'').includes(rules), 'offline reader and demo must run the same rules');
const api = {};
vm.runInNewContext(codec, api);
const measurement=vm.runInNewContext('Interval',api);
for(const name of ['interval.js','interval.css']) {
    const script=fs.readFileSync('docs/'+name,'utf8').replace(/\r/g,'').trim();
    assert.ok(html.replace(/\r/g,'').includes(script),'shared measurement '+name);
}
const spans=fs.readFileSync('build/intervals.tsv','utf8').trim().split(/\r?\n/);
assert.ok(spans.length>=104);
for (const line of spans) {
    const [code,a,b,delta,inside,counts,peers,partial,...reports]=line.split('\t');
    const page=api.parseSlice(code);
    assert.ok(page,code);
    const span=measurement.measure(page,+a,+b);
    assert.deepEqual([span.delta,span.between,span.counts.join(','),span.peers,+span.partial],
        [+delta,+inside,counts,+peers,+partial],code);
    for(const zh of [false,true]) {
        const text=measurement.markdown(span,zh);
        assert.equal(text,Buffer.from(reports[+zh],'base64').toString('utf8').replace(/\r/g,''),code);
        assert.doesNotMatch(text,/LB\d|\.exe|<script|https?:/);
    }
    for (const index of [+a,-1,1.3,'0',page.events.length]) assert.equal(measurement.measure(page,+a,index),null);
}
console.log('PASS: '+spans.length+' Windows intervals and '+2*spans.length+' bilingual Markdown measurements.');
const pairedRules = fs.readFileSync('docs/pair.js','utf8').replace(/\r/g,'').trim();
assert.ok(codec.replace(/\r/g,'').includes(pairedRules),'same A/B presentation and arithmetic');
const pairs=fs.readFileSync('build/pair-cases.tsv','utf8').trim().split(/\r?\n/);
assert.ok(pairs.length>=50);
for(const line of pairs){
    const [code,...expected]=line.split('\t');
    const pair=api.parsePair(code);
    assert.ok(pair,code);
    const actual=[];
    for(const zh of [false,true]){
        const view=api.pairSummary(pair,zh);
        actual.push(view.headline,view.basis,view.scope,...view.times.flat());
        const report=api.pairMarkdown(pair,code,zh);
        assert.equal(api.parsePair(report).code,code);
        assert.ok(report.length<=2048 && !report.includes('LB2'));
    }
    assert.deepEqual(actual,expected,code);
    for(const bad of [code+':',code.replace('LB3','LB3X'),code.replace('LB1',' LB1'),
        code.replace('LB1','LB20:4:LB1'),code.replace(/LB3../,'LB3XU'),code+'<svg>',code+'\nwrong'])
        assert.equal(api.parsePair(bad),null,bad);
    assert.equal(api.parseSlice(code),null);
}
for(const bad of [undefined,[],null,7,{},'','LB3DF:LB1RN0/0F-A:LB1RN0/0FAB',
    'LB3RO:LB1DN0/0FAB/150FBA:LB1DN1/-100FAB/0FBA','LB3KS:LB1RN0/0K-A:LB1DN0/0K-A',
    'LB3PF:LB1RN0/0P-S:LB1RN0/0K-A','LB3RF:LB1RN1/-10F-A/0FAB:LB1RN1/-2FAB/0FBA'])
    assert.equal(api.parsePair(bad),null);
console.log('PASS: '+pairs.length+' Windows A/B pairs in both languages, Markdown round trips and rejection tests.');
assert.ok(html.replace(/\r/g,'').includes(fs.readFileSync('docs/pair.css','utf8').replace(/\r/g,'').trim()),
    'demo and reader use the same comparison ruler');
for (const code of ['LB1DN1/-340FAB/0FBA/460OAB','LB22:600.599.601:LB1DN1/-340FAB/0FBA/460OAB']) {
    const combined=api.parsePair(code+'\r\nLB1DN1/-420FAB/0FBA');
    assert.equal(combined.code,'LB3RO:LB1DN1/-340FAB/0FBA/460OAB:LB1DN1/-420FAB/0FBA');
    assert.equal(api.parsePair(code+'\nLB1DN0/0K-A'),null);
    assert.equal(api.parsePair(code+'\nLB1RN1/-420FAB/0FBA'),null);
}

const imports=fs.readFileSync('build/pair-imports.tsv','utf8').trim().split(/\r?\n/);
let compatible=0;
for(const line of imports){
    const [a,b,expected,en,zh]=line.split('\t');
    const pair=api.parsePair(a+'\r\n'+b);
    if(expected==='-'){
        assert.equal(pair,null,line);
        continue;
    }
    assert.equal(pair?.code,expected);
    for (const [lang,blob] of [[false,en],[true,zh]])
        assert.equal(api.pairMarkdown(pair,pair.code,lang),Buffer.from(blob,'base64').toString('utf8'));
    compatible++;
}
assert.ok(compatible>100 && imports.length-compatible>100);
console.log('PASS: '+imports.length+' old-code combinations matched Windows, including '+compatible+' bilingual reports.');
const examples = [...html.matchAll(/'((?:LB2[0-7]:[0-9.]+:)?LB1DN[^']+)'/g)].map(m => m[1]);
assert.equal(examples.length, 4);
for (const example of examples) assert.ok(api.parseSlice(example).demo);
assert.ok(api.parseSlice(examples[0]).rhythm.regular);
const cases = fs.readFileSync('build/replay-cases.tsv', 'utf8').trim().split(/\r?\n/);
assert.equal(cases.length, 300);
for (const row of cases) {
    const [code, count, duration, ...expected] = row.split('\t');
    const data = api.parseSlice(code);
    assert.ok(data, code);
    assert.equal(data.events.length, +count);
    const results = [false,true].flatMap(zh => {
        const b = api.automaticBrief(data.events,data.index,zh,data.trimmed);
        return [b.observation,b.check,b.limit];
    });
    assert.deepEqual(results,expected,'bilingual summary mismatch for '+code);
    assert.equal(data.events[data.index].ms, 0);
    assert.equal(data.trimmed, code[4] === 'T');
    assert.equal(data.demo, code[3] === 'D');
    assert.equal(data.rhythm, null);
    const trip = api.tripAt(data.events, data.events[data.index]);
    assert.equal(trip ? String(trip[1].ms - trip[0].ms) : 'none', duration);
    assert.equal(api.parseSlice('Summary\r\n' + code + '\r\n').events.length, +count);
    for (const bad of [code.replace('LB1','LB2'), code + '<img>', code + '/2001O-A', code + '/-3000K-A']) {
        assert.equal(api.parseSlice(bad), null);
    }
}
const series = fs.readFileSync('build/spacing-cases.tsv','utf8').trim().split(/\r?\n/);
assert.equal(series.length,400);
for (const entry of series) {
    const [code,count,typical,regular] = entry.split('\t');
    const page = api.parseSlice('LastBlip report\r\n' + code + '\r\n');
    assert.ok(page,code);
    assert.equal(page.rhythm.count,+count);
    assert.equal(page.rhythm.typical,+typical);
    assert.equal(page.rhythm.regular,regular === '1');
    assert.equal(page.rhythm.example,+code[3]);
    assert.equal(page.rhythm.gaps.join('.'),code.split(':')[1]);
    assert.equal(page.events.length,2);
    assert.equal(api.tripAt(page.events,page.events[page.index])[0].ms,-420);
    assert.equal(api.parseSlice('LB21:4:'+code),null);
}
for (const prefix of ['LB20:', 'LB20:0:', 'LB21:4.030:', 'LB20:3:', 'LB28:100:', 'LB20:3601:',
    'LB20:2000.2000:', 'LB20:400.900.100.500.60.70.50.500:', 'LB20:50.:', 'LB2a:100:',
    'LB20:à:', 'LB20:10:LB21:30:', 'LB20:9.99.-8:', 'LB20:44<script>:', 'LB23:500.500:']) {
    assert.equal(api.parseSlice(prefix+'LB1RN0/0P-A'),null);
}
assert.equal(api.parseSlice('LB21:3600:LB1DN0/0P-A').rhythm.typical,3600);
for (const bad of [null, '', 'LB1RN9/0P-A', 'LB1RN0/0P-Z', 'LB1RN0/-0P-A', 'LB1RN0/0FAA',
    'LB1RN0/0O--','LB1RN0/0K-S','LB1RN0/0F-X','LB1RN1/5P-A/0J-B','LB1RN0/0PAB',
    'LB1RN0/0J-A'.padStart(2049,'x')]) {
    assert.equal(api.parseSlice(bad),null);
}
assert.ok(!html.includes('innerHTML'));
assert.ok(html.includes("connect-src 'none'"));
assert.ok(!/(<script[^>]+src=|fetch\(|XMLHttpRequest|localStorage|sessionStorage|sendBeacon)/i.test(html));
console.log('PASS: 600 automatic summaries, 300 LB1 clips and 400 LB2 series matched Windows exports. 4 demos and negative cases passed.');

// GitHub serves case-sensitive paths even when the local Windows checkout does not.
const path = require('node:path').posix;
const site = fs.readFileSync('docs/index.html','utf8');
const demoUrl = new URL(site.match(/<meta property="og:url" content="([^"]+)"/)[1]);
const artwork = new URL('images/', demoUrl).href;
function checkGuide(file) {
    const guide = fs.readFileSync(file, 'utf8');
    const links = guide.matchAll(/(?:\b(?:href|src|srcset)="|\]\()([^"()\s]+)/g);
    for (const [, link] of links) {
        const hosted = link.startsWith(artwork);
        if (!hosted && /^(https?:|#)/.test(link)) continue;
        const target = hosted
            ? path.join('docs/images', link.slice(artwork.length).split('?')[0])
            : path.join(path.dirname(file), link.split('#')[0]);
        let dir = '.';
        for (const entry of target.split('/')) {
            assert.ok(entry !== '..' && fs.readdirSync(dir).includes(entry), file + ' -> ' + link);
            dir = path.join(dir, entry);
        }
        assert.ok(fs.statSync(dir).isFile(), target);
    }
    const codes = guide.match(/^LB[123].+$/gm) || [];
    for (const code of codes) assert.ok((api.parseSlice(code) || api.parsePair(code))?.demo, file + ' -> ' + code);
    return codes;
}
for (const [en, zh] of [['README.md','README.zh-CN.md'], ['docs/cases.md','docs/cases.zh-CN.md']]) {
    const codes = checkGuide(en);
    assert.ok(codes.length > 0, en);
    assert.deepEqual(checkGuide(zh), codes);
}
for (const lang of ['en','zh']) {
    const share=fs.readFileSync('docs/images/share-mobile-'+lang+'.svg','utf8');
    const code=share.match(/>\s*(LB1[^<]+)</)[1];
    const sample=api.parseSlice(code);
    assert.ok(sample.demo && sample.trimmed && sample.events.length===2);
    assert.equal(sample.events[sample.index].ms,0);
}
console.log('PASS: links, image variants and bilingual replay codes in both READMEs and case guides.');

// The public demo offers only named samples. The offline reader accepts user input.
const demo = fs.readFileSync('docs/demo.js','utf8');
const samples = [...demo.matchAll(/id: '([a-z]+)', code: '([^']+)'/g)];
assert.deepEqual(samples.map(([,id])=>id), ['switch','repeat','usb','sound']);
assert.deepEqual(samples.map(([,id,code])=>code).sort(), [...examples].sort());
for (const [,id,code] of samples) {
    const parsed = api.parseSlice(code);
    assert.ok(parsed.demo, id);
    assert.ok(parsed.events.every(e=>e.ms % 10 === 0), id);
}
// Test the same fixture trigger rules and link allowlist that run in the demo.
const triggerMath = demo.slice(demo.indexOf('const switches ='),demo.indexOf('function bookTitle('));
const online = {};
vm.runInNewContext(triggerMath,online);
const masks = [...demo.matchAll(/\{mask:(\d+), name:/g)].map(m=>+m[1]);
assert.deepEqual(masks,[7,1,8,2,6]);
for (let i=0;i<=15;i++) assert.equal(online.readFlags(online.selectedFlags(i)),i);
for (const invalid of ['', 'usb,usb','usb,unknown','none,usb','FOCUS','x','sound,output,','%3Cimg%3E'])
    assert.equal(online.readFlags(invalid),null);
for(const invalid of ['on=','on=bad&measure=2-3','on=usb&','on=usb,usb','measure=2-2','measure=10-2',
    'measure=0-3','measure=1-2&on=focus','measure=1-3&secret=x','measure=LB1DN0/0P-A','<svg>'])
    assert.equal(online.readOptions(invalid),null);
for(let mask=0;mask<=15;mask++) {
    const parsed=online.readOptions('on='+online.selectedFlags(mask)+'&measure=5-1');
    assert.equal(parsed.flags,mask);
    assert.deepEqual(Array.from(parsed.range),[4,0]);
}
const counts = {switch:[3,1,1,1,2], repeat:[1,1,0,0,0], usb:[2,0,0,1,2], sound:[0,0,1,0,0]};
for (const [,id,code] of samples) {
    const {events}=api.parseSlice(code);
    assert.deepEqual(masks.map(m=>online.matchTriggers(events,m).length),counts[id]);
}
console.log('PASS: five preset masks on four examples, all trigger combinations and fragment validation.');
// A comparison requires four explicit native exports, never inferred events.
const aligned = fs.readFileSync('build/aligned-cases.txt','utf8').trim().split(/\r?\n/);
const extra = [...demo.match(/const repeated = \[([\s\S]*?)\];/)[1].matchAll(/'(LB2[^']+)'/g)].map(m=>m[1]);
assert.deepEqual([...extra,samples[1][2]],aligned);
assert.equal(aligned.length,4);
for (const [i,code] of aligned.entries()) {
    const view=api.parseSlice(code);
    assert.ok(view.demo && !view.trimmed && view.rhythm.regular);
    assert.equal(view.rhythm.example,i);
    assert.equal(view.events[view.index].ms,0);
    const trip=api.tripAt(view.events,view.events[view.index]);
    assert.equal(trip[1].ms-trip[0].ms,[380,510,340,420][i]);
    assert.equal(view.events.find(e=>e.type==='O')?.ms,[-720,-280,460,undefined][i]);
}
console.log('PASS: all four comparison clips are separate Windows exports with matching timing.');
const groupSource=fs.readFileSync('docs/overview.js','utf8');
const groupApi=vm.runInNewContext(groupSource+'\nGroupOverview;',api);
const expectedGroup=fs.readFileSync('build/public-group.tsv','utf8').trim().split(/\r?\n/);
assert.equal(expectedGroup.length,2);
for(const lang of [0,1]){
    const slices=aligned.map(code=>({...api.parseSlice(code),rhythm:null}));
    const table=groupApi.model(slices,!!lang);
    assert.equal(table.markdown,Buffer.from(expectedGroup[lang],'base64').toString('utf8'));
    assert.deepEqual(Array.from(table.rows,row=>row[2]),[-720,-280,460,null]);
    assert.ok(!/LB[123]|OrbitRacer|600|601/.test(table.markdown));
    assert.throws(()=>groupApi.model([{...slices[0],demo:false},...slices.slice(1)],!!lang));
}
console.log('PASS: four public clips, group Markdown matches Windows in both languages.');
// Connection and object loads inherit the default deny policy.
const policy = site.match(/Content-Security-Policy" content="([^"]+)"/)[1];
assert.ok(policy.startsWith("default-src 'none';"));
assert.ok(!/(?:connect-src|object-src|unsafe-inline|unsafe-eval)/.test(policy));
assert.ok(policy.includes("script-src 'self';"));
assert.ok(!/(?:innerHTML|fetch\(|XMLHttpRequest|localStorage|sessionStorage|sendBeacon|clipboard\.read)/i.test(demo+rules+pairedRules));
assert.ok(site.indexOf('src="brief.js"') > 0 && site.indexOf('src="brief.js"') < site.indexOf('src="demo.js"'));
assert.ok(!/<(?:iframe|form|textarea)\b/i.test(site));
for (const src of site.matchAll(/(?:src|href)="((?:images\/|demo\.)[^"]+)"/g)) {
    assert.ok(fs.statSync('docs/' + src[1]).isFile(),src[1]);
}
console.log('PASS: all four public examples match the offline reader.');

// The public route is an allowlist of published examples. There is no
// decoder for visitor data or uploaded text on the site.
const guideScript = fs.readFileSync('docs/casebook.js','utf8').replace(/\r/g,'').trim();
const guideData = fs.readFileSync('docs/guide-data.js','utf8').replace(/\r/g,'').trim();
for (const file of ['casebook.css','guide-data.js','case-card.js','casebook.js']) {
    assert.ok(html.replace(/\r/g,'').includes(fs.readFileSync('docs/'+file,'utf8').replace(/\r/g,'').trim()),file);
    assert.ok(site.includes('"'+file+'"'),file);
}
assert.ok(!/(?:innerHTML|fetch\(|XMLHttpRequest|localStorage|sessionStorage|sendBeacon|clipboard\.read)/i.test(guideScript+guideData+fs.readFileSync('docs/case-card.js','utf8')));
const library = vm.runInNewContext(rules+'\n'+guideData+'\n'+guideScript+'\n;({book:Casebook,items:lastBlipCases})');
const {book,items}=library;
assert.equal(items.length,12);
assert.equal(new Set(items.map(c=>c.id)).size,12);
assert.equal(new Set(items.map(c=>c.code)).size,12);
assert.equal(new Set(items.map(c=>c.no)).size,12);
for(const code of ['LB1RN1/-10K-A/0J-B','LB1RN0/0J-A/20K-A','LB1RN1/0K-A/0J-A',
    'LB1RN0/0K-A/20J-B','LB1RN0/0K-A/0J-A','LB1RN1/-10J-A/0K-A','LB1RN1/-10K-A/0J-A']) {
    const example=api.parseSlice(code);
    assert.equal(book.suggest(example,example.index).no,code==='LB1RN1/-10K-A/0J-A'?'U01':'U03');
}
for(const c of items) {
    assert.ok(['github.com','support.microsoft.com','learn.microsoft.com'].includes(new URL(c.source).hostname));
    assert.ok(c.source.startsWith('https://'));
    assert.ok(book.byId(c.related) && c.id!==c.related);
    const expected=api.parseSlice(c.code);
    const data=book.sample(c.id);
    assert.ok(expected?.demo);
    assert.equal(data.index,expected.index);
    assert.equal(data.trimmed,expected.trimmed);
    assert.equal(JSON.stringify(data.events),JSON.stringify(expected.events));
    assert.equal(data.gaps.join(','),expected.rhythm?.gaps.join(',')||'');
    assert.equal(book.suggest(expected,expected.index).id,c.id);
    for (const p of expected.events) assert.ok(items.includes(book.suggest(expected,expected.events.indexOf(p))));
    assert.equal(data.events[data.index].lane,c.lane);
    for(const lang of ['en','zh']) {
        assert.equal(Buffer.from(c[lang].qr,'base64').length,172);
        assert.equal(book.search(c[lang].title,-1)[0].id,c.id);
        assert.equal(book.search(c.no.toLowerCase(),c.lane)[0].id,c.id);
        assert.equal(book.search(c.no,(c.lane+1)%4).length,0);
        assert.equal(new Set(['yes','no','miss'].map(m=>c[lang][m])).size,3);
    }
}
for (let i=0;i<4;i++) assert.equal(book.search('',i).length,3);
for (const [term,prefix] of [[' usb ','U'],['声音','S'],['Output','O'],['焦点','F']])
    assert.equal(book.search(term,-1).slice(0,3).map(c=>c.no).join(' '),[1,2,3].map(n=>prefix+'0'+n).join(' '));
assert.ok(book.search('USB',-1).some(c=>c.no==='S03'));
for (const [term,number] of [['游戏掉桌面','F01'],['耳机突然外放','O01'],['USB chime','S03'],['鼠标断连','U01']])
    assert.ok(book.search(term,-1).some(c=>c.no===number));
for (const term of ['../../','__proto__','?q=paste','C:\\tmp\\private.exe','LB1RN0/0K-A']) {
    assert.equal(book.byId(term),undefined);
    assert.equal(book.search(term,-1).length,0);
}
for (const [file,lang] of [['docs/cases.md','en'],['docs/cases.zh-CN.md','zh']]) {
    const index=fs.readFileSync(file,'utf8');
    for(const item of items) {
        assert.ok(index.includes(']('+demoUrl.href+'#'+lang+'/cases/'+item.id+')'),item.id);
        assert.ok(index.includes(item.source),item.id);
        assert.ok(index.includes(item[lang].question),item.id);
    }
}
const fixtureRows=fs.readFileSync('build/guide-cases.tsv','utf8').trim().split(/\r?\n/);
assert.equal(fixtureRows.length,12*2*4);
for(const line of fixtureRows) {
    const [id,lang,index,link,note]=line.split('\t');
    const md=book.checklist(id,lang==='zh',+index);
    assert.equal(link,demoUrl.href+'#'+lang+'/cases/'+id);
    assert.equal(book.canonical(book.byId(id),lang==='zh'),link);
    assert.equal(md,Buffer.from(note,'base64').toString('utf8'));
    assert.ok(!/LB[123]|\.exe|[?&]q=/.test(md));
}
console.log('PASS: 12 unique fictional cases, bilingual search and 96 Windows checklists match both readers.');

// A renamed example or a stale timestamp would silently open the wrong moment.
const sceneEvents = new Map(samples.map(([,id,code]) => [id, api.parseSlice(code).events]));
for (const [file, locale] of [['README.md','en'],['README.zh-CN.md','zh']]) {
    const guide = fs.readFileSync(file,'utf8');
    const linked = new Set(),cases = new Set();
    for (const [href] of guide.matchAll(/https:\/\/[^\s"<>)]*github\.io\/[^\s"<>)]*/g)) {
        if (href.startsWith(artwork)) continue; // Checked against the local Pages source above.
        const url = new URL(href);
        assert.equal(url.origin + url.pathname, demoUrl.href, href);
        const [fragment,triggerQuery,unknown] = url.hash.slice(1).split('?');
        assert.equal(unknown,undefined);
        const options=online.readOptions(triggerQuery);
        if (triggerQuery) assert.ok(options,href);
        const [lang, id, ms, ...extra] = fragment.split('/');
        assert.equal(lang, locale, href);
        if (id==='cases') {
            assert.ok(!triggerQuery && !extra.length && (ms===undefined || book.byId(ms)),href);
            cases.add(ms||'index');
            continue;
        }
        assert.ok(sceneEvents.has(id), href);
        let points = sceneEvents.get(id);
        if (extra.length) {
            assert.ok(id==='repeat' && /^[1-4]$/.test(extra[0]),href);
            if (extra[1]==='pair') {
                assert.ok((extra.length===4 || (extra.length===5 && extra[4]==='a')) &&
                    /^[1-4]$/.test(extra[2]) && extra[0]!==extra[2] &&
                    ['focus','sound','output','usb'].includes(extra[3]),href);
            } else assert.ok(extra.length===1 || (extra.length===2 && ['one','group'].includes(extra[1])),href);
            const index=extra[4]==='a'?extra[2]:extra[0];
            points=api.parseSlice(aligned[Number(index)-1]).events;
        }
        if (options?.range) assert.ok(measurement.measure({events:points},...options.range),href);
        if (ms !== undefined) assert.ok(points.some(e => String(e.ms) === ms), href);
        linked.add(id);
    }
    assert.deepEqual(linked, new Set(sceneEvents.keys()), file);
    assert.ok(cases.has('index') && ['game-flash','game-stays-out','mystery-chime','headset-speakers','hub-burst'].every(id=>cases.has(id)),file);
}
assert.ok(site.indexOf('src="pair.js"')>0 && site.indexOf('src="pair.js"')<site.indexOf('src="demo.js"'));
assert.ok(site.includes('href="pair.css"'));
const css = fs.readFileSync('docs/demo.css','utf8');
for (const [,asset] of css.matchAll(/url\("(images\/[^"]+)"\)/g)) {
    assert.ok(fs.statSync('docs/' + asset).isFile(),asset);
}
const share = new URL(site.match(/<meta property="og:image" content="([^"]+)"/)[1]);
assert.ok(share.href.startsWith(artwork));
const card = fs.readFileSync('docs/' + share.href.slice(demoUrl.href.length));
assert.ok(card.length < 1000000);
assert.equal(card.toString('ascii',1,4),'PNG');
assert.equal(card.readUInt32BE(16),1280);
assert.equal(card.readUInt32BE(20),640);
console.log('PASS: both READMEs point to valid demo events. The site artwork is present.');

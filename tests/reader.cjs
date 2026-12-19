'use strict';
// Optional cross-check. Run after build.ps1 -Test. Uses Node's built-ins only.
const fs = require('node:fs');
const assert = require('node:assert/strict');
const vm = require('node:vm');
const html = fs.readFileSync('web/LastBlip-Replay.html', 'utf8');
const codec = html.match(/<script id="codec">([\s\S]+?)<\/script>/)[1];
const api = {};
vm.runInNewContext(codec, api);
const examples = [...html.matchAll(/'(LB1DN[^']+)'/g)].map(m => m[1]);
assert.equal(examples.length, 3);
for (const example of examples) assert.ok(api.parseSlice(example));
const cases = fs.readFileSync('build/replay-cases.tsv', 'utf8').trim().split(/\r?\n/);
assert.equal(cases.length, 300);
for (const row of cases) {
    const [code, count, duration] = row.split('\t');
    const data = api.parseSlice(code);
    assert.ok(data, code);
    assert.equal(data.events.length, +count);
    assert.equal(data.events[data.index].ms, 0);
    assert.equal(data.trimmed, code[4] === 'T');
    assert.equal(data.demo, code[3] === 'D');
    const trip = api.tripAt(data.events, data.events[data.index]);
    assert.equal(trip ? String(trip[1].ms - trip[0].ms) : 'none', duration);
    assert.equal(api.parseSlice('Summary\r\n' + code + '\r\n').events.length, +count);
    for (const bad of [code.replace('LB1','LB2'), code + '<img>', code + '/2001O-A', code + '/-3000K-A']) {
        assert.equal(api.parseSlice(bad), null);
    }
}
for (const bad of [null, '', 'LB1RN9/0P-A', 'LB1RN0/0P-Z', 'LB1RN0/-0P-A', 'LB1RN0/0FAA',
    'LB1RN0/0O--','LB1RN0/0K-S','LB1RN0/0F-X','LB1RN1/5P-A/0J-B','LB1RN0/0PAB',
    'LB1RN0/0J-A'.padStart(2049,'x')]) {
    assert.equal(api.parseSlice(bad),null);
}
assert.ok(!html.includes('innerHTML'));
assert.ok(html.includes("connect-src 'none'"));
assert.ok(!/(<script[^>]+src=|fetch\(|XMLHttpRequest|localStorage|sessionStorage|sendBeacon)/i.test(html));
console.log('PASS: 300 Windows exports matched in the web reader, including trip durations. 3 demos and negative cases passed.');

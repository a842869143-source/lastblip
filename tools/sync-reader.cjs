'use strict';
// Rebuild the shared sections without dependencies, network access or
// a runtime bundle. Run from the repository root after editing docs/*.
const fs = require('node:fs');
const page = 'web/LastBlip-Replay.html';
const read = file => fs.readFileSync(file,'utf8').replace(/\r\n/g,'\n');
const original = read(page);
let html = original;
const shared = ['brief.js','pair.js','pair.css','handoff.js','handoff.css','guide-data.js',
    'case-card.js','casebook.js','casebook.css','interval.js','interval.css'];
const offline = ['web/report-set.js','web/report-set.css'];
for (const file of [...shared.map(name=>'docs/'+name),...offline]) {
    const start = '/* BEGIN '+file+' */';
    const end = '/* END '+file+' */';
    const begin = html.indexOf(start);
    const finish = html.indexOf(end);
    if (begin === -1 || finish <= begin || begin!==html.lastIndexOf(start) || finish!==html.lastIndexOf(end))
        throw new Error('Missing or duplicate markers for '+file);
    const code = read(file).trim();
    if (/<\/(?:script|style)/i.test(code)) throw new Error('Unexpected closing element in '+file);
    html = html.slice(0,begin+start.length)+'\n'+code+'\n'+html.slice(finish);
}
if (html!==original) {
    fs.writeFileSync(page,html,'utf8');
    console.log('Refreshed the offline reader.');
} else console.log('Offline reader is up to date.');

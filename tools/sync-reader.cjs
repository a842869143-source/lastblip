'use strict';
// Rebuild the shared sections without dependencies, network access or
// a runtime bundle. Run from the repository root after editing docs/*.
const fs = require('node:fs');
const page = 'web/LastBlip-Replay.html';
const read = file => fs.readFileSync(file,'utf8').replace(/\r\n/g,'\n');
const original = read(page);
let html = original;
for (const file of ['brief.js','pair.js','pair.css','handoff.js','handoff.css','guide-data.js','case-card.js','casebook.js','casebook.css']) {
    const start = '/* BEGIN docs/'+file+' */';
    const end = '/* END docs/'+file+' */';
    const begin = html.indexOf(start);
    const finish = html.indexOf(end);
    if (begin === -1 || finish <= begin || begin!==html.lastIndexOf(start) || finish!==html.lastIndexOf(end))
        throw new Error('Missing or duplicate markers for '+file);
    const code = read('docs/'+file).trim();
    if (/<\/(?:script|style)/i.test(code)) throw new Error('Unexpected closing element in '+file);
    html = html.slice(0,begin+start.length)+'\n'+code+'\n'+html.slice(finish);
}
if (html!==original) {
    fs.writeFileSync(page,html,'utf8');
    console.log('Refreshed the offline reader.');
} else console.log('Offline reader is up to date.');

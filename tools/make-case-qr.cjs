'use strict';
// Maintainers only, after changing the homepage address or a published slug.
// qrcode-terminal 0.12.0 is bundled with many npm installations. Pass the
// path to its package directory or install it separately for this command.
// We commit only the public URL matrices. No app or build dependency.
const fs=require('node:fs');
const path=require('node:path');
const pkg=process.argv[2] ? path.resolve(process.argv[2]) : path.dirname(require.resolve('qrcode-terminal/package.json'));
const QRCode=require(path.join(pkg,'vendor/QRCode'));
const level=require(path.join(pkg,'vendor/QRCode/QRErrorCorrectLevel'));
const file='docs/guide-data.js';
const input=fs.readFileSync(file,'utf8').replace(/\r/g,'');
const items=JSON.parse(input.slice(input.indexOf('['),input.lastIndexOf(']')+1));
for (const c of items) for (const lang of ['en','zh']) {
    const url='https://a842869143-source.github.io/lastblip/#'+lang+'/cases/'+c.id;
    const matrix=new QRCode(5,level.M);
    matrix.addData(url);
    matrix.make();
    if (matrix.getModuleCount()!==37) throw Error(c.id);
    const packed=Buffer.alloc(Math.ceil(37*37/8));
    for (let i=0;i<37*37;i++) {
        if (matrix.isDark(Math.floor(i/37),i%37)) packed[i>>3]|=128>>(i%8);
    }
    c[lang].qr=packed.toString('base64');
}
const updated=input.slice(0,input.indexOf('['))+JSON.stringify(items,null,2)+';\n';
if (updated!==input) fs.writeFileSync(file,updated);
console.log('Generated '+items.length*2+' public case links. Now run node tools/sync-reader.cjs.');

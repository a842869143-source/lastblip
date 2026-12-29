'use strict';
// Always draw from a catalog id, language and one of three answers. No screen
// capture, imported code, query string, font service or external QR request.
function caseImage(id,zh,choice) {
  const canvas=document.createElement('canvas');
  canvas.width=1080;canvas.height=1350;
  const ctx=canvas.getContext('2d',{alpha:false});
  const t=(en,cn)=>zh?cn:en;
  const file=Casebook.byId(id);
  const s=zh?file.zh:file.en;
  const events=Casebook.sample(id).events;
  const ink='#13223b',muted='#475f7c',link='#204dcc',paper='#f6f9ff',mint='#67f1d7';
  const tint=['#80b8ff',mint,'#c4a8ff','#ffbf84'];
  function block(x,y,w,h,color,r=0) {
    ctx.fillStyle=color;
    if (r && ctx.roundRect) {
      ctx.beginPath();ctx.roundRect(x,y,w,h,r);ctx.fill();
    } else ctx.fillRect(x,y,w,h);
  }
  function text(value,x,y,size,width,color,weight=500,lines=1) {
    let parts=[];
    const words=value.match(/[a-zA-Z0-9+.’-]+|./gu);
    for (;size>=20;size--) {
      ctx.font=weight+' '+size+'px "Segoe UI","Microsoft YaHei UI",system-ui,sans-serif';
      parts=[''];
      for(const word of words) {
        const i=parts.length-1;
        if (ctx.measureText(parts[i]+word).width>width && !/^[。，“”！、？，.?!]/.test(word))
          parts.push(word.trimStart());
        else parts[i]+=word;
      }
      if (parts.length<=lines && parts.every(line=>ctx.measureText(line.trimEnd()).width<=width)) break;
    }
    ctx.fillStyle=color;
    ctx.textBaseline='middle';
    parts.forEach((line,i)=>ctx.fillText(line.trimEnd(),x,y+(i-(parts.length-1)/2)*size*1.45,width));
  }
  block(0,0,1080,1350,paper);
  const sky=ctx.createLinearGradient(0,0,1080,340);
  sky.addColorStop(0,'#0c1930');sky.addColorStop(1,'#193866');
  block(0,0,1080,362,sky);
  block(68,54,54,54,'#295dee',14);
  ctx.beginPath();ctx.moveTo(77,83);ctx.lineTo(86,83);ctx.lineTo(92,67);ctx.lineTo(99,95);
  ctx.lineTo(105,79);ctx.lineTo(109,83);ctx.lineTo(114,83);
  ctx.strokeStyle='#fff';ctx.lineWidth=4;ctx.lineJoin=ctx.lineCap='round';ctx.stroke();
  text('LastBlip',138,80,36,244,'#ffffff',720);
  text(t('WINDOWS CASEBOOK','WINDOWS 排查案例'),670,81,23,247,'#c5d7f2',650);
  text(file.no,942,80,32,90,mint,700);
  text(s.title,66,188,64,951,'#fff',720);
  for(let i=0;i<=64;i++) {
    const h=i%16===0?48:i%4===0?32:15;
    block(70+i*14.7,279-h/2,2,h,'#436084');
  }
  block(70,278,941,2,'#4a668e');
  for(const e of events) {
    const x=540+e.ms*0.235;
    block(x-5,e.ms===0?248:257,10,e.ms===0?62:44,tint[e.lane],5);
  }
  text('−2 s',69,326,23,120,'#b5c9e6',600);
  text('0 ms',510,327,23,88,'#fff',650);
  text('+2 s',962,326,23,100,'#b5c9e6',600);
  text(t('FICTIONAL REPLAY','虚构示例'),70,414,24,575,link,690);
  text(s.clue,68,483,33,944,ink,550,2);
  block(68,548,944,2,'#d7e0f0');
  [s.first,s.second].forEach((step,i)=>{
    const y=619+i*110;
    block(68,y-27,54,54,'#e0eaff',27);
    text(String(i+1),86,y,31,40,link,680);
    text(step,144,y,32,868,ink,490,2);
  });
  block(50,804,980,230,'#e5edff',28);
  text(s.question,84,856,34,915,ink,700,2);
  const prompt=[t('Matches','吻合'),t('Different','不吻合'),t('Not captured','没抓到')][choice];
  const next=prompt?prompt+'   /   '+[s.yes,s.no,s.miss][choice]:
    t('Open the case and choose what you observed to get the next check.',
      '打开案例，按自己的情况选「吻合」「不吻合」或「没抓到」，查看下一步。');
  text(next,84,962,31,910,link,540,3);
  text(t('Open the interactive case','扫码打开交互案例'),68,1148,39,645,ink,720);
  text(t('Public example only. No device events.','二维码只含公开链接，不带本机记录。'),69,1214,29,644,muted);
  text('a842869143-source.github.io/lastblip/',69,1270,25,644,muted);
  // Version 5, module size 6 px. Keep four clear modules on all sides.
  const bits=atob(s.qr);
  block(741,1059,270,270,'#fff');
  for (let i=0;i<37*37;i++) if ((bits.charCodeAt(i>>3)&(128>>(i%8)))!==0)
    block(765+(i%37)*6,1083+Math.floor(i/37)*6,6,6,'#0b1b34');
  return canvas;
}

function tripAt(events, selected) {
  let prev = null;
  for (const e of events) {
    if (e.type !== 'F') continue;
    if (prev && (prev === selected || e === selected) && prev.a === e.b && prev.b === e.a &&
        e.ms - prev.ms <= 2000) return [prev, e];
    prev = e;
  }
  return null;
}

// Keep this exact section in the offline codec. tests/reader.cjs checks the
// standalone file and the embedded copy against the Windows implementation.
function automaticBrief(events, index, zh, trimmed = false) {
  const t = (en,cn) => zh ? cn : en;
  const duration = n => n + t(' ms',' 毫秒');
  const m = events[index], trip = tripAt(events,m);
  const facts = [];
  const distance = e => Math.abs(e.ms - m.ms);
  const near = events.filter(e => e !== m && !trip?.includes(e) && distance(e) <= 2000)
    .sort((x,y) => distance(x)-distance(y));
  if (trip) {
    const away = [];
    let prev;
    for (const e of events) {
      if (e.type !== 'F') continue;
      if (prev && prev.a === trip[0].a && prev.b === trip[0].b &&
          e.a === trip[1].a && e.b === trip[1].b && e.ms-prev.ms <= 2000)
        away.push(e.ms-prev.ms);
      prev = e;
    }
    if (away.length > 1) {
      const lo = Math.min(...away), hi = Math.max(...away);
      const span = (lo === hi ? '' : lo+'–') + duration(hi);
      facts.push(t(away.length+' matching round trips lasted '+span+'.',
        '记录到 '+away.length+' 次相同往返，切出持续 '+span+'。'));
    }
  }
  const pair = m.lane === 2 ? 3 : m.lane === 3 ? 2 : -1;
  const other = near.find(e => e.lane === pair) || near.find(e => e.lane !== m.lane);
  if (other) {
    const anchor = trip ? m === trip[1] ? t('focus returned','切回') : t('focus left','切出') :
      {K:t('the disconnect','断开'), J:t('the connection','接入'), O:t('the output change','输出变化'),
       P:t('the meter rise','电平上升'), F:t('this focus event','这次前台记录')}[m.type];
    const what = {
      O:t('The default output changed','默认输出发生变化'),
      K:t('A USB disconnect was logged','记录到 USB 断开'),
      J:t('A USB connection was logged','记录到 USB 接入'),
      F:t('A foreground event was logged','记录到前台活动'),
      P:other.b === 'S' ? t('The system sounds meter rose','系统声音电平升高') : t('A playback meter rose','播放电平升高')
    }[other.type];
    const d = other.ms-m.ms, by = duration(Math.abs(d));
    facts.push(d === 0
      ? t(what+' at the same recorded millisecond.', what+'，与所选事件记录在同一毫秒。')
      : t(what+' '+by+(d < 0 ? ' before ' : ' after ')+anchor+'.',
          anchor+(d < 0 ? '前 ' : '后 ')+by+'，'+what+'。'));
  }
  if (m.type === 'K') {
    const next = near.find(e => e.lane === 3 && e.ms > m.ms && e.b === m.b);
    if (next?.type === 'J') {
      const delay = duration(next.ms - m.ms);
      facts.push(t('A matching USB label appeared '+delay+' after the disconnect.',
        '断开 '+delay+' 后，记录到相同标识的设备接入。'));
    }
  }
  if (!facts.length) facts.push(trimmed
    ? t('This excerpt cannot rule out changes on other tracks.','这是节选，无法排除其他轨道也有变化。')
    : !near.length
    ? t('No other changes in the available 2 seconds on either side.','在前后各 2 秒的可用记录中，未见其他变化。')
    : t('Only this track has other events within ±2 s ('+near.length+' more).',
        '前后各 2 秒内仅这条轨道有其他记录，共 '+near.length+' 条。'));
  const check = [
    trip ? t('See if the same app returns when you leave the controls alone.','不主动切窗再试一次，看是否仍是同一应用切到前台。')
      : t('To catch a switch that lasts, choose the app you leave in Repeats.','若切走后不再回来，在重复观察中选定被切出的应用。'),
    m.b === 'S' ? t('Compare System Sounds in Volume mixer the next time this happens.','下次出现时，在音量混合器核对“系统声音”。')
      : t('In Volume mixer, check the app volume and its output device.','在音量混合器中核对应用音量和输出设备。'),
    t('Compare the app output in Volume mixer with the Windows default.','在音量混合器中对照应用输出和系统默认输出。'),
    other?.lane === 2 ? t('Check which device the app used before and after the switch.','核对输出变化前后，应用实际使用的设备。')
      : t('Compare one peripheral at a time and note whether a hub is involved.','逐个核对外设，并留意是否经过扩展坞。')
  ][m.lane];
  const limit = (trimmed ? t('Partial record. ','记录不完整。') : '') + [
    t('A manual switch can look identical.','手动切换也会留下相同记录。'),
    t('A meter rise does not prove a sound was audible.','电平升高不能说明实际听到了声音。'),
    t('An app can use a different output.','应用可以单独选择输出设备。'),
    t('A reset can look like a disconnect. Identical models can share a label.','设备重置也可能显示为断开，同型号设备可能共用标识。')
  ][m.lane];
  const span = trip && trip[1].ms-trip[0].ms;
  const title = trip ? (span ? t('Focus returned in '+span+' ms','焦点在 '+span+' 毫秒后切回')
    : t('Focus returned in one tick','焦点在同一计时刻度内切回')) : {
    F:m.a === '-' ? t('Foreground observed','记录到前台应用') : t('Foreground changed','前台应用变了'),
    O:t('Default output changed','默认输出变了'), P:t('Playback meter rose','检测到播放电平上升'),
    K:t('USB disconnected','USB 设备断开'), J:t('USB connected','USB 设备接入')
  }[m.type];
  return {title, observation:facts.join(t(' ','')), check, limit};
}

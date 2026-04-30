const store = require('../../utils/store');

function fmtTime(ts) {
  const d = new Date(ts);
  return `${d.getMonth() + 1}/${d.getDate()} ${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`;
}

Page({
  data: { summary: {}, latest: [] },
  onShow() { this.refresh(); },
  refresh() {
    const records = store.getRecords();
    const start = new Date();
    start.setHours(0, 0, 0, 0);
    const today = records.filter(r => r.createdAt >= start.getTime());
    const lastFeed = records.find(r => r.type === 'feed');
    const lastTemp = records.find(r => r.type === 'temperature');
    this.setData({
      summary: {
        lastFeed: lastFeed ? fmtTime(lastFeed.createdAt) : '-',
        feedCount: today.filter(r => r.type === 'feed').length,
        diaperCount: today.filter(r => r.type === 'diaper').length,
        sleepCount: today.filter(r => r.type === 'sleep').length,
        lastTemp: lastTemp ? `${lastTemp.value}${lastTemp.unit}` : '-'
      },
      latest: records.slice(0,5).map(r => ({
        ...r,
        typeLabel: { feed:'喂奶', diaper:'尿布', sleep:'睡觉', temperature:'体温' }[r.type],
        valueLabel: r.value ? `${r.value}${r.unit || ''}` : '',
        time: fmtTime(r.createdAt)
      }))
    });
  },
  addRecord(type, value='', unit='', note='') {
    store.addRecord({ id: Date.now() + '' + Math.random(), type, value, unit, note, createdAt: Date.now() });
    this.refresh();
  },
  onFeed() {
    wx.showModal({
      title: '奶量(ml)', editable: true, placeholderText: '例如 90',
      success: res => { if (res.confirm) this.addRecord('feed', res.content || '', 'ml'); }
    });
  },
  onDiaper() {
    wx.showActionSheet({
      itemList: ['尿', '便', '尿便'],
      success: res => this.addRecord('diaper', ['尿','便','尿便'][res.tapIndex], '')
    });
  },
  onSleep() { this.addRecord('sleep'); },
  onTemp() {
    wx.showModal({
      title: '体温(℃)', editable: true, placeholderText: '例如 36.8',
      success: res => { if (res.confirm) this.addRecord('temperature', res.content || '', '℃'); }
    });
  }
});

const store = require('../../utils/store');
Page({data:{stats:{}},onShow(){
  const records=store.getRecords();
  const feeds=records.filter(r=>r.type==='feed'&&Number(r.value)>0);
  const avg=feeds.length?(feeds.reduce((s,r)=>s+Number(r.value),0)/feeds.length).toFixed(1):'-';
  this.setData({stats:{total:records.length,feed:records.filter(r=>r.type==='feed').length,diaper:records.filter(r=>r.type==='diaper').length,sleep:records.filter(r=>r.type==='sleep').length,temperature:records.filter(r=>r.type==='temperature').length,avgFeed:avg}})
}})

const store = require('../../utils/store');
function fmt(ts){const d=new Date(ts);return `${d.getFullYear()}-${d.getMonth()+1}-${d.getDate()} ${String(d.getHours()).padStart(2,'0')}:${String(d.getMinutes()).padStart(2,'0')}`}
Page({data:{records:[]},onShow(){
  this.setData({records:store.getRecords().map(r=>({...r,typeLabel:{feed:'喂奶',diaper:'尿布',sleep:'睡觉',temperature:'体温'}[r.type],valueLabel:r.value?`${r.value}${r.unit||''}`:'',time:fmt(r.createdAt)}))})
}})

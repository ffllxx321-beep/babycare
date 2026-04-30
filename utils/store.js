const RECORD_KEY = 'xiaowaji_records';
const BABY_KEY = 'xiaowaji_baby';

function getRecords() {
  return wx.getStorageSync(RECORD_KEY) || [];
}

function saveRecords(records) {
  wx.setStorageSync(RECORD_KEY, records);
}

function addRecord(record) {
  const records = getRecords();
  records.unshift(record);
  saveRecords(records);
}

function getBaby() {
  return wx.getStorageSync(BABY_KEY) || { name: '', birthday: '', gender: '' };
}

function saveBaby(baby) {
  wx.setStorageSync(BABY_KEY, baby);
}

function clearAll() {
  wx.removeStorageSync(RECORD_KEY);
  wx.removeStorageSync(BABY_KEY);
}

function exportData() {
  return JSON.stringify({
    baby: getBaby(),
    records: getRecords()
  }, null, 2);
}

function importData(text) {
  const data = JSON.parse(text);
  if (!data || !Array.isArray(data.records) || typeof data.baby !== 'object') {
    throw new Error('格式错误');
  }
  saveBaby(data.baby);
  saveRecords(data.records);
}

module.exports = {
  RECORD_KEY,
  BABY_KEY,
  getRecords,
  saveRecords,
  addRecord,
  getBaby,
  saveBaby,
  clearAll,
  exportData,
  importData
};

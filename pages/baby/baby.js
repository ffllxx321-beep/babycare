const store=require('../../utils/store');
Page({data:{baby:{name:'',birthday:'',gender:''}},onShow(){this.setData({baby:store.getBaby()})},onInput(e){const key=e.currentTarget.dataset.key;this.setData({baby:{...this.data.baby,[key]:e.detail.value}})},onSave(){store.saveBaby(this.data.baby);wx.showToast({title:'已保存'})}})

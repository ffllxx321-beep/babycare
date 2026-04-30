# 喂了么（小娃记）MVP

原生微信小程序 + 手机浏览器 HTML 原型。

## 项目结构

- `app.js / app.json / app.wxss`
- `pages/index` 首页（今日概览 + 一键记录）
- `pages/timeline` 时间线
- `pages/stats` 统计
- `pages/baby` 宝宝档案
- `pages/settings` 导入导出与清空
- `utils/store.js` 本地存储封装
- `preview/index.html` 手机浏览器预览原型（单文件）

## 本地存储 Key

- `xiaowaji_records`
- `xiaowaji_baby`

## 手机预览 `preview/index.html`

### 方式 A（推荐）：手机打开 GitHub/Git 仓库 Raw 文件
1. 把项目推到你的代码仓库。
2. 打开 `preview/index.html` 的 Raw 链接。
3. 在手机浏览器直接访问即可。

### 方式 B：电脑启动静态服务器后手机同局域网访问
1. 电脑进入项目目录运行：`python3 -m http.server 8080`
2. 查电脑局域网 IP（如 `192.168.1.20`）。
3. 手机访问：`http://192.168.1.20:8080/preview/index.html`

## 晚上用微信开发者工具导入

1. 打开微信开发者工具。
2. 选择「导入项目」。
3. 目录选择本项目根目录 `/workspace/babycare`（你本地克隆后对应目录）。
4. AppID 可先使用测试号（`touristappid`）。
5. 点击「编译」运行。
6. 在模拟器中验证 5 个页面和记录流程。

## 说明

- 不使用 TypeScript、npm、云开发、登录、服务端。
- 仅做记录与统计，不提供医疗诊断。

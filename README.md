<div align="center">

<img src="docs/preview.gif" width="960" alt="Sprout 的九只像素桌宠在挥手、跳跃和眨眼">

# 🌱 Sprout · 桌面上的小小花园

**把一只会眨眼的小芽，放到你最常看见的角落。**

![Windows](https://img.shields.io/badge/Windows-x64-2563eb?style=flat-square)
![WPF](https://img.shields.io/badge/C%23-WPF-8250df?style=flat-square)
![Portable](https://img.shields.io/badge/Portable-单文件-087962?style=flat-square)
![MIT](https://img.shields.io/badge/License-MIT-e6a23c?style=flat-square)

### [⬇ 下载 Sprout.exe](https://github.com/havanaback/Sprout/releases/latest/download/Sprout.exe)　·　[📖 中文说明书](docs/guide.pdf)　·　[更新记录](https://github.com/havanaback/Sprout/releases)

</div>

双击打开，小芽就会出现在桌面右下角。它会跟着鼠标的靠近跳一下，轻轻一点还会朝你挥手。桌面上只留下宠物，所有操作都藏在右键菜单里。

## ⏰ v1.3.2 · 循环提醒与开机自启动

右键「设置提醒」，默认 30 分钟后提醒喝水。可选起来走走、休息眼睛、伸个懒腰、吃药或开会，也能自填内容与整数分钟。一次运行一条循环提醒。

到点后提示会留在桌宠旁。选择左侧「点击确认」后重新计时。例如 10:30 弹出，10:38 确认，下一次是 11:08。点右侧「不再提醒」即可取消。程序退出期间不会弹窗，重新启动后会补发一条已到期的提醒。提醒内容保存在本机 Config 目录，分享时只发送 EXE。

<p align="center"><img src="docs/settings.png" width="360" alt="提醒设置"> <img src="docs/reminder.png" width="220" alt="自适应提醒胶囊"></p>

灰色胶囊会按提醒内容自动调整大小。右键勾选「开机自启动」后，登录当前 Windows 账户时自动运行，默认关闭。移动或删除程序前先取消勾选。升级时先退出旧版，在原目录替换 EXE，保留 SproutData。

## 🍃 第一只选谁？

从左到右依次是 **小芽、桃桃、橘子、冰糖、芋泥、红豆、薄荷、布丁、米糕**。上方是九只伙伴的动作预览。实际运行时一次显示一只，重复打开也不会叠出第二只。

| 想做什么 | 这样操作 |
| --- | --- |
| 让它趴在窗口旁边 | 按住左键拖动，滚轮调整大小 |
| 看它工作、翻滚或休息 | 右键 → 播放动作 |
| 换个伙伴 | 右键 → 切换桌宠 |
| 下次从同一个地方见面 | 右键 → 退出，位置、大小和选择会保留 |

## ✨ 带自己的宠物来

把文件直接拖到宠物身上，也可以右键选择导入。素材保存在本机，无需登录或安装 Codex。

- **GIF**　循环播放，读取原图的帧延时。
- **PNG**　给静态图片加上呼吸和轻微摆动。透明背景效果最好。PNG 和 GIF 各保留最近导入的一份。
- **ZIP**　去 [Pets Codex 中文素材库](https://petscodex.com/zh/) 预览动作，在详情页选择「手动导入 ZIP」→「下载 ZIP」。原包直接拖入即可。

<details>
<summary>制作自己的桌宠包，或检查导入失败的原因</summary>

压缩包内的同一目录要包含 pet.json 和 spritesheet.webp。支持嵌套目录，每次读取第一套匹配的素材。使用透明 WebP 动作图，每帧 192 × 208 像素，横向 8 帧，支持 9 行或 11 行。整图为 1536 × 1872 或 1536 × 2288。ZIP 上限 128 MB，动作图上限 32 MB。

```json
{"id":"my-pet","displayName":"我的桌宠","spritesheetPath":"spritesheet.webp"}
```

第三方素材请遵守各自的授权条款。仓库只包含本项目生成的九套像素动画。

</details>

## 🎒 装进口袋，随时带走

在 64 位 Windows 上，将 EXE 放进可写的专用文件夹再运行。无需安装向导，首次启动会在旁边创建以下内容。

```text
Sprout.exe
SproutData/
├── Pets/             导入的桌宠
├── Images/           自定义图片
├── Config/           选择、大小与坐标
└── Sprout使用说明.pdf
```

**分享**只发 EXE 即可。**迁移**时先退出，再把 EXE 和 SproutData 一起复制。**卸载**时先取消开机自启动并右键退出，备份想保留的素材后删除这两项。自己下载的原图和压缩包不会被删除。

## 🛠 从源码构建

需要 Windows x64、PowerShell 和带 WPF 的 .NET Framework 4.8。源码已附带动画和说明书，编译无需安装 Python。

```powershell
git clone https://github.com/havanaback/Sprout.git
cd Sprout
.\build.ps1
.\bin\Sprout.exe
```

想改造像素伙伴？用 Python 3 和 Pillow 11 或更高版本运行 `python generate.py`，即可重新生成全部动作图和页首动画。说明书由 `guide.py` 生成，需要 PyMuPDF 和微软雅黑字体。修改资源后重新构建即可。

[MIT 许可证](LICENSE) · [报告问题或许个愿](https://github.com/havanaback/Sprout/issues/new)



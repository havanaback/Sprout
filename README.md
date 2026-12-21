<div align="center">

# Sprout　·　把桌宠养在电脑上

奶龙嗦着面，还记得提醒你喝水。点一下声波，看看奶蛙今天想说什么。

<a href="https://github.com/havanaback/Sprout/blob/main/docs/Sprout-25s.mp4"><img src="docs/noodles.gif" width="31%" alt="奶龙吃面与奶蛙大笑"> <img src="docs/reminder.gif" width="31%" alt="Windows 实录，悬停后填写喝水提醒"> <img src="docs/laugh.gif" width="31%" alt="点击声波，奶蛙弹出日常气泡"></a>

### [▶ 打开 25 秒有声视频](https://github.com/havanaback/Sprout/blob/main/docs/Sprout-25s.mp4)　·　[下载 MP4](https://raw.githubusercontent.com/havanaback/Sprout/main/docs/Sprout-25s.mp4)

前 10 秒看自定义换宠，后 15 秒看 Windows 实录。点击上方任意动图进入视频页。

**[下载便携包 ZIP](https://github.com/havanaback/Sprout/releases/latest/download/Sprout-Personal.zip)**　 · 　[直接下载 EXE](https://github.com/havanaback/Sprout/releases/latest/download/Sprout.exe)　 · 　[版本记录](https://github.com/havanaback/Sprout/releases)

Windows x64　 · 　自用整合版 v1.8.0　 · 　13 款桌宠

</div>

## 第一次打开

把 ZIP 解压到可写的文件夹，双击 **Sprout.exe**。首次启动会在桌面右下角看到奶龙。按住左键拖动它，滚轮可以调大小。无需安装 Codex。

| 想做什么 | 怎么操作 |
| --- | --- |
| 换个搭子 | 右键 → **切换桌宠**，试试奶蛙的捧腹大笑或柚柚的 18 组动作。 |
| 定个喝水提醒 | 鼠标移到桌宠上，点铅笔，输入「喝一杯水」和间隔分钟数，按回车。点铃铛查看所有提醒。 |
| 摸摸头 | 在桌宠头顶来回滑动鼠标。右键 → **陪伴桌宠**，还能喂水、喂饭或调整气泡频率。 |
| 导入自己的素材 | 把 GIF、PNG 或兼容 ZIP 拖到桌宠上。压缩包内的 pet.json 与 spritesheet.webp 需在同一目录。 |

**提醒从你确认的那一刻重新计时。** 比如 10:30 提醒喝水，10:38 才点确认，设定的 30 分钟就从 10:38 开始算。下一次是 11:08，其他提醒照常运行。

<details>
<summary>安装、隐私与卸载</summary>

程序未签名，请核对发布页的 SHA-256。升级前先退出旧版，替换 EXE，保留旁边的 SproutData 文件夹。配置、提醒和导入的素材都在里面，程序退出期间不会弹出提醒。

液态玻璃开启时，程序会在本机内存中读取胶囊下方的小块背景以显示折射效果，可右键关闭。开机自启动默认关闭。卸载时先取消自启动并退出，备份所需数据后删除程序目录。

</details>

<details>
<summary>从源码构建与测试</summary>

使用 Windows x64、PowerShell 和带 WPF 编译器的 .NET Framework 4.8，在仓库根目录运行以下命令。

```powershell
.\build.ps1
.\build.ps1 -Test
```

输出为 bin/Sprout.exe，测试使用独立配置检查角色加载和动画帧数。

</details>

## 使用与联系

本页提供自用整合版。视频中的「商品版不含上述角色」指另行制作的商品版。两版素材不同。

**仅供个人学习与技术参考。未经相关权利人授权，不得将整合包用于商业用途。** 独立授权的代码和组件仍按其各自许可使用。角色及素材权利归各自权利人所有。

[查看素材来源与许可](NOTICES.md)　·　[如有侵权，请联系作者](https://github.com/havanaback/Sprout/issues/new)
